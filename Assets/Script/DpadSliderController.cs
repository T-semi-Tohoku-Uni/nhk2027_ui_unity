using UnityEngine;
using UnityEngine.UI;

public class DpadSliderController : MonoBehaviour
{
    public enum AxisMode
    {
        Horizontal, // 十字キー左右（右: +0.1 / 左: -0.1）
        Vertical    // 十字キー上下（上: +0.1 / 下: -0.1）
    }

    [Header("操作対象のSlider")]
    [SerializeField] private Slider targetSlider;

    [Header("移動設定")]
    [SerializeField] private AxisMode axisMode = AxisMode.Horizontal;
    [SerializeField] private float step = 0.1f;
    [Tooltip("方向が逆になる場合（RightToLeft / TopToBottom設定時など）にチェック")]
    [SerializeField] private bool invertDirection = false;

    void Reset()
    {
        if (targetSlider == null)
        {
            targetSlider = GetComponent<Slider>();
        }
    }

    void OnEnable()
    {
        ControllerInputProvider.DpadU_DownEvent += OnDpadUp;
        ControllerInputProvider.DpadD_DownEvent += OnDpadDown;
        ControllerInputProvider.DpadL_DownEvent += OnDpadLeft;
        ControllerInputProvider.DpadR_DownEvent += OnDpadRight;
    }

    void OnDisable()
    {
        ControllerInputProvider.DpadU_DownEvent -= OnDpadUp;
        ControllerInputProvider.DpadD_DownEvent -= OnDpadDown;
        ControllerInputProvider.DpadL_DownEvent -= OnDpadLeft;
        ControllerInputProvider.DpadR_DownEvent -= OnDpadRight;
    }

    private void OnDpadUp()
    {
        if (axisMode == AxisMode.Vertical) MoveSlider(step);
    }

    private void OnDpadDown()
    {
        if (axisMode == AxisMode.Vertical) MoveSlider(-step);
    }

    private void OnDpadRight()
    {
        if (axisMode == AxisMode.Horizontal) MoveSlider(step);
    }

    private void OnDpadLeft()
    {
        if (axisMode == AxisMode.Horizontal) MoveSlider(-step);
    }

    private void MoveSlider(float delta)
    {
        if (targetSlider == null) return;

        if (invertDirection)
        {
            delta = -delta;
        }

        targetSlider.value = Mathf.Clamp(
            targetSlider.value + delta,
            targetSlider.minValue,
            targetSlider.maxValue
        );
    }
}