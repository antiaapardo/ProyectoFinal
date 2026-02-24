using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Necesario para cargar escenas

public class GameManager : MonoBehaviour
{
    // Carga la escena principal de juego
    public void EmpezarJuego()
    {
        Time.timeScale = 1f; // Asegura que el tiempo corra
        SceneManager.LoadScene("SampleScene"); 
        textoPuntos.text = "Puntuacion: 0"; // Reinicia el texto de puntos al empezar
        ActualizarTexto(); // Actualiza el texto para mostrar la puntuación inicial
    }

    // Carga la escena de Game Over
    public void MostrarGameOver()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("GameOver");
    }

    // Carga la escena de Victoria
    public void MostrarVictoria()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Victoria");
    }

    // Reinicia la partida (se usa en el botón Restart)
    public void ReiniciarJuego()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("SampleScene");
        textoPuntos.text = "Puntuacion: 0"; // Reinicia el texto de puntos al reiniciar
    }

    // Vuelve al menú de inicio
    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
        textoPuntos.text = "Puntuacion: 0"; // Reinicia el texto de puntos al volver al menú
    }

    public int puntosTotales = 0;
    public TextMeshProUGUI textoPuntos; // Aquí arrastraremos el texto de la UI

    public void SumarPuntos(int puntosASumar)
    {
        puntosTotales += puntosASumar;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        //BORRAR TEXTOS ANTERIORES Y ACTUALIZAR CON NUEVOS PUNTOS
        
        textoPuntos.text = "Puntuacion: " + puntosTotales;
    }
}