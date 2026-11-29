using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueDisplay : MonoBehaviour
{
    public enum TargetStick
    {
        None,
        LeftStick,
        RightStick
    }

    [SerializeField] private TargetStick targetStick = TargetStick.LeftStick;
    [SerializeField] private TextMeshProUGUI valueText;

    void Start()
    {
        Slider slider = GetComponent<Slider>();
        OnSliderValueChanged(slider.value);
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    public void OnSliderValueChanged(float value)
    {
        // 1. テキストの表示更新
        if (valueText != null)
        {
            valueText.text = value.ToString("F2");
        }

        // 2. 選択されたスティックの倍率を更新
        if (ControllerInputProvider.Instance != null)
        {
            switch (targetStick)
            {
                case TargetStick.LeftStick:
                    ControllerInputProvider.Instance.SetLStickMultiplier(value);
                    break;
                case TargetStick.RightStick:
                    ControllerInputProvider.Instance.SetRStickMultiplier(value);
                    break;
            }
        }
    }
}