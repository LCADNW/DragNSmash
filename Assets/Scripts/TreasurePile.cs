using UnityEngine;

public class TreasurePile : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DragonMovement player = other.GetComponent<DragonMovement>();

            if (player != null)
            {
                player.Win();

                Destroy(gameObject);
            }
        }
    }
}