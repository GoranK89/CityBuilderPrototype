using UnityEngine;
using Unity.Cinemachine;

public class CameraHandler : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cinemachineVirtualCamera;

    private float ortographicSize;
    private float targetOrtographicSize;

    private void Start()
    {
        ortographicSize = cinemachineVirtualCamera.Lens.OrthographicSize;
        targetOrtographicSize = ortographicSize;
    }

    private void Update()
    {
        HandleMovement();
        HandleZoom();
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = new Vector3(x, y).normalized;
        float moveSpeed = 50f;

        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleZoom()
    {
        float zoomAmount = 2f;
        targetOrtographicSize += -Input.mouseScrollDelta.y * zoomAmount;

        float minOrtographicSize = 10f;
        float maxOrtographicSize = 30f;

        targetOrtographicSize = Mathf.Clamp(targetOrtographicSize, minOrtographicSize, maxOrtographicSize);

        float zoomSpeed = 5f;
        ortographicSize = Mathf.Lerp(ortographicSize, targetOrtographicSize, Time.deltaTime * zoomSpeed);

        cinemachineVirtualCamera.Lens.OrthographicSize = ortographicSize;
    }
}
