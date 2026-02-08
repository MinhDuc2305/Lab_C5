using UnityEngine;

public class PushObject : MonoBehaviour
{
    void Start()
    {
        GetComponent<Rigidbody>().AddForce(Vector3.forward * 5, ForceMode.Impulse);
    }
}
