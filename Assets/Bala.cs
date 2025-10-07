using UnityEngine;

public class Bala : MonoBehaviour
{
    private InputSystem_Actions inputActions;
    [SerializeField] private Rigidbody2D _rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb.linearVelocity = new Vector2(0, 5);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
