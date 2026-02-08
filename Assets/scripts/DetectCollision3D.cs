using UnityEngine;

public class DetectCollision3D : MonoBehaviour
{
    // Khi va chạm thật (Is Trigger = false)
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision với: " + collision.gameObject.name);
    }

    // Khi đi vào vùng Trigger (Is Trigger = true)
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger với: " + other.name);
    }
}
