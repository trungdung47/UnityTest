using UnityEngine;

public class ButtonCheckPoint : MonoBehaviour
{
    [Header("1. Danh sách Platform cần bật")]
    public GameObject[] hiddenPlatforms;

    [Header("2. Điểm hồi sinh (Tùy chọn)")]
    [Tooltip("Kéo 1 Empty Object vào để làm điểm hồi sinh. Nếu để trống sẽ lấy vị trí của Char9 lúc kích hoạt.")]
    public Transform customSpawnPoint;

    [Header("3. Kiểu tương tác & Hiệu ứng nút 3D")]
    public bool clickToActivate = false;
    public Color activatedColor = Color.green;
    public Vector3 pressOffset = new Vector3(0f, -0.05f, 0f);

    private bool isActivated = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!clickToActivate && !isActivated && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            ActivateCheckpoint(player);
        }
    }
    
    private void OnMouseDown()
    {
        if (clickToActivate && !isActivated)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            PlayerMovement player = (playerObj != null) ? playerObj.GetComponent<PlayerMovement>() : null;
            ActivateCheckpoint(player);
        }
    }

    private void ActivateCheckpoint(PlayerMovement player)
    {
        isActivated = true;
        
        if (hiddenPlatforms != null)
        {
            foreach (GameObject platform in hiddenPlatforms)
            {
                if (platform != null)
                {
                    platform.SetActive(true);
                }
            }
        }
        
        if (player != null)
        {
            Vector3 spawnPos = (customSpawnPoint != null) ? customSpawnPoint.position : player.transform.position;
            player.SetCheckpoint(spawnPos);
        }
        
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = activatedColor;
        }
        transform.localPosition += pressOffset;
    }
}