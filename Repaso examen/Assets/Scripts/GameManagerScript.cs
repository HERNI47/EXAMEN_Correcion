
using UnityEngine;
using TMPro;
public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject SpawnPoint1; // todo esto lo ponemos asi para poder cambiarlo desde unity
    [SerializeField] private GameObject SpawnPoint2;
    [SerializeField] private GameObject SpawnPoint3;
    [SerializeField] private GameObject boxPrefab;
    [SerializeField] private TMP_Text scoreText;
    bool gameOver = false;
    int score = 0;

    void Start()
    {
        InvokeRepeating("SpawnBox", 2f, 2f); // a partir de 2 s cada 2 seg aparaceren cajas
    }

    void Update()
    {
        
    }

    public void SetGameOver() // para que aparezca el game over
    {
        gameOver = true;
        scoreText.text = "Game over";
    }
    public void IncreaseScore() // para que se sumen puntos, LLAMAREMOS a sumar puntos desde el script deadzone, para que se sumen al eliminar cajas
    {
        if (gameOver == false)
        {
            score++;
            scoreText.text = "Score: " + score; 
        }
        
    }

    void SpawnBox()
    {
        int SpawnPointIndex = Random.Range(0, 3); // esto es para que las cajas aparezcan en tres sitios random 

        Vector3 spawnPosition;
        switch(SpawnPointIndex)
        {
            case 0:
                spawnPosition = SpawnPoint1.transform.position;
                break;
            case 1:
                spawnPosition = SpawnPoint2.transform.position;
                break;
            case 2:
                spawnPosition = SpawnPoint3.transform.position;
                break;
            default:
                spawnPosition = SpawnPoint3.transform.position;// esto es un por si acaso porque unity es cabeson
                break;
        }

        Instantiate(boxPrefab, spawnPosition, Quaternion.identity); // esto es para que las cajas se creen
    }

}
