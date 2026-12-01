using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class ScreenSwitcher : MonoBehaviour
{
    public enum PhysicalButton
    {
        None,
        A,
        B,
        X,
        Y,
        LBumper,
        RBumper,
        View,
        Menu,
        LStick,
        RStick,
        DpadUp,
        DpadDown,
        DpadLeft,
        DpadRight,
        RStickUp,
        RStickDown,
        RStickLeft,
        RStickRight
    }

    [System.Serializable]
    public struct TabPair
    {
        public string name;
        public Button button;
        public GameObject panel;
        [Tooltip("オンにすると、物理ボタンでのパネル循環切り替えの対象になります")]
        public bool includeInPhysicalCycle;
    }

    [Header("ボタンとパネルのペアを登録")]
    public List<TabPair> tabs = new List<TabPair>();

    [Header("全パネルを消すボタン（任意）")]
    public Button hideAllButton;

    [Header("パネル切り替えに使う物理ボタン")]
    public PhysicalButton cycleButton = PhysicalButton.None;

    private int currentIndex = -1;
    public int CurrentIndex { get { return currentIndex; } }

    private PhysicalButton subscribedButton = PhysicalButton.None;

    void OnEnable()
    {
        SubscribePhysicalButton(cycleButton);
    }

    void OnDisable()
    {
        UnsubscribePhysicalButton(subscribedButton);
        subscribedButton = PhysicalButton.None;
    }

    void Start()
    {
        // 各タブのUIボタンにイベントを登録
        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            if (tabs[i].button != null)
            {
                tabs[i].button.onClick.AddListener(() => ShowPanel(index));
            }
        }

        // 「全消しボタン」が設定されていればイベントを登録
        if (hideAllButton != null)
        {
            hideAllButton.onClick.AddListener(HideAllPanels);
        }

        // 起動時の状態（最初は0番目を表示する場合）
        // ※起動時に全部消しておきたい場合は、下の3行を消して HideAllPanels(); に書き換えてください
        if (tabs.Count > 0)
        {
            ShowPanel(0);
        }
    }

    // 物理ボタン押下時に、対象フラグがオンのパネルだけを 1 -> 2 -> 3 -> 1... と切り替える
    public void CycleNextPanel()
    {
        int firstCycleIndex = -1;
        for (int i = 0; i < tabs.Count; i++)
        {
            if (tabs[i].includeInPhysicalCycle)
            {
                firstCycleIndex = i;
                break;
            }
        }

        // 切り替え対象が1つも登録されていない場合は何もしない
        if (firstCycleIndex == -1) return;

        // 現在表示中のパネルが「切り替え対象」なら、次の切り替え対象を探す
        if (currentIndex >= 0 && currentIndex < tabs.Count && tabs[currentIndex].includeInPhysicalCycle)
        {
            for (int i = currentIndex + 1; i < tabs.Count; i++)
            {
                if (tabs[i].includeInPhysicalCycle)
                {
                    ShowPanel(i);
                    return;
                }
            }
        }

        // 最後の対象を表示中、または対象外パネル表示中／全非表示状態からは1つ目の対象へ戻る
        ShowPanel(firstCycleIndex);
    }

    // 指定された番号のパネルだけを表示（必ず1つ以下になる）
    public void ShowPanel(int activeIndex)
    {
        if (activeIndex < 0 || activeIndex >= tabs.Count)
        {
            Debug.LogWarning("ShowPanel に無効なインデックスが指定されました。", this);
            return;
        }

        currentIndex = activeIndex;

        for (int i = 0; i < tabs.Count; i++)
        {
            if (i != activeIndex && tabs[i].panel != null)
            {
                tabs[i].panel.SetActive(false);
            }
        }

        if (tabs[activeIndex].panel != null)
        {
            tabs[activeIndex].panel.SetActive(true);
        }
    }

    // 登録されているすべてのパネルを非表示にする
    public void HideAllPanels()
    {
        currentIndex = -1;

        for (int i = 0; i < tabs.Count; i++)
        {
            if (tabs[i].panel != null)
            {
                tabs[i].panel.SetActive(false);
            }
        }
    }

    private void SubscribePhysicalButton(PhysicalButton button)
    {
        UnsubscribePhysicalButton(subscribedButton);
        subscribedButton = button;

        switch (button)
        {
            case PhysicalButton.A:           ControllerInputProvider.A_DownEvent += CycleNextPanel; break;
            case PhysicalButton.B:           ControllerInputProvider.B_DownEvent += CycleNextPanel; break;
            case PhysicalButton.X:           ControllerInputProvider.X_DownEvent += CycleNextPanel; break;
            case PhysicalButton.Y:           ControllerInputProvider.Y_DownEvent += CycleNextPanel; break;
            case PhysicalButton.LBumper:     ControllerInputProvider.LBumper_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RBumper:     ControllerInputProvider.RBumper_DownEvent += CycleNextPanel; break;
            case PhysicalButton.View:        ControllerInputProvider.View_DownEvent += CycleNextPanel; break;
            case PhysicalButton.Menu:        ControllerInputProvider.Menu_DownEvent += CycleNextPanel; break;
            case PhysicalButton.LStick:      ControllerInputProvider.LStick_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RStick:      ControllerInputProvider.RStick_DownEvent += CycleNextPanel; break;
            case PhysicalButton.DpadUp:      ControllerInputProvider.DpadU_DownEvent += CycleNextPanel; break;
            case PhysicalButton.DpadDown:    ControllerInputProvider.DpadD_DownEvent += CycleNextPanel; break;
            case PhysicalButton.DpadLeft:    ControllerInputProvider.DpadL_DownEvent += CycleNextPanel; break;
            case PhysicalButton.DpadRight:   ControllerInputProvider.DpadR_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RStickUp:    ControllerInputProvider.RStickU_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RStickDown:  ControllerInputProvider.RStickD_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RStickLeft:  ControllerInputProvider.RStickL_DownEvent += CycleNextPanel; break;
            case PhysicalButton.RStickRight: ControllerInputProvider.RStickR_DownEvent += CycleNextPanel; break;
        }
    }

    private void UnsubscribePhysicalButton(PhysicalButton button)
    {
        switch (button)
        {
            case PhysicalButton.A:           ControllerInputProvider.A_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.B:           ControllerInputProvider.B_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.X:           ControllerInputProvider.X_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.Y:           ControllerInputProvider.Y_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.LBumper:     ControllerInputProvider.LBumper_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RBumper:     ControllerInputProvider.RBumper_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.View:        ControllerInputProvider.View_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.Menu:        ControllerInputProvider.Menu_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.LStick:      ControllerInputProvider.LStick_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RStick:      ControllerInputProvider.RStick_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.DpadUp:      ControllerInputProvider.DpadU_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.DpadDown:    ControllerInputProvider.DpadD_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.DpadLeft:    ControllerInputProvider.DpadL_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.DpadRight:   ControllerInputProvider.DpadR_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RStickUp:    ControllerInputProvider.RStickU_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RStickDown:  ControllerInputProvider.RStickD_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RStickLeft:  ControllerInputProvider.RStickL_DownEvent -= CycleNextPanel; break;
            case PhysicalButton.RStickRight: ControllerInputProvider.RStickR_DownEvent -= CycleNextPanel; break;
        }
    }
}