using UnityEngine;

public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPoints player = other.GetComponent<PlayerPoints>();

            if (player != null)
            {
                player.AddPoints(10);
                Destroy(gameObject);
            }
        }
    }
}
