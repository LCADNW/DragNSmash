using UnityEngine;

public class entityBarricade : Entity
{
    [Header("Barricade Stats")]
    [SerializeField] float contactDamage = 1f;
    [SerializeField] float knockbackForce = 5f;

    [SerializeField] Rigidbody2D rb;


    private void Start()
    {
        maxHealth = 3f;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
       Entity entity = other.gameObject.GetComponent<Entity>();
        if (entity != null)
        {
            BarricadeAttack(entity);
            TakeDamage(3);
        }

    }

   public virtual void BarricadeAttack(Entity target)
    {
        target.TakeDamage(contactDamage);
        // interesting interaction. Just like how I get my component up above, you do it here for the Rigidbody and call it a name and set it equal
        // to the target's Rigidbody2D.
        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();

        if (targetRb != null)
        {
            // now making a Vector 2 called "knockback direction" for the target's knockback, and makes it equal to the target's position
            // and subtracts it from the Barricade's position, then normalizing it keeping it stable
            Vector2 knockbackDirection = (target.transform.position - transform.position).normalized;
            targetRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }
    }

    public override void Die()
    {
        base.Die();
    }
}
