using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

public class Enemigo : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Vector2 initialPosition = new Vector2(9.5f,4.38f);
    [SerializeField] float limitLeft = -10f;
    [SerializeField] float limitRight = 10f;
    private Stack<GameObject> stack;
    public Spawner spawner;

    private void Update()
    {
        //Comprobar si esta al limite de la izquierda
        if(_rb.position.x <= limitLeft)
        {
            //Cambiar la velocidad para ir a la derecha
            _rb.linearVelocityX = limitRight;
            //Que cuando este a la izquierda baje
            initialPosition.y = initialPosition.y - 0.1f;
            initialPosition.x = _rb.position.x;
            _rb.position = initialPosition;            
        }
        //Comprobar si esta al limite de la derecha
        if(_rb.position.x >=  limitRight)
        {
            //Cambiar la velocidad para ir a la izquierda
            _rb.linearVelocityX = limitLeft;
        }
        _rb.rotation = _rb.rotation + 10;
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == 9)
        {
            Destroy(collision.gameObject);
            //Destroy(gameObject);
            spawner.EnemiesStack.Push(gameObject);
            gameObject.SetActive(false);
        }
    }
    void Start()
    {
        _rb.linearVelocityX = 10;
        _rb.position = initialPosition;
    }

}
