using CameraEngine;
using UnityEngine;

public class OrbitSample : MonoBehaviour
{
    [SerializeField]
    private Transform pivot;

    [SerializeField]
    private Vector2 attitude = Vector2.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        attitude += new Vector2(20f, 50f) * Time.deltaTime * 10f;
        transform.position = OrbitMath.CalculateOrbit(pivot.transform.position, attitude.x, attitude.y, 2f);
    }
}