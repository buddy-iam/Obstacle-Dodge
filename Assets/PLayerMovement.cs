using System;
using UnityEngine;

public class PLayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    void Update()
    {
        float xMov = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float zMov = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        transform.Translate(xMov, 0f, zMov);
    }
}
