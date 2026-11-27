using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class ThirdPersonController : MonoBehaviour
{
    public Transform cam;

    public float movespeed = 6f;
    public float jumpforce = 7f;

    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHight = 1.6f;

    private Rigidbody rd;
    private float yaw;
    private float pitch;

    private void Awake ()
    {
        rd = GetComponent<Rigidbody>();
    }
    void Update()
    {
        
    }
}
