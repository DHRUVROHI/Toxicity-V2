
using System.Collections;

using UnityEngine;

public class Dialogue_system : MonoBehaviour
{

    public GameObject[] dialogue;
    public bool isdialogue_start = false;
    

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
        if(collision.CompareTag("Player"))
        {
            isdialogue_start = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Player") &&  Input.GetKeyDown(KeyCode.E) && isdialogue_start)
        {
            
         //   Debug.Log("Trigerred Dialogue");
            
            
                StartCoroutine("dialog_start");
            
        }
    }


    

    public IEnumerator dialog_start()
    {
        dialogue[0].SetActive(true);
        yield return new WaitForSeconds(3);
        dialogue[0].SetActive(false);
        dialogue[1].SetActive(true);
        yield return new WaitForSeconds(3);
        dialogue[1].SetActive(false);
        dialogue[2].SetActive(true);
        yield return new WaitForSeconds(3);
        dialogue[2].SetActive(false);
        dialogue[3].SetActive(true);
        yield return new WaitForSeconds(3);
        dialogue[3].SetActive(false);
        isdialogue_start = false;
    }


}
