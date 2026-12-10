using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    PlayerInputReader inputs;
    CharacterController characterController;
    Vector3 movement;
    [Header("Movement")]
    [SerializeField]
    float speed=10;
    
    Transform camTransform;


    [Header("Rotation")]
    [SerializeField]
    LayerMask LayerMask;
    [SerializeField]
    float rotationSpeed;
    Vector3 hitpoint = new Vector3();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        inputs = GetComponent<PlayerInputReader>(); 
        camTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Rotation();
        characterController.Move(movement*speed*Time.deltaTime);
    }

    void Movement() 
    {
        Vector2 rawmove = inputs.Move;
        
        
        movement = rawmove.x*camTransform.right+rawmove.y*camTransform.forward;
        movement.y = 0;
        movement.Normalize();

    }
    void Rotation() 
    {
        Ray ray= Camera.main.ScreenPointToRay(inputs.Aim);
        
        
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, LayerMask)) 
        {
            hitpoint = hit.point;
        }

        Vector3 direction = hitpoint - transform.position;
        direction.y = 0;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotationSpeed);

    }
}
