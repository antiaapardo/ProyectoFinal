using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaManager : MonoBehaviour
{
    public void ReiniciarNivel()
    {
        // Forzamos el tiempo a 1 para que el personaje se mueva al empezar
        Time.timeScale = 1f; 
        
        // Ponemos el nombre exacto de tu escena de juego entre comillas
        SceneManager.LoadScene("SampleScene"); 
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        // Cargamos la escena del Menú por su nombre
        SceneManager.LoadScene("Menu");
    }
}