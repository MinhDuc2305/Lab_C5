using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public Vector3 direction = Vector3.forward;
    public float speed = 2f;

    void OnTriggerStay(Collider other)
    {
        CharacterController cc = other.GetComponent<CharacterController>();
        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (cc != null)
        {
            cc.Move(direction * speed * Time.deltaTime);
        }

        if (rb != null)
        {
            rb.MovePosition(rb.position + direction * speed * Time.deltaTime);
        }
    }
}
