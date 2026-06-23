using UnityEngine;

public class MovingAround : MonoBehaviour
{
    public Rigidbody2D shipRigidbody2D;
    public LogicScript logic;
    public bool shipIsAlive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
        shipIsAlive = true;
        if (shipRigidbody2D == null)
        {
            shipRigidbody2D = GetComponent<Rigidbody2D>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (shipRigidbody2D != null)
        {
          
                Vector2 postion = Vector2.zero;


                if (Input.GetKey(KeyCode.DownArrow))
                {

                    postion = Vector2.down;
                    Debug.Log("down");
                }

                if (Input.GetKey(KeyCode.UpArrow))
                {

                    postion = Vector2.up;
                    Debug.Log("up");
                }

                if (Input.GetKey(KeyCode.RightArrow))
                {

                    postion = Vector2.right;
                    Debug.Log("right");

                }

                if (Input.GetKey(KeyCode.LeftArrow))
                {

                    postion = Vector2.left; Debug.Log("left");
                }
                shipRigidbody2D.linearVelocity = postion * 10f;



            
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("asteroid"))
        {
            Debug.Log("Hit an asteroid!");
            logic.gameOver();
            shipIsAlive = false;
        }
    }
}
