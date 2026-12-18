using UnityEngine;
using System.Collections.Generic;

public class CarPool : MonoBehaviour
{
    
    public Car carPrefab;

    
    public int initialSize = 10;

    private Queue<Car> availableCars = new Queue<Car>();

    void Start()
    {
        for (int i = 0; i < initialSize; i++)
        {
            Car car = Instantiate(carPrefab, transform);
            car.gameObject.SetActive(false);
            availableCars.Enqueue(car);
        }
    }

    /// <summary>
    /// Взять машину из пула (или создать новую, если пул пуст).
    /// </summary>
    public Car GetCar(Transform start, Transform end, float speed)
    {
        Car car;
        if (availableCars.Count > 0)
        {
            car = availableCars.Dequeue();
        }
        else
        {
            
            car = Instantiate(carPrefab, transform);
        }

        car.Initialize(start, end, speed, this);
        return car;
    }

    /// <summary>
    /// Вернуть машину в пул (вызывается из Car).
    /// </summary>
    public void ReturnCar(Car car)
    {
        car.gameObject.SetActive(false);
        availableCars.Enqueue(car);
    }
}