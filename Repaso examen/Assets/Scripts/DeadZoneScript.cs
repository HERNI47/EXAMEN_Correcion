using UnityEngine;

public class DeadZoneScript : MonoBehaviour
{
    [SerializeField] private GameObject gameManager; // OJO que en el inspector hagra que ponerle los valores tambien al gamemanager, los spawn points,el prefab de la caja, y el texto del canvas, y luego poner el gamemanager en la deadzone
                                                     
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) //esto es para que detecte al objeto llamado player
        {
            //destruimos al player
            Destroy(collision.gameObject);
            gameManager.GetComponent<GameManagerScript>().SetGameOver(); // esto es para que cuando el jugador caiga ponga game over(se activa ese metodo)
        }

        else if (collision.gameObject.name.StartsWith("Box")) //esto es para que detecte al objeto llamado Box, se puede usar el startswith o el compare tag da igual
        {
            //destruimos las cajas que bajan
            Destroy(collision.gameObject);
            gameManager.GetComponent<GameManagerScript>().IncreaseScore(); // esto es para que aumente la score cuando la caja se elimine abajo (==)
        }
    }
}
