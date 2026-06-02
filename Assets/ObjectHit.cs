using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision) {
        GetComponent<MeshRenderer>().material.color = Color.red;
        //Debug.Log("Playre Hit!");
    }
}
