using UnityEngine;

public class Scorer : MonoBehaviour
{
    int hit = 0;
    public void OnCollisionEnter(Collision collision) {
        hit++;
        Debug.Log("You hit" + hit + "times!");
    }
}
