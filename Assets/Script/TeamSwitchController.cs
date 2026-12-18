using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum Team
{
    Red,
    Blue
}

public class TeamSwitchController : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] private Button switchButton;
    [SerializeField] private Image buttonBackground;
    [SerializeField] private TMP_Text buttonText;

    [Header("チーム設定")]
    [SerializeField] private Team currentTeam = Team.Red;
    [SerializeField] private Color redTeamColor = new Color(1f, 0.5f, 0.5f);
    [SerializeField] private Color blueTeamColor = new Color(0.5f, 0.5f, 1f);

    public Team CurrentTeam => currentTeam;
    public Color CurrentTeamColor =>
        currentTeam == Team.Red ? redTeamColor : blueTeamColor;

    public event Action<Team> TeamChanged;

    private void OnEnable()
    {
        if (switchButton != null)
            switchButton.onClick.AddListener(ToggleTeam);

        UpdateButtonVisual();
    }

    private void OnDisable()
    {
        if (switchButton != null)
            switchButton.onClick.RemoveListener(ToggleTeam);
    }

    public void SetTeam(Team team)
    {
        if (team != Team.Red && team != Team.Blue)
        {
            Debug.LogError($"TeamSwitchController: Invalid team value: {team}", this);
            return;
        }

        if (currentTeam == team)
            return;

        currentTeam = team;
        UpdateButtonVisual();
        TeamChanged?.Invoke(currentTeam);
    }

    private void ToggleTeam()
    {
        SetTeam(currentTeam == Team.Red ? Team.Blue : Team.Red);
    }

    private void UpdateButtonVisual()
    {
        if (buttonText != null)
            buttonText.text = currentTeam == Team.Red ? "Team: RED" : "Team: BLUE";

        if (buttonBackground != null)
            buttonBackground.color = CurrentTeamColor;
    }
}