using UnityEngine;

public class ServerRackProximity : MonoBehaviour
{
    [SerializeField] private GameObject infoPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null && infoPanel != null)
        {
            infoPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null && infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }
}
