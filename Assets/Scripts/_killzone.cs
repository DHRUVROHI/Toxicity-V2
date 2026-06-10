
using UnityEngine;

public class _killzone : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            _respawnpoint rs = collision.GetComponent<_respawnpoint>();
            rs.Respawn();
        }
    }
    
}
