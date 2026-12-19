using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class MapPin : MonoBehaviour, IPointerClickHandler
{
    [Header("フィールドのワールド座標 (mm: X, 高さY, 奥行きZ)")]
    [Tooltip("1ワールド単位 = 1mm。変換せずに設定します。")]
    public Vector3 targetWorldPosition;

    [Header("座標計算に使うカメラ（未指定なら Main Camera）")]
    [SerializeField] private Camera targetCamera;

    // タッチされたときに外部のスクリプトへ通知するイベント
    public event Action<MapPin> OnPinClicked;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Canvas parentCanvas;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentRect = transform.parent as RectTransform;
        parentCanvas = GetComponentInParent<Canvas>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    void LateUpdate()
    {
        MovePinToWorldPosition(targetWorldPosition);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"{gameObject.name} がタッチされました！ 座標: {targetWorldPosition}");
        OnPinClicked?.Invoke(this);
    }

    public void MovePinToWorldPosition(Vector3 worldPos)
    {
        if (targetCamera == null || parentRect == null) return;

        Vector3 screenPos = targetCamera.WorldToScreenPoint(worldPos);

        // カメラの裏側にあるときは反転表示を防ぐため非表示・タッチ無効にする
        if (screenPos.z <= 0f)
        {
            SetVisible(false);
            return;
        }

        Camera uiCamera = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? parentCanvas.worldCamera
            : null;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect, screenPos, uiCamera, out Vector2 localPos))
        {
            rectTransform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            SetVisible(true);
        }
        else
        {
            SetVisible(false);
        }
    }

    private void SetVisible(bool visible)
    {
        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }
}