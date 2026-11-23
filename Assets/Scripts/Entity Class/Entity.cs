using Unity.Cinemachine;
using UnityEngine;

public class Entity : MonoBehaviour
{

    [Header("Entity Stats")]

    //have it protected since the max health I don't want to change, and I don't want scripts that don't need to access this access it! 
    protected float maxHealth = 5f;
    //this instead is public because all child scripts will need to access this and it will be unique per child.
    public float currentHealth;
    //allows access from other scripts but doesn't allow them to change value. => is an easy way to get/set.
    public float CurrentHealth => currentHealth;
    public float damage;
   
    
    
    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        Debug.Log("awake played");
    }
    
    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("took damage");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        
        Destroy(gameObject);
    }
}
