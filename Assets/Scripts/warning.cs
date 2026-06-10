using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

public class warning : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("warninggg");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator warninggg()
    {
        yield return new WaitForSeconds(5);

        SceneManager.LoadScene("Main_menu");
    }
}
