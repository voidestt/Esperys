using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [Header("Пул машин")]
    public CarPool carPool;

    [Header("Все полосы")]
    public RoadLane[] lanes;

    void Update()
    {
        foreach (var lane in lanes)
        {
            if (Time.time >= lane.nextSpawnTime)
            {
                Car car = carPool.GetCar(lane.startPoint, lane.endPoint, lane.speed);

                lane.nextSpawnTime = Time.time + Random.Range(lane.minSpawnInterval, lane.maxSpawnInterval);
            }
        }
    }
}