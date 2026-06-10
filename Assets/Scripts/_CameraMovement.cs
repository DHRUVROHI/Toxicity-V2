
using UnityEngine;

public class _CameraMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform player_pos;
    public Vector3 offset;
    public float smooth_movment = 2.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        camera_movement();
    }

    public void camera_movement()
    {
       Vector3 Target = player_pos.position + offset;
       transform.position = Vector3.Lerp(transform.position , Target , smooth_movment);
    }
}
