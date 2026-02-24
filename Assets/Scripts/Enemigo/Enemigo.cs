using UnityEngine;

public class Enemigo : MonoBehaviour
{
    // Esta función la llamará el jugador al saltar encima
    public void Derrotar()
    {
        // Aquí puedes poner sonidos o partículas
        Destroy(gameObject); 
    }
} 