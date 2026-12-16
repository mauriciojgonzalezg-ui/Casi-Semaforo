using UnityEngine;
using System.Collections;// tiene las corrutinas

public class Automatic : MonoBehaviour
{
    public GameObject[] bloques;
    public bool flag;
    //corrutina,normalmente privada
    private IEnumerator CorrutinaRotarAutomatico()
    {
       
        CambiarRojo();
        yield return new WaitForSeconds(1.8f);
        CambiarAmarillo();
        yield return new WaitForSeconds(1.8f);
        CambiarVerde();
        yield return new WaitForSeconds(1.8f);
        flag = false;
        RotarAutomatico();
    }
    //funcion que llame a la corrutina

    public void Detener()
    {
        StopAllCoroutines();
        flag = false;

    }


    public void RotarAutomatico()
    {
        if (flag == false)
        {
            flag = true;
            StartCoroutine(CorrutinaRotarAutomatico());

        }
            
        
     }

    public void CambiarRojo()
    {
        //Enciende el indice 0 del array de bloques, que es el rojo
        bloques[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y verde
        bloques[1].SetActive(false);
        bloques[2].SetActive(false);

    }
    public void CambiarAmarillo()
    {
        //Enciende el indice 0 del array de bloques, que es el rojo
        bloques[0].SetActive(false);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y verde
        bloques[1].SetActive(true);
        bloques[2].SetActive(false);

    }

    public void CambiarVerde()
    {
        //Enciende el indice 0 del array de bloques, que es el rojo
        bloques[0].SetActive(false);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y verde
        bloques[1].SetActive(false);
        bloques[2].SetActive(true);

    }


}
