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
    }

    public override void Die()
    {
        base.Die();
    }
}
