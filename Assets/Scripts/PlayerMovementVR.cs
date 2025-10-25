using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PlayerMovementVR : MonoBehaviour
{
    public float moveSpeed = 3f;
    public XRRayInteractor leftRay;
    public XRRayInteractor rightRay;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Simple WASD Movement (for debug or hybrid VR control)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v).normalized * moveSpeed;
        Vector3 worldMove = transform.TransformDirection(move);

        rb.MovePosition(transform.position + worldMove * Time.deltaTime);

        // Teleportation (if you want quick move on 'G')
        if (Input.GetKeyDown(KeyCode.G))
        {
            RaycastHit hit;
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 10f))
            {
                transform.position = hit.point + Vector3.up * 1f;
            }
        }
    }
}
