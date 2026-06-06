using UnityEngine;

public class AlterBala : MonoBehaviour 
{
    public float velocidad = 8f;
    public float tiempoVida = 3f;

    private float tiempoInicio;
    private LineRenderer trail;
    private System.Collections.Generic.List<Vector3> points = new System.Collections.Generic.List<Vector3>();
    private Transform jugador;
    private JefeCangrejo boss;

    void Start()
    {
        tiempoInicio = Time.time;
        Destroy(gameObject, tiempoVida);

        Player p = GameObject.FindAnyObjectByType<Player>();
        if (p != null) jugador = p.transform;
        boss = GameObject.FindAnyObjectByType<JefeCangrejo>();

        trail = gameObject.AddComponent<LineRenderer>();
        trail.startWidth = 0.15f;
        trail.endWidth = 0f;
        trail.positionCount = 0;
        
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            trail.material = new Material(shaderDefault);
        }

        trail.startColor = new Color(1f, 0.25f, 0f, 0.7f);
        trail.endColor = new Color(1f, 0.25f, 0f, 0f);
        trail.sortingOrder = 4;
    }

    void Update()
    {
        if (jugador != null)
        {
            Vector2 centroJugador = (Vector2)jugador.position + new Vector2(0f, 0.5f);
            Vector2 targetDir = centroJugador - (Vector2)transform.position;
            float targetAngle = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg;
            float turnSpeed = 100f;
            if (boss != null && boss.enFaseFuria)
            {
                turnSpeed = 190f;
            }
            float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, turnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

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
                scriptJugador.RecibirDano(2);
            }
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.CrearChispas(transform.position, new Color(1f, 0.25f, 0f, 1f), 12);
            }
            Destroy(gameObject);
            return;
        }
        
        if (collision.CompareTag("Floor"))
        {
            if (Time.time - tiempoInicio > 0.05f)
            {
                var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
                if (ui != null)
                {
                    ui.CrearChispas(transform.position, new Color(1f, 0.25f, 0f, 1f), 8);
                }
                Destroy(gameObject);
            }
        }
    }
}