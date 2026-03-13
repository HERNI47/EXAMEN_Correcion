using UnityEngine;

public class BoxScript : MonoBehaviour
{
    private float speedY = 2f; //definimos variable de velocidad en Y
    
    void Start()
    {
        
    }

    void Update()
    {
        transform.position += Vector3.down * speedY * Time.deltaTime; // y con esto la hacemos caer 
    }


}