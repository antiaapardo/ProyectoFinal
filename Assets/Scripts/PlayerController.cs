using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float velocidad = 7f;
    public float fuerzaSalto = 12f;
    public float reboteAlMatar = 10f;

    [Header("Detección de Suelo")]
    public LayerMask capaSuelo; 
    public float distanciaSensor = 0.2f; 

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private bool estaEnSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // 1. Movimiento Horizontal
        float mover = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(mover * velocidad, rb.linearVelocity.y);

        // 2. Sistema de detección de suelo
        estaEnSuelo = Physics2D.Raycast(boxCollider.bounds.center, Vector2.down, boxCollider.bounds.extents.y + distanciaSensor, capaSuelo);

        // Visualizar rayo en la escena (Verde = Suelo detectado / Rojo = Aire)
        Debug.DrawRay(boxCollider.bounds.center, Vector2.down * (boxCollider.bounds.extents.y + distanciaSensor), estaEnSuelo ? Color.green : Color.red);

        // 3. Salto
        if (Input.GetButtonDown("Jump") && estaEnSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }

        // 4. Caída al vacío
        if (transform.position.y < -15f)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    // FUSIÓN DE TRIGGERS (Meta y Cabeza Enemigo)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si toca la Meta
        if (other.CompareTag("Meta"))
        {
            SceneManager.LoadScene("Victoria");
        }

        if (other.CompareTag("Moneda"))
    {
        // Buscamos el GameManager en la escena y le sumamos 1 punto
        FindObjectOfType<GameManager>().SumarPuntos(1);
        
        // Destruimos la moneda para que no se pueda recoger dos veces
        Destroy(other.gameObject);
    }

        // Si salta sobre la cabeza del enemigo
        if (other.CompareTag("CabezaEnemigo"))
        {
            // Busca el script Enemigo en el objeto padre y ejecuta Derrotar
            Enemigo guionEnemigo = other.GetComponentInParent<Enemigo>();
            if (guionEnemigo != null)
            {
                guionEnemigo.Derrotar();

                FindObjectOfType<GameManager>().SumarPuntos(10);
                
                // Impulso de salto al matar
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, reboteAlMatar);
            }
        }

        // Añade esto dentro de OnTriggerEnter2D
            if (other.CompareTag("Muerte"))
            {
                SceneManager.LoadScene("GameOver");
            }
    }

    // Detecta colisión frontal con el cuerpo del enemigo
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            Debug.Log("¡Ay! El enemigo me ha tocado de frente.");
            SceneManager.LoadScene("GameOver");
        }
    }
}