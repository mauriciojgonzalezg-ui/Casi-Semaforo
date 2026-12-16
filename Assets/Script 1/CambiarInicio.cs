using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscen : MonoBehaviour
{
    // Para comenzar a jugar
    public void Cambio()
    {
        SceneManager.LoadScene("Pantalla de inicio");
        //Mensaje de la Escena
        Debug.Log("Se ha cambiado de pepo escena");
    }


}
