
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_manager : MonoBehaviour
{
    public static Scene_manager instance;
    public float spirit_counter = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
  

    public  void Awake()
    {
      if(instance == null)
        {
            instance = this;
        }
    }
     
public void start()
    {
        SceneManager.LoadScene("Toxicty_chats");
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && spirit_counter >= 3)
        {
            good_Endgame();
        }
        if (collision.CompareTag("Player") && spirit_counter < 3)
        {
            bad_ending();
        }
    }


    public void start_game()
    {
        SceneManager.LoadScene("Main_Game");
    }
    public void good_Endgame()
    {
        SceneManager.LoadScene("Toxicity");
    }
    public void bad_ending()
    {
        SceneManager.LoadScene("No Toxicity");
    }

   public void mainmeu()
    {
        SceneManager.LoadScene("Main_menu");
    }
    public void spirit__counter()
    {
        spirit_counter += 1;
    }

}
