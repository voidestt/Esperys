using UnityEngine;

public class Car : MonoBehaviour
{
    [HideInInspector] public CarPool pool;
    [HideInInspector] public Transform startPoint;
    [HideInInspector] public Transform endPoint;
    [HideInInspector] public float speed = 8f;

    private bool isActive = false;

   
    public void Initialize(Transform start, Transform end, float moveSpeed, CarPool ownerPool)
    {
        startPoint = start;
        endPoint = end;
        speed = moveSpeed;
        pool = ownerPool;
        isActive = true;

        transform.position = startPoint.position;
        transform.rotation = startPoint.rotation;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!isActive) return;

    
        transform.position = Vector3.MoveTowards(
            transform.position,
            endPoint.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, endPoint.position) < 0.1f)
        {
            isActive = false;
            pool.ReturnCar(this);
        }
    }
}