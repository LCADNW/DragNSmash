using UnityEngine;

public class entityBarricade : Entity
{
    [Header("Barricade Stats")]
    [SerializeField] private float contactDamage = 1f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

        }
    }

   
}
