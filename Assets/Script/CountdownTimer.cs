using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("カウントダウンする時間（秒）")]
    [SerializeField, Min(0)] private int timeLimitSeconds = 60;
    // スライダーで調整したい場合は上の1行を以下に差し替えてください
    // [SerializeField, Range(0, 600)] private int timeLimitSeconds = 60;

    [Header("UI参照")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI buttonLabelText;

    private float remainingTime;
    private bool isRunning = false;

    void Start()
    {
        remainingTime = timeLimitSeconds;
        UpdateTimerUI();
        UpdateButtonLabel();
    }

    // Inspectorの値を変更した瞬間にUI表示をプレビュー更新する
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            remainingTime = timeLimitSeconds;
            UpdateTimerUI();
            UpdateButtonLabel();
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
            UpdateButtonLabel();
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
        UpdateButtonLabel();
    }

    public void ResetTimer()
    {
        isRunning = false;
        remainingTime = timeLimitSeconds;
        UpdateTimerUI();
        UpdateButtonLabel();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"{minutes}:{seconds:00}";
    }

    private void UpdateButtonLabel()
    {
        if (buttonLabelText == null) return;

        if (isRunning)
        {
            buttonLabelText.text = "Stop";
        }
        else
        {
            buttonLabelText.text = remainingTime <= 0f ? "Restart" : "Start";
        }
    }

    private void OnTimeUp()
    {
        Debug.Log("タイムアップ！");
    }
}