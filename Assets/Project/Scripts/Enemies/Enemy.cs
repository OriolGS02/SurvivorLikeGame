using UnityEngine;

public class Enemy : Character
{
    [SerializeField]
    Transform target;

    [SerializeField]
    float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ChaseTraget(); 
    }

    public void ChaseTraget() 
    {
        Vector3 targetpos= new Vector3(target.position.x,transform.position.y,target.position.z);

        if (Vector3.Distance(transform.position, targetpos) > 3) 
        {
            
            transform.position = Vector3.MoveTowards(transform.position, targetpos, speed * Time.deltaTime);
            
        }
    }
}
