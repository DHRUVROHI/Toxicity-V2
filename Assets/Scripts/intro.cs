using System.Collections;

using UnityEngine;

public class intro : MonoBehaviour
{

    public GameObject intro1;
    public GameObject intro2;
    public GameObject intro3;
    public GameObject intro4;
    public GameObject[] spirit;
    
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("introo");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator introo()
    {
        yield return new WaitForSeconds(1); 
        intro1.SetActive(true);
        yield return new WaitForSeconds(2);
        intro2.SetActive(true);
        yield return new WaitForSeconds(2);
        intro3.SetActive(true);
        yield return new WaitForSeconds(2);
        intro4.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        spirit[0].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        spirit[1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        spirit[2].SetActive(true);
        yield return new WaitForSeconds(2);
        Scene_manager.instance.start_game();
        
    }

}
