using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionArea : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision col)
    {
        Debug.Log(gameObject.name + " colisionó con el varbudo " + col.gameObject.name);
        if(col.gameObject.CompareTag("Pickable"))
        {
            Destroy(col.gameObject);
        }
        //}else if(col.gameObject.name == "CuboIndestructible"){
        //Debug.Log("No le dio para el segundo");
        //}
    }

}
