using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public float timer = 0; 
    public float smallTimer = 0; 
    public int spawnRate = 3;
    public int smallSpawnRate = 2;
    public GameObject asteroidBig;
    public GameObject asteroidSmall;
    public float difficultyTimer = 0f;
    public int extraAsteroidsToSpawn = 0;
    public int maxAsteroids = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (maxAsteroids <= 0)
        {
            maxAsteroids = 5;
        }
    }

    // Update is called once per frame
    void Update()
    {
        difficultyTimer = difficultyTimer + Time.deltaTime;
        if (difficultyTimer>= 8f)
        {
            if (extraAsteroidsToSpawn  < maxAsteroids)
            {
                extraAsteroidsToSpawn++;
                Debug.Log("more asteroids will spawn");
            } difficultyTimer = 0f;
        }
        timer = timer + Time.deltaTime;
        smallTimer = smallTimer + Time.deltaTime;

        if (timer >= spawnRate)
        {



            if (asteroidBig != null)
            {
                for (int i = 0; i <= extraAsteroidsToSpawn; i++)
                {
                    float AsteroidBigXPosition = Random.Range(-8, 8);
                    float AsteroidBigYPosition = Random.Range(6, 12);
                    Vector3 newAsteroidBigPosition = new Vector3(AsteroidBigXPosition, AsteroidBigYPosition, 0);

                    Instantiate(asteroidBig, newAsteroidBigPosition, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                }
            }
            timer = 0;
        }
        if (smallTimer >= smallSpawnRate)
        {
            if (asteroidSmall != null)
            { for (int i = 0; i <= extraAsteroidsToSpawn; i++)
                {

                    float AsteroidSmallXPosition = Random.Range(-8, 8);
                    float AsteroidSmallYPosition = Random.Range(8, 18);
                    Vector3 newAsteroidSmallPosition = new Vector3(AsteroidSmallXPosition, AsteroidSmallYPosition, 0);
                    Instantiate(asteroidSmall, newAsteroidSmallPosition, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                }

            }
            smallTimer = 0;

        }
    }
}
