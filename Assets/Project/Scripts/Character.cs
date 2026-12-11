using UnityEngine;

public class Character : MonoBehaviour
{
    public float maxHealth;
    protected float currentHealth;
    protected float damage;

    private void Start()
    {
        currentHealth=maxHealth;
    }

    public virtual void TakeDamage(float damage) 
    {
        currentHealth-=damage;
        if (currentHealth < 0) 
        {
            Die();
        }    
    }

    public virtual void Die() 
    {
        gameObject.SetActive(false);
    }

}
