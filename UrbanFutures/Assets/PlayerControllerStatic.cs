using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PlayerControllerStatic : MonoBehaviour
{
    Rigidbody rb;
    AudioSource src;
    Vector3 force = Vector3.zero;
    public Transform camera;
    private InputDevice target;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        src = GetComponent<AudioSource>();
        force.z = 1;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
