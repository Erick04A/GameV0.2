using System.Collections;
using UnityEngine;

public class PortalInicio : MonoBehaviour
{
    private SpriteRenderer portalSpriteRenderer;
    private LineRenderer ring1;
    private LineRenderer ring2;
    private LineRenderer[] spirals = new LineRenderer[3];
    private float sparkTimer = 0f;

    void Start()
    {
        CargarPortalSprite();
        ConfigurarAnillo(out ring1, new Color(0f, 0.85f, 1f, 0.8f), new Color(0f, 0.85f, 1f, 0.1f), 0.08f);
        ConfigurarAnillo(out ring2, new Color(0.85f, 0.1f, 0.85f, 0.8f), new Color(0.85f, 0.1f, 0.85f, 0.1f), 0.06f);

        for (int i = 0; i < 3; i++)
        {
            spirals[i] = CreateLineRenderer(new Color(0.4f, 0.3f, 0.9f, 0.6f), new Color(0f, 0.85f, 1f, 0f), 0.04f);
        }

        StartCoroutine(SecuenciaExpulsion());
    }

    private void CargarPortalSprite()
    {
        string path = System.IO.Path.Combine(Application.dataPath, "portal_futurista.png");
        if (System.IO.File.Exists(path))
        {
            byte[] data = System.IO.File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(data))
            {
                Sprite portalSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                GameObject spriteGO = new GameObject("PortalSpriteVisual");
                spriteGO.transform.SetParent(transform, false);
                spriteGO.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                portalSpriteRenderer = spriteGO.AddComponent<SpriteRenderer>();
                portalSpriteRenderer.sprite = portalSprite;
                portalSpriteRenderer.sortingOrder = 2;
            }
        }
    }

    private LineRenderer CreateLineRenderer(Color sc, Color ec, float width)
    {
        GameObject go = new GameObject("PortalLine");
        go.transform.SetParent(transform, false);
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.startWidth = width;
        line.endWidth = 0.01f;
        line.positionCount = 0;
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            line.material = new Material(shaderDefault);
        }
        line.startColor = sc;
        line.endColor = ec;
        line.sortingOrder = 3;
        return line;
    }

    void ConfigurarAnillo(out LineRenderer line, Color sc, Color ec, float width)
    {
        line = CreateLineRenderer(sc, ec, width);
    }

    void Update()
    {
        DibujarCirculo(ring1, 1.3f, 32, Time.time * 45f);
        DibujarCirculo(ring2, 0.8f, 24, -Time.time * 60f);

        for (int i = 0; i < 3; i++)
        {
            DibujarEspiral(spirals[i], 1.3f, (i * Mathf.PI * 2f / 3f) - Time.time * 2.5f);
        }

        if (portalSpriteRenderer != null)
        {
            float pulse = 0.45f + Mathf.Sin(Time.time * 5f) * 0.02f;
            portalSpriteRenderer.transform.localScale = new Vector3(pulse, pulse, 1f);
            portalSpriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, Time.time * 15f);
        }

        sparkTimer -= Time.deltaTime;
        if (sparkTimer <= 0f)
        {
            sparkTimer = 0.05f;
            float ang = Random.Range(0f, Mathf.PI * 2f);
            Vector3 spawnPos = transform.position + new Vector3(Mathf.Cos(ang) * 1.3f, Mathf.Sin(ang) * 1.3f, 0f);
            Vector3 vel = (transform.position - spawnPos).normalized * Random.Range(2.2f, 3.8f);
            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                float size = Random.Range(8f, 22f);
                ui.CrearPolvo(spawnPos, new Vector3(size, size, 1f), new Color(0f, 0.85f, 1f, 0.85f), vel);
            }
        }
    }

    void DibujarCirculo(LineRenderer line, float radio, int resolucion, float rotacionZ)
    {
        line.positionCount = resolucion + 1;
        float rotRad = rotacionZ * Mathf.Deg2Rad;
        for (int i = 0; i <= resolucion; i++)
        {
            float angulo = ((float)i / resolucion * Mathf.PI * 2f) + rotRad;
            Vector3 pos = new Vector3(Mathf.Cos(angulo) * radio, Mathf.Sin(angulo) * radio, 0f);
            line.SetPosition(i, pos);
        }
    }

    void DibujarEspiral(LineRenderer line, float radioMax, float offsetAngulo)
    {
        int resolucion = 16;
        line.positionCount = resolucion;
        for (int i = 0; i < resolucion; i++)
        {
            float t = (float)i / (resolucion - 1);
            float angulo = (t * Mathf.PI * 1.5f) + offsetAngulo;
            float r = t * radioMax;
            Vector3 pos = new Vector3(Mathf.Cos(angulo) * r, Mathf.Sin(angulo) * r, 0f);
            line.SetPosition(i, pos);
        }
    }

    private IEnumerator SecuenciaExpulsion()
    {
        yield return new WaitForSeconds(0.1f);
        Player player = GameObject.FindAnyObjectByType<Player>();
        if (player != null)
        {
            player.enabled = false;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(new Vector2(8f, 5f), ForceMode2D.Impulse);
            }
            player.transform.position = transform.position;

            yield return new WaitForSeconds(0.8f);
            player.enabled = true;
        }

        float elapsed = 0f;
        float duration = 0.5f;
        Vector3 startScale = transform.localScale;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }
        Destroy(gameObject);
    }
}
