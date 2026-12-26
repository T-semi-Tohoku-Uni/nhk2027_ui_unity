using System;
using System.Net.Sockets;
using UnityEngine;
using TMPro; // ★追加：TextMeshProのInputFieldを扱うために必要

public class UdpRobotController : MonoBehaviour
{
    [Header("UDP通信設定")]
    [Tooltip("ROS2が動作する外部PCのIPアドレス")]
    [SerializeField] private string targetIp = "192.168.1.100";
    [Tooltip("送信先ポート番号")]
    [SerializeField] private int targetPort = 5000;

    [Tooltip("通信頻度（Hz：1秒間に送信する回数）※推奨: 50～100Hz")]
    [Range(1f, 200f)]
    [SerializeField] private float sendFrequencyHz = 50f;

    [Header("UI設定")] // ★追加
    [Tooltip("IPアドレス入力用のInputField (TMP)")]
    [SerializeField] private TMP_InputField ipInputField;
    [Header("チーム設定")]
    [SerializeField] private TeamSwitchController teamSwitchController;

    [Header("ロボット制御設定")]
    [Tooltip("現在の制御モード（1バイト: 0～255）")]
    public byte currentMode = 0;

    [Header("デバッグ表示")]
    [SerializeField] private bool enableDebugLog = false;

    // マジックナンバー（固定値: 0x4B）
    private const byte MAGIC_NUMBER = 0x4B;
    // パケット全長（1 + 2 + 1 + 4*4 + 1 + 1 + 1 = 23バイト）
    private const int PACKET_SIZE = 23;

    private UdpClient _udpClient;
    private readonly byte[] _sendBuffer = new byte[PACKET_SIZE];
    private ushort _sequenceNumber = 0;
    private bool _isConnected = false;
    private bool _teamControllerWarningLogged = false;
    private float _sendTimer = 0f;

    /// <summary>
    /// 現在の通信頻度（Hz）を取得・設定するプロパティ
    /// </summary>
    public float SendFrequencyHz
    {
        get => sendFrequencyHz;
        set => sendFrequencyHz = Mathf.Clamp(value, 1f, 200f);
    }

    private void Start()
    {
        // Android端末の画面スリープによる通信途絶を防止
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.runInBackground = true;

        // 0バイト目のマジックナンバーは固定値なので初期化時に書き込み
        _sendBuffer[0] = MAGIC_NUMBER;

        // ★追加：前回スマホで入力したIPがあれば読み込む（なければInspectorの初期値）
        targetIp = PlayerPrefs.GetString("SavedTargetIp", targetIp);

        // ★追加：InputFieldの初期表示と入力完了時のイベント登録
        if (ipInputField != null)
        {
            ipInputField.text = targetIp;
            ipInputField.onEndEdit.AddListener(OnIpInputEndEdit);
        }

        Connect(targetIp, targetPort);
    }

    // ★追加：InputFieldの入力確定時にIPを更新して再接続する
    private void OnIpInputEndEdit(string newIp)
    {
        if (string.IsNullOrWhiteSpace(newIp))
        {
            // 空欄で確定された場合は元のIP表示に戻す
            if (ipInputField != null) ipInputField.text = targetIp;
            return;
        }

        string trimmedIp = newIp.Trim();
        PlayerPrefs.SetString("SavedTargetIp", trimmedIp);
        PlayerPrefs.Save();

        Connect(trimmedIp, targetPort);
    }

    /// <summary>
    /// UDPクライアントを初期化して送信先を設定する（UI等からのIP変更・再接続にも対応）
    /// </summary>
    public void Connect(string ip, int port)
    {
        CloseClient();

        targetIp = ip;
        targetPort = port;
        _sendTimer = 0f;

        try
        {
            _udpClient = new UdpClient();
            _udpClient.Connect(targetIp, targetPort);
            _isConnected = true;

            if (enableDebugLog)
                Debug.Log($"[UdpRobotController] 送信先設定完了: {targetIp}:{targetPort} ({sendFrequencyHz}Hz)");
        }
        catch (Exception e)
        {
            _isConnected = false;
            Debug.LogError($"[UdpRobotController] UDP初期化エラー: {e.Message}");
        }
    }

    /// <summary>
    /// 外部のUIボタン等からモードを切り替えるためのメソッド
    /// </summary>
    public void SetMode()
    {
        currentMode = (byte)PanelMode.mode;
    }

    /// <summary>
    /// 外部から通信頻度（Hz）を動的に変更するメソッド
    /// </summary>
    public void SetSendFrequency(float hz)
    {
        SendFrequencyHz = hz;
    }

