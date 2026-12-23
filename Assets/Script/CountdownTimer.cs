using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("カウントダウンする時間（秒）")]
    [SerializeField, Min(0)] private int timeLimitSeconds = 60;

    [Header("UI参照")]
    [SerializeField] private TextMeshProUGUI timerText;
    [Tooltip("再生・停止を行うButton本体")]
    [SerializeField] private Button toggleButton;
    [Tooltip("再生・停止のアイコン画像を表示するImage UI")]
    [SerializeField] private Image statusIconImage;

    [Header("アイコン画像（Sprite）")]
    [SerializeField] private Sprite startSprite;
    [SerializeField] private Sprite stopSprite;
    [Tooltip("未設定の場合はStartの画像が使われます")]
    [SerializeField] private Sprite restartSprite;

    private float remainingTime;
    private bool isRunning = false;

    void Start()
    {
        remainingTime = timeLimitSeconds;
        UpdateTimerUI();
        UpdateStatusIcon();
    }

    // Inspectorの値を変更した瞬間にUI表示をプレビュー更新する
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            remainingTime = timeLimitSeconds;
            UpdateTimerUI();
            UpdateStatusIcon();
        }
    }

    void Update()
    {
        if (!isRunning) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isRunning = false;
            UpdateStatusIcon();
            OnTimeUp();
        }

        UpdateTimerUI();
    }

    public void ToggleTimer()
    {
        if (!isRunning && remainingTime <= 0f)
        {
            remainingTime = timeLimitSeconds;
        }

        isRunning = !isRunning;
        UpdateStatusIcon();
    }

    public void ResetTimer()
    {
        isRunning = false;
        remainingTime = timeLimitSeconds;
        UpdateTimerUI();
        UpdateStatusIcon();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"{minutes}:{seconds:00}";
    }

    private void UpdateStatusIcon()
    {
        if (statusIconImage == null) return;

        Sprite targetSprite;

        if (isRunning)
        {
            targetSprite = stopSprite;
        }
        else if (remainingTime <= 0f && restartSprite != null)
        {
            targetSprite = restartSprite;
        }
        else
        {
            targetSprite = startSprite;
        }

        if (targetSprite != null)
        {
            statusIconImage.sprite = targetSprite;
        }
    }

    private void OnTimeUp()
    {
        Debug.Log("タイムアップ！");
    }
}