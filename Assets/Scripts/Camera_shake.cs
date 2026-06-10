
using System.Collections;

using UnityEngine;

public class Camera_shake : MonoBehaviour
{
    public static Camera_shake instance;
    // Start is called before the first frame update
    Vector3 original_pos;
    [SerializeField] private float offset_X;
    [SerializeField] private float offset_Y;
    public float duration = 1.0f;
    public float magintude = 1.0f;


    public void Awake()
    {
        if(instance  == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void shake()
    {
        StopAllCoroutines();
        StartCoroutine("shake_start");
    }


    IEnumerator shake_start()
    {
        original_pos = transform.localPosition;
        offset_X = Random.Range(-1, 1) * magintude ;
        offset_Y = Random.Range(-1, 1) * magintude ;
        float jumpscare_passed = 0f;
        while(jumpscare_passed > duration)
        {
            transform.localPosition = new Vector3(original_pos.x + offset_X , transform.position.y + offset_Y , transform.position.z );
            jumpscare_passed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = original_pos;

    }
}
