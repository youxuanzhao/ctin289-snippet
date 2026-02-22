using UnityEngine;
using System.Collections;

public class DestroySelf : MonoBehaviour
{
    public float delay = 3f;
    //Delay in seconds before destroying the gameobject

    void Start ()
    {
        Destroy (gameObject, delay);
    }
}