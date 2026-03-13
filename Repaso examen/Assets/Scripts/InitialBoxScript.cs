using System.Collections;
using UnityEngine;

public class InitialBoxScript : MonoBehaviour
{
    void Start()
    {
        //Opcion 1: destruir (en 10 seg)
        Destroy (gameObject, 10f);
        //Opcion 2: Invoke
        //Invoke ("Destruir", 10f);
        // Opcion 3: Corrutina
        //StartCoroutine(DestruirCorrutina());

    }

    void Update()
    {
        
    }

    /*void Destruir()
    {
        Destroy(gameObject);
    }*/

    /*IEnumerator DestruirCorrutina ()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }*/
}
