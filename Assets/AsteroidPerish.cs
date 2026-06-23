using Unity.VisualScripting;
using UnityEngine;

public class AsteroidPerish : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D perishCollider)
    {
        if (perishCollider.gameObject.CompareTag("asteroid"))
        {
            Destroy(perishCollider.gameObject);
        }
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
    }

    // Update is called once per frame 
    void Update()
    {
    }
}
