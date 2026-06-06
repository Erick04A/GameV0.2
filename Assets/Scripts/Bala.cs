using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 12f;
    public float tiempoVida = 2f;
    public int dano = 1;

    private LineRenderer trail;
    private System.Collections.Generic.List<Vector3> points = new System.Collections.Generic.List<Vector3>();

    void Start()
    {
        Destroy(gameObject, tiempoVida);

        trail = gameObject.AddComponent<LineRenderer>();
        trail.startWidth = 0.12f;
        trail.endWidth = 0f;
        trail.positionCount = 0;
        
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            trail.material = new Material(shaderDefault);
        }

        trail.startColor = new Color(0f, 0.85f, 1f, 0.65f);
        trail.endColor = new Color(0f, 0.85f, 1f, 0f);
        trail.sortingOrder = 4;
    }

    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        points.Insert(0, transform.position);
        if (points.Count > 6)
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
        JefeLechuza lechuza = collision.GetComponent<JefeLechuza>();
        JefeCangrejo jefe = collision.GetComponent<JefeCangrejo>();
        Mercenario merc = collision.GetComponent<Mercenario>();

        if (lechuza != null || jefe != null || merc != null || collision.CompareTag("Enemigo"))
        {
            if (lechuza != null)
            {
                lechuza.TomarDano(dano);
            }
            else if (jefe != null)
            {
                jefe.TomarDano(dano);
            }
            else if (merc != null)
            {
                merc.TomarDano(dano);
            }
            
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, new Color(0f, 0.85f, 1f, 1f), 10);
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Floor"))
        {
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, new Color(0f, 0.85f, 1f, 1f), 6);
            }
            Destroy(gameObject);
        }
    }
}
