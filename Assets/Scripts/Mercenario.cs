using UnityEngine;

public class Mercenario : MonoBehaviour
{
    public float velocidad = 3.5f;
    public int vida = 2;
    private Rigidbody2D rb;
    private Transform jugador;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.freezeRotation = true;
        }
        Player p = GameObject.FindAnyObjectByType<Player>();
        if (p != null)
        {
            jugador = p.transform;
        }
        gameObject.tag = "Enemigo";
    }

    void Update()
    {
        if (jugador != null)
        {
            float direction = jugador.position.x - transform.position.x;
            float dir = Mathf.Sign(direction);
            if (Mathf.Abs(direction) > 0.1f)
            {
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(dir * velocidad, rb.linearVelocity.y);
                }
                transform.localScale = new Vector3(-dir, 1, 1);
            }
            else
            {
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                }
            }
        }
    }

    public void TomarDano(int cantidad = 1)
    {
        vida -= cantidad;
        if (vida <= 0)
        {
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, Color.red, 15);
            }
            Destroy(gameObject);
        }
        else
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.red;
                Invoke("ResetColor", 0.1f);
            }
        }
    }

    private void ResetColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white;
        }
    }
}
