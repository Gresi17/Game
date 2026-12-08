using UnityEngine;

public class Camera : MonoBehaviour
{
    public float followSpeed = 2f;
    public float cameraDistance = -12f;
    public Transform Target;
    // Update is called once per frame
    void Update()
    {
        Vector3 newwPos = new Vector3(Target.position.x, Target.position.y, cameraDistance);
        transform.position = Vector3.Slerp(transform.position, newwPos, followSpeed);
    }
}
