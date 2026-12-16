using UnityEngine;

public class ControladorMenu : MonoBehaviour
{
    // bloque de varibales
    public GameObject Panel;
    public GameObject BotonesManuales;
    public GameObject Auto;
    public bool estaEncendido;
    public bool ManualActivo;
    public bool AutomaticoActivo;
    public bool modoActivadoM;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Panel.SetActive(false);
        BotonesManuales.SetActive(false);
        Auto.SetActive(false);

    }

    // funcion de encender y apagado
    public void ControlPanel()
    {
        if (estaEncendido == false)
        {
            estaEncendido = true;

            Panel.SetActive(true);

            Debug.Log("he abierto el panel");
        }
        
        else
        {
            estaEncendido = false;

            Panel.SetActive(false);

            Debug.Log("he cerrado el panel");
        }
    }

    public void ControlManual()
    {
        if (modoActivadoM == false)
        {
            modoActivadoM = true;

            BotonesManuales.SetActive(true);

            Debug.Log("he activado el modo manual");
        }
        
        else
        {
            modoActivadoM = false;

            BotonesManuales.SetActive(false);

            Debug.Log("he desactivado el modo manual");
        }
    }
    
}
