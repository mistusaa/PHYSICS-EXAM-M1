using UnityEngine;

public class Target : MonoBehaviour
{
    public int pointValue = 10;

    // This must be spelled exactly like this (capital O, T, and E)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Tell the GameManager to add points
            GameManager.instance.AddScore(pointValue);
            
            Destroy(gameObject); 
        }
    }
}