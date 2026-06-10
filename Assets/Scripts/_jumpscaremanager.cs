
using System.Collections;

using UnityEngine;
using UnityEngine.Video;

public class _jumpscaremanager : MonoBehaviour
{
    public enum jumpscare
    {
    
       blackandwhite,
       Go_back,
       Go_back_two,
       first_jumpscare,
       second_jumpscare,
       footstep,
       falling_jumpscare,

    
    }

    public AudioSource GlobalAmbience;
    public AudioSource silence;

    public jumpscare scare;
    //black and white jumpscare
    public VideoPlayer bl_wh_jumpscare_player;
    public GameObject jumpscareUI;
    public Transform target;
    public float freezetime = 2f;


    //go back jumpscare
    public GameObject go_back;
    public GameObject go_back_two;
    public AudioSource glitch_sound;

   //rat jumpscare
    public Vector3 offset;
    public GameObject rat_jumpscaree;
    public Animator rat_jumpscare;
    public AudioSource jumpscare1;
    public AudioSource jumpscare2;
    public float time;

    public AudioSource footstep_audio;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        //Black and white jumpscare
        if(collision.CompareTag( "Player") && scare == jumpscare.blackandwhite)
        {
            Time.timeScale = 0f;
            jumpscareUI.SetActive(true);
            bl_wh_jumpscare_player.Play();
            glitch_sound.Play();
            StartCoroutine("Resmeafterdelay");
            collision.transform.position  = target.transform.position;
        }
        //GO BAck jumpscare

        if(collision.CompareTag("Player") && scare == jumpscare.Go_back)
        {
            Time.timeScale = 0f;
            go_back.SetActive(true);
            glitch_sound.Play();
            StartCoroutine("Resumeaftergobackjumpscare");

        }

        // GO back 2 jumpscare
        if (collision.CompareTag("Player") && scare == jumpscare.Go_back_two)
        {
            Time.timeScale = 0f;
            go_back_two.SetActive(true);
            glitch_sound.Play();
            StartCoroutine("Resumeafter_two_gobackjumpscare");

        }

        // First Gp_jumpscare
        if(collision.CompareTag("Player") && scare == jumpscare.first_jumpscare)
        {
          
            Camera_shake.instance.shake();
            rat_jumpscaree.SetActive(true);
           // rat_jumpscare.Play("Jumpscare_gp");
            rat_jumpscare.SetTrigger("isright");
            jumpscare1.Play();
            jumpscare2.Play();
            StartCoroutine("Resumeafterjumpscare");
        }

        //Second Gp_jumpscare
        if(collision.CompareTag("Player") && scare == jumpscare.second_jumpscare)
        {
            Camera_shake.instance.shake();
            rat_jumpscaree.SetActive(true);
            rat_jumpscare.SetTrigger("isup");
            jumpscare1.Play();
            jumpscare2.Play();
            StartCoroutine("Resumeafterjumpscare");

        }

        //footstep jumpscare

        if(collision.CompareTag("Player") && scare == jumpscare.footstep)
        {
            footstep_audio.Play();
            GlobalAmbience.Stop();
            silence.Stop();

        }

        // falling jumpscare

        if (collision.CompareTag("Player") && scare == jumpscare.falling_jumpscare)
        {
            Time.timeScale = 0f;
            GlobalAmbience.Stop();
            silence.Stop();
            StartCoroutine("scude_jumpscare"  ,collision);
         
        }
    }

    // jumpscare footstep exit
    private void  OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && scare == jumpscare.footstep)
        {
            footstep_audio.Stop();
            GlobalAmbience.Play();
            silence.Play();
        }
    }


   IEnumerator Resmeafterdelay()
     {
        yield return new WaitForSecondsRealtime(freezetime);
        glitch_sound.Stop();
        Time.timeScale = 1f;
        jumpscareUI.SetActive(false);
        Destroy(gameObject);
     }

    IEnumerator Resumeaftergobackjumpscare()
    {
        yield return new WaitForSecondsRealtime(freezetime);
        glitch_sound.Stop();
        Time.timeScale = 1f;
        go_back.SetActive(false);
        Destroy(gameObject);
    }

    IEnumerator Resumeafter_two_gobackjumpscare()
    {
        yield return new WaitForSecondsRealtime(freezetime);
        glitch_sound.Stop();
        Time.timeScale = 1f;
        go_back_two.SetActive(false);
        Destroy(gameObject);
    }






    IEnumerator Resumeafterjumpscare()
    {
        yield return new WaitForSecondsRealtime(freezetime);
        jumpscare1.Stop();
        jumpscare2.Stop();
        rat_jumpscaree.SetActive(false);
        Destroy(gameObject);   
    }








    IEnumerator scude_jumpscare(Collider2D collision)
    {
        yield return new WaitForSecondsRealtime(freezetime);
        go_back.SetActive(true);
        yield return new WaitForSecondsRealtime(freezetime);
        go_back.SetActive(false);
        jumpscareUI.SetActive(true);
        bl_wh_jumpscare_player.Play();
      
        yield return new WaitForSecondsRealtime(freezetime);
        collision.transform.position = target.transform.position;
         
        jumpscareUI.SetActive(false);
     
        bl_wh_jumpscare_player.Stop();
        GlobalAmbience.Play();
        silence.Play();
        Time.timeScale = 1f;
        Destroy(gameObject);

    }
}
