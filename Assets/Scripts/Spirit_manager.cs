
using UnityEngine;

public class Spirit_manager : MonoBehaviour
{
    public static Spirit_manager instance;
    public enum spirit
    {
        spirit1,
        spirit2, 
        spirit3,
    }
   
    public spirit sp;
    public GameObject sp_1;
    public GameObject sp_2;
    public GameObject sp_3;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
      
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && sp == spirit.spirit1)
        {
          //  spiritcounter();
            sp_1.SetActive(true);
            Scene_manager.instance.spirit__counter();
            Destroy(gameObject);
            
        }

        if(collision.CompareTag("Player") && sp == spirit.spirit2)
        {
           // spiritcounter();
            sp_2.SetActive(true);
            Scene_manager.instance.spirit__counter();
            Destroy(gameObject);
        }

        if(collision.CompareTag("Player") &&  sp == spirit.spirit3)
        {
            //spiritcounter();
            sp_3.SetActive(true);
            Scene_manager.instance.spirit__counter();
            Destroy(gameObject);
        }
    }





}
