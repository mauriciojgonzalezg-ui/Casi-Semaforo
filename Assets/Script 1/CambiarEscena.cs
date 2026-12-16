using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    // Para comenzar a jugar
    public void TusPapasSonHermanos()
    {
        SceneManager.LoadScene("Semaforo");
        //Mensaje de la Escena
        Debug.Log("Se ha cambiado de pepo escena");
    }


}
