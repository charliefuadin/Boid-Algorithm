using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;
public class InitializeManager : MonoBehaviour
{
    [Header("Spawn Tuning")]
    [SerializeField] private float spawnRadius;
    [SerializeField] private int boidAmount;
    [SerializeField] private int center;


    [Header("Spawn Tuning")]
    [SerializeField] private GameObject boid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BoidRadiusSpawn(boidAmount, spawnRadius, center);
    }

    //Method for hindering clustering in the center
    //Later make it so I will be able to click spawn these guys
    private void BoidRadiusSpawn(int spawnAmount, float maxRadius, float center) 
    {
        for (int i = 0; i < spawnAmount; i++)
        {   
            float randomRadius = Random.Range(0f, 1f);
            float radius = maxRadius * Mathf.Sqrt(randomRadius);

            float randomAngle = Random.Range(0f, 1f);
            float angle = (2 * Mathf.PI) * randomAngle;

            float possibleX = center + (radius * Mathf.Cos(angle));
            float possibleY = center + (radius * Mathf.Sin(angle));

            Vector2 spawnPosition = new Vector2(possibleX, possibleY);
            Quaternion spawnRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            Instantiate(boid, spawnPosition, spawnRotation);
        }
    }
    private void RandomBoidType(GameObject boid)
    {
        //Randomize the scaling and sprite of the gameobject here
    }

}
