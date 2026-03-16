using UnityEngine;

public class CameraRig : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0, 2, -5);
    [SerializeField] float smoothspeed = 2f;

    private void LateUpdate()
    {
        Vector3 desiredposition = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredposition, smoothspeed * Time.deltaTime);
        transform.LookAt(target);
    }
}
