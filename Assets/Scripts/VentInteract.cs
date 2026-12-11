using UnityEngine;

public class VentInteract : MonoBehaviour
{
    [Header("Cài đặt UI & Phím")]
    public GameObject interactButton;
    public KeyCode interactKey = KeyCode.E;

    public bool isPlayerNear = false;

    void Start()
    {
        if (interactButton != null)
        {
            interactButton.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(interactKey))
        {
            OpenVent();
        }
    }
    
    public void OpenVent()
    {
        if (isPlayerNear)
        {

            if (interactButton != null)
            {
                interactButton.SetActive(false);
            }

            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (interactButton != null)
            {
                interactButton.SetActive(true); 
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (interactButton != null)
            {
                interactButton.SetActive(false); 
            }
        }
    }
}