    // 一定間隔の物理フレームベースで送信タイミングを制御するため FixedUpdate を使用
    private void FixedUpdate()
    {
        if (!_isConnected || _udpClient == null) return;

        float interval = 1f / Mathf.Max(sendFrequencyHz, 1f);
        _sendTimer += Time.fixedUnscaledDeltaTime;

        if (_sendTimer < interval) return;

        // 経過時間を1周期分だけ減算（端数を繰り越して長期的な送信ズレを防止）
        _sendTimer -= interval;
        // 処理落ち等で複数周期分たまった場合でもバースト送信を防ぐ
        if (_sendTimer >= interval)
        {
            _sendTimer = 0f;
        }

        ControllerInputProvider input = ControllerInputProvider.Instance;
        if (input == null)
        {
            if (enableDebugLog)
                Debug.LogWarning("[UdpRobotController] ControllerInputProviderが見つかりません。");
            return;
        }

        BuildAndSendPacket(input);
    }

    private void BuildAndSendPacket(ControllerInputProvider input)
    {
        if (teamSwitchController == null)
        {
            if (!_teamControllerWarningLogged)
            {
                Debug.LogError("[UdpRobotController] TeamSwitchControllerが設定されていません。", this);
                _teamControllerWarningLogged = true;
            }
            return;
        }

        // [0] マジックナンバー（0x4B）
        _sendBuffer[0] = MAGIC_NUMBER;

        // [1..2] シーケンス番号（16-bit、リトルエンディアン）
        _sendBuffer[1] = (byte)_sequenceNumber;
        _sendBuffer[2] = (byte)(_sequenceNumber >> 8);
        unchecked
        {
            _sequenceNumber++;
        }

        // [3] モード（1バイト）
        _sendBuffer[3] = (byte)PanelMode.mode;

        // [4..19] 処理済みスティック入力（-1.5 ～ +1.5 にクランプしてリトルエンディアン格納）
        Vector2 lStick = input.LStickInput;
        Vector2 rStick = input.RStickInput;

        WriteFloatLittleEndian(_sendBuffer, 4,  Mathf.Clamp(lStick.x, -1.5f, 1.5f));
        WriteFloatLittleEndian(_sendBuffer, 8,  Mathf.Clamp(lStick.y, -1.5f, 1.5f));
        WriteFloatLittleEndian(_sendBuffer, 12, Mathf.Clamp(rStick.x, -1.5f, 1.5f));
        WriteFloatLittleEndian(_sendBuffer, 16, Mathf.Clamp(rStick.y, -1.5f, 1.5f));

        // [20] ボタン状態（7個のON/OFFを1バイトのビットフラグに集約）
        byte buttonByte = 0;
        if (input.B_Pressed) buttonByte |= (1 << 0); // Bit 0: BButton
        if (input.RTrigger_Pressed) buttonByte |= (1 << 1); // Bit 1: Rtrigger
        if (input.LBumper_Pressed)  buttonByte |= (1 << 2); // Bit 2: LBumper
        if (input.RBumper_Pressed)  buttonByte |= (1 << 3); // Bit 3: RBumper
        if (input.LStickPressed)    buttonByte |= (1 << 4); // Bit 4: LstickButton
        if (input.RStickPressed)    buttonByte |= (1 << 5); // Bit 5: RstickButton
        if (input.S_Pressed)        buttonByte |= (1 << 6); // Bit 6: SButton
        if (input.A_Pressed)        buttonByte |= (1 << 7); // Bit 7: AButton
    
        _sendBuffer[20] = buttonByte;

        // [21] Lトリガー状態（0: OFF、1: ON）
        _sendBuffer[21] = input.LTrigger_Pressed ? (byte)1 : (byte)0;

        // [22] 現在のチーム（0: 赤、1: 青）
        _sendBuffer[22] = (byte)teamSwitchController.CurrentTeam;

        // UDPパケット送信
        try
        {
            _udpClient.Send(_sendBuffer, PACKET_SIZE);
        }
        catch (Exception e)
        {
            if (enableDebugLog)
                Debug.LogWarning($"[UdpRobotController] UDP送信失敗: {e.Message}");
        }
    }

    // --- リトルエンディアン書き込み用ヘルパー ---
    private static void WriteFloatLittleEndian(byte[] buffer, int offset, float value)
    {
        uint intVal = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);
        buffer[offset]     = (byte)intVal;
        buffer[offset + 1] = (byte)(intVal >> 8);
        buffer[offset + 2] = (byte)(intVal >> 16);
        buffer[offset + 3] = (byte)(intVal >> 24);
    }

    private void CloseClient()
    {
        _isConnected = false;
        if (_udpClient != null)
        {
            _udpClient.Close();
            _udpClient.Dispose();
            _udpClient = null;
        }
    }

    private void OnDestroy()
    {
        CloseClient();
    }
}