using UnityEngine;

public class Hazard : MonoBehaviour
{
    // This runs when the ball physically hits the object
    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object that hit us is the Ball (tagged Player)
        if (collision.gameObject.CompareTag("Player"))
        {
            // Call the LoseLife function we wrote in the GameManager
            if (GameManager.instance != null)
            {
                GameManager.instance.LoseLife();
                Debug.Log("Hazard Hit! Life Lost.");
            }
        }
    }
}