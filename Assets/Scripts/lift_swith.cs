
using System.Collections;
using UnityEngine;

public class lift_swith : MonoBehaviour
{
    // Start is called before the first frame update
    public lift lft;
    public GameObject E;
    public GameObject lift_red_Light;
    public AudioSource lift_sound;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && Input.GetKey(KeyCode.E))
        {
            lft.lift_movement();
            E.SetActive(false);
            lift_red_Light.SetActive(true);
            StartCoroutine(lift_sound_play());

        }
    }
    IEnumerator lift_sound_play()
    {
        lift_sound.Play();
        yield return new WaitForSeconds(10f);
        lift_sound.Stop();
    }
    
}
