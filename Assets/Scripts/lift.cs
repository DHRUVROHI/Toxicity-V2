using DG.Tweening;

using UnityEngine;

public class lift : MonoBehaviour
{
    // Start is called before the first frame update
    
    public float offset;
    public float duration;


   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    public void lift_movement()
    {
        transform.DOMove(new Vector2(transform.position.x, transform.position.y + offset), duration);
    }
}
