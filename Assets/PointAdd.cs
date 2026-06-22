using Unity.VisualScripting;
using UnityEngine;

public class PointAdd : MonoBehaviour
{
    public LogicScript pointadd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointadd = GameObject.FindGameObjectWithTag("pointAdd").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        pointadd.addScore();
    }
}
