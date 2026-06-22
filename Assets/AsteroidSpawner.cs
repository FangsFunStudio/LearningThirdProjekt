using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public float timer = 0; 
    public float smallTimer = 0; 
    public int spawnRate = 3;
    public int smallSpawnRate = 2;
    public GameObject asteroidBig;
    public GameObject asteroidSmall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer = timer + Time.deltaTime;
        smallTimer = smallTimer + Time.deltaTime;

        if (timer >= spawnRate)
        {



            if (asteroidBig != null)
            {
                float AsteroidBigXPosition = Random.Range(-8, 8);
                Vector3 newAsteroidBigPosition = new Vector3(AsteroidBigXPosition, 6, 0);

                Instantiate(asteroidBig, newAsteroidBigPosition, Quaternion.Euler(0, 0, Random.Range(0, 360)));
            }
            timer = 0;
        }
        if (smallTimer >= smallSpawnRate)
        {
            if (asteroidSmall != null)
            {

                float AsteroidSmallXPosition = Random.Range(-8, 8);
                Vector3 newAsteroidSmallPosition = new Vector3(AsteroidSmallXPosition, 6, 0);
                Instantiate(asteroidSmall, newAsteroidSmallPosition, Quaternion.Euler(0, 0, Random.Range(0, 360)));

            }
            smallTimer = 0;

        }
    }
}
