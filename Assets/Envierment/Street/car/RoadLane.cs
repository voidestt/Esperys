using UnityEngine;

public class RoadLane : MonoBehaviour
{
    
    public Transform startPoint;   
    public Transform endPoint;    

    
    public float speed = 8f;

    
    public float spawnInterval = 3f; 
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 5f;

    [HideInInspector] public float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}