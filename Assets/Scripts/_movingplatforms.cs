using DG.Tweening;

using UnityEngine;

public class _movingplatforms : MonoBehaviour
{

    public float offset;
   
   public  enum movement
    {
        horizontal_movement,
        vertical_movement,
    }

    public float duration;

    public movement mov;

    // Start is called before the first frame update
    void Start()
    {
        platform_movment();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
       if( collision.gameObject.CompareTag("Player"))
            {
              collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    public void platform_movment()
    {
        if (mov == movement.horizontal_movement)
        {
            transform.DOMove(new Vector2(transform.position.x + offset, transform.position.y ), duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);

        }
        
        if(mov == movement.vertical_movement)
        {
            transform.DOMove(new Vector2(transform.position.x , transform.position.y + +offset), duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);

        }
    }
}
