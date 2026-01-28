using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    public Transform sun;

    [Header("Orbit Radius")]
    public float minOrbitRadius = 200f;
    public float maxOrbitRadius = 600f;

    [Header("Orbit Motion")]
    public float orbitSpeed = 10f;   // degrees per second
    public float rotationSpeed = 20f;

    float orbitRadius;
    float angle;
    Quaternion orbitRotation;

    void Start()
    {
   
        angle = Random.Range(0f, 360f);

   
        orbitRadius = Random.Range(minOrbitRadius, maxOrbitRadius);

        Vector3 randomAxis = Random.onUnitSphere;
        orbitRotation = Quaternion.AngleAxis(
            Random.Range(0f, 360f),
            randomAxis
        );
    }

    void Update()
    {
        angle += orbitSpeed * Time.deltaTime;
        float rad = angle * Mathf.Deg2Rad;

    
        Vector3 offset = new Vector3(
            Mathf.Cos(rad),
            0f,
            Mathf.Sin(rad)
        ) * orbitRadius;

     
        offset = orbitRotation * offset;

        transform.position = sun.position + offset;

       
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
