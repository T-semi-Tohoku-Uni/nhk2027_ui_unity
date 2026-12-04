using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI valueText;

    void Start()
    {
        Slider slider = GetComponent<Slider>();
        OnSliderValueChanged(slider.value);
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    public void OnSliderValueChanged(float value)
    {
        // スライダーの数値表示を更新
        if (valueText != null)
        {
            valueText.text = value.ToString("F2");
        }
    }
}