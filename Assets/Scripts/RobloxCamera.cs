using UnityEngine;
using UnityEngine.EventSystems;

public class RobloxCamera : MonoBehaviour
{
    [Header("Mục tiêu theo dõi")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.5f, 0f); 

    [Header("Cài đặt xoay & Zoom")]
    public float mouseSensitivity = 4f;
    public float zoomSpeed = 5f;
    public float distance = 5f;
    public float minDistance = 1.5f;
    public float maxDistance = 12f;

    [Header("Giới hạn góc ngẩng/cúi")]
    public float minVerticalAngle = -35f;
    public float maxVerticalAngle = 70f;

    [Header("Chống xuyên tường")]
    public LayerMask collisionLayers = ~0;

    private float yaw = 0f;
    private float pitch = 15f;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;
        
        if (Input.GetMouseButton(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
        
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + targetOffset;
        Vector3 desiredPosition = focusPoint - (rotation * Vector3.forward * distance);
        
        if (Physics.Linecast(focusPoint, desiredPosition, out RaycastHit hit, collisionLayers))
        {
            desiredPosition = hit.point + hit.normal * 0.2f;
        }

        transform.rotation = rotation;
        transform.position = desiredPosition;
        
        if (Input.GetMouseButton(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                return;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}