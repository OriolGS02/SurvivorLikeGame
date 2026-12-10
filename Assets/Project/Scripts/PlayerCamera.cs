using Unity.VisualScripting;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField]
    Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //transform.position = target.position + new Vector3(0, 10, -10);
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = target.position+offset;
        transform.LookAt(target);

    }

    private void LateUpdate()
    {
        
    }
}
