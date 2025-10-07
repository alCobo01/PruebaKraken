using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private float timeBetweenEnemies;
    [SerializeField] private GameObject Enemy;
    private float timeSpan = 5f;
    [SerializeField] private Vector2 initialPositionEnemy = new Vector2(9.5f, 4.38f);
    private float nextTimeSpan = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time >= nextTimeSpan)
        {
            if(EnemiesStack.Peek() == null)
            {

                Instantiate(Enemy, initialPositionEnemy, Quaternion.identity);
            }
            else
            {
                GameObject enemy = EnemiesStack.Pop();
                enemy.SetActive(true);
                enemy.transform.position = initialPositionEnemy;
            }
            nextTimeSpan = Time.time + timeSpan;
        }
    }
    

    //Stack
    public int bullets = 0;
    public Stack<GameObject> EnemiesStack = new Stack<GameObject>();
    public void Push(GameObject obj)
    {
        EnemiesStack.Push(obj); //Add an object
    }
    public void Pop()
    {
        EnemiesStack.Pop().SetActive(true); //Returns object and deletes from stack
    }
    public void Peek()
    {
        Debug.Log(EnemiesStack.Peek()); //Returns object without deleting it
    }
}
