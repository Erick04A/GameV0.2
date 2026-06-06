using UnityEngine;

public class BalaLechuza : MonoBehaviour
{
    public float velocidad = 7f;
    public float tiempoVida = 4f;
    public int dano = 2;

    private LineRenderer trail;
    private System.Collections.Generic.List<Vector3> points = new System.Collections.Generic.List<Vector3>();

    void Start()
    {
        Destroy(gameObject, tiempoVida);

        trail = gameObject.AddComponent<LineRenderer>();
        trail.startWidth = 0.14f;
        trail.endWidth = 0f;
        trail.positionCount = 0;
        
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            trail.material = new Material(shaderDefault);
        }

        trail.startColor = new Color(0.85f, 0.1f, 0.85f, 0.7f);
        trail.endColor = new Color(0.85f, 0.1f, 0.85f, 0f);
        trail.sortingOrder = 4;
    }

    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        points.Insert(0, transform.position);
        if (points.Count > 8)
        {
            points.RemoveAt(points.Count - 1);
        }

        trail.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
        {
            trail.SetPosition(i, points[i]);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player scriptJugador = collision.GetComponent<Player>();
        
        if (collision.CompareTag("Player") || scriptJugador != null)
        {
            if (scriptJugador != null)
            {
                scriptJugador.RecibirDano(dano);
            }
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, new Color(0.85f, 0.1f, 0.85f, 1f), 12);
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Floor"))
        {
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, new Color(0.85f, 0.1f, 0.85f, 1f), 8);
            }
            Destroy(gameObject);
        }
    }
}
