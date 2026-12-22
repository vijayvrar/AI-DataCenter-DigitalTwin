using UnityEngine;

public class ServerRackProximityDebug : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);

        if (other.GetComponent<CharacterController>() != null)
        {
            Debug.Log("SUCCESS: Player entered server rack area.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Trigger exited by: " + other.name);

        if (other.GetComponent<CharacterController>() != null)
        {
            Debug.Log("SUCCESS: Player exited server rack area.");
        }
    }
}
