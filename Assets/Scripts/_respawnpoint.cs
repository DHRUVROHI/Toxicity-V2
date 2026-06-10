using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _respawnpoint : MonoBehaviour
{
 
    public Vector3 Respawnpoint;

    // Start is called before the first frame update
    void Start()
    {
        Respawnpoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

  public void Respawn()
    {
        transform.position = Respawnpoint;
    }





}
