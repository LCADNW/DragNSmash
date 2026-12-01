using UnityEngine;

public class entitySheep : Entity
{

    public override void Awake()
    {
        base.Awake();
        MaxHealthSet(1);
        healing = 3;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        Entity entity = other.gameObject.GetComponent<Entity>();
        if (entity != null)
        {
            SheepHeal(entity);
            TakeDamage(1);
            HealDamage(3);
            
        }

    }

    public virtual void SheepHeal(Entity target)
    {
        target.HealDamage(healing);
        // interesting interaction. Just like how I get my component up above, you do it here for the Rigidbody and call it a name and set it equal
        // to the target's Rigidbody2D.
    }

    public override void Die()
    {
        base.Die();

    }
}

