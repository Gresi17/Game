using UnityEngine;
using UnityEngine.Rendering;

public class Camera : MonoBehaviour
{
    public float followSpeed = 2f;
    public float orthographicSize = 5f;
    public Transform Target;
    private UnityEngine.Camera cam;

    private void Start()
    {
        cam = GetComponent<UnityEngine.Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthographicSize;
    }

    void Update()
    {
        Vector3 newwPos = new Vector3(Target.position.x, Target.position.y, -12f);
        transform.position = Vector3.Slerp(transform.position, newwPos, followSpeed);
    }
}
