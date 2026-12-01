using UnityEngine;

public class PanelMode : MonoBehaviour
{
    // パネルごとの定数（必要に応じて増やしてください）
    public const int NONE = 0;
    public const int TITLE = 1;
    public const int MENU = 2;
    public const int RESULT = 3;
    public const int CONTROLLER_STATE = 7;

    // 他スクリプトから参照する変数 mode
    public static int mode { get; private set; } = NONE;

    [Header("このパネルに割り振る定数")]
    [SerializeField] private int panelId = TITLE;

    private void OnEnable()
    {
        if (mode != NONE && mode != panelId)
        {
            Debug.LogWarning($"パネルが重複して表示されています！ 既存ID:{mode} / 新規ID:{panelId}");
        }

        mode = panelId;
    }
    

    private void OnDisable()
    {
        if (mode == panelId)
        {
            mode = NONE;
        }
    }
}