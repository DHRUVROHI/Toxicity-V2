using DG.Tweening;

using UnityEngine;

public class _Enemymovement : MonoBehaviour
{
    public float rotate_duration = 1.0f;
    public float duration = 1.0f;
    
    public float offset =  1.0f;
    public float rotate_offset = 1.0f;
    Vector3 baserotation;

    public enum movement
    {
        horizontal_movement,
        vertical_movement,
    }
    // Start is called before the first frame update
    public movement mov;

    void Start()
    {
        enemy_movment();
        rotate_wheel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enemy_movment()
    {
        if (mov == movement.horizontal_movement)
        {
            transform.DOMove(new Vector2(transform.position.x + offset, transform.position.y), duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        }

        if (mov == movement.vertical_movement)
        {
            transform.DOMove(new Vector2(transform.position.x , transform.position.y + offset), duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        }
    }

    public void rotate_wheel()
    {
        
        transform.DORotate(new Vector3(0, 0, rotate_offset),rotate_duration).SetRelative().SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear);

    }

}
