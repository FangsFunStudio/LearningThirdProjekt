using UnityEngine;

public class MovingAround : MonoBehaviour
{
    public Rigidbody2D shipRigidbody2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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

            }

            if (Input.GetKey(KeyCode.UpArrow))
            {

                postion = Vector2.up;
            }

            if (Input.GetKey(KeyCode.RightArrow)){
            
                postion = Vector2.right;

            }

            if (Input.GetKey(KeyCode.LeftArrow)) {

                postion = Vector2.left;
            }

            shipRigidbody2D.linearVelocity = postion * 10f;

        }
    }
}
