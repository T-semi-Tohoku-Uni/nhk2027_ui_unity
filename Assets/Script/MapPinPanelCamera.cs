using UnityEngine;

public class MapPinAreaPanelCameraController : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Camera mapCamera;
    [SerializeField] private TeamSwitchController teamSwitchController;

    [Header("赤チームのカメラ設定（ワールド座標）")]
    [SerializeField] private Vector3 redTeamPosition;
    [SerializeField] private Vector3 redTeamRotation;

    [Header("青チームのカメラ設定（ワールド座標）")]
    [SerializeField] private Vector3 blueTeamPosition;
    [SerializeField] private Vector3 blueTeamRotation;

    private void OnEnable()
    {
        if (mapCamera == null)
        {
            Debug.LogError("MapPinAreaPanelCameraController: Map Camera is not assigned.", this);
            return;
        }

        if (teamSwitchController == null)
        {
            Debug.LogError("MapPinAreaPanelCameraController: Team Switch Controller is not assigned.", this);
            return;
        }

        ApplyCurrentTeamCamera();
    }

    private void ApplyCurrentTeamCamera()
    {
        switch (teamSwitchController.CurrentTeam)
        {
            case Team.Red:
                SetCameraTransform(redTeamPosition, redTeamRotation);
                break;

            case Team.Blue:
                SetCameraTransform(blueTeamPosition, blueTeamRotation);
                break;

            default:
                Debug.LogError(
                    $"MapPinAreaPanelCameraController: Invalid team value: {teamSwitchController.CurrentTeam}",
                    this);
                break;
        }
    }

    private void SetCameraTransform(Vector3 position, Vector3 rotation)
    {
        mapCamera.transform.SetPositionAndRotation(
            position,
            Quaternion.Euler(rotation));
    }
}