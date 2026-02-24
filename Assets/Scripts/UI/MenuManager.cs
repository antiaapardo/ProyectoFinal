using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Función para el botón JUGAR
    public void EmpezarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene"); 
    }

    // Función para el botón SALIR
    public void SalirDelaApp()
    {
        Application.Quit();
        Debug.Log("Has salido del juego");
    }
}