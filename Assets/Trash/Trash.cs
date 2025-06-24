using UnityEngine;

public class Candy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Candy collected!");
            Object.FindFirstObjectByType<WinManager>().CandyCollected();
            Destroy(gameObject);
        }
    }
}
