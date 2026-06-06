using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class JefeLechuza : MonoBehaviour
{
    public Sprite spriteMercenario;
    public Sprite spriteBalaLechuza;
    public int vida = 50;
    public float rangoDeteccion = 10f;
    public float cadenciaDisparo = 1.8f;
    public float velocidadVuelo = 2.5f;
    public float amplitudVuelo = 1.5f;

    private Transform jugador;
    private Rigidbody2D rb2d;
    private Vector3 posicionInicial;
    private bool combateIniciado = false;
    private bool dialogoTerminado = false;
    private bool muriendo = false;
    private float cronometroDisparo = 0f;

    private GameObject dialogoPanel;
    private TextMeshProUGUI dialogoText;
    private bool escribiendoDialogo = false;

    private int oleadaActual = 0;
    private List<GameObject> enemigosVivos = new List<GameObject>();
    private bool esperandoOleada = false;

    private GameObject panelVictoriaRef;

    private Color colorBase = Color.white;

    private Vector3 baseScale;
    private bool estaVolando = true;
    private bool estaAterrizando = false;
    private float temporizadorPolvoCaminada = 0f;
    private bool rabiaMediaActivada = false;
    private bool rabiaMaximaActivada = false;
    private float cronometroPicotazo = 0f;
    private bool estaPicando = false;
    private float cronometroConfusion = 0f;
    private Sprite spritePluma;

    void Start()
    {
        vida = 50;
        posicionInicial = transform.position;
        baseScale = transform.localScale;
        rb2d = GetComponent<Rigidbody2D>();
        if (rb2d != null)
        {
            rb2d.bodyType = RigidbodyType2D.Kinematic;
        }
        gameObject.tag = "Enemigo";
        BoxCollider2D bc = GetComponent<BoxCollider2D>();
        if (bc == null)
        {
            bc = gameObject.AddComponent<BoxCollider2D>();
        }
        bc.size = new Vector2(16f, 12f);
        bc.offset = Vector2.zero;
        bc.isTrigger = true;

        Player p = GameObject.FindAnyObjectByType<Player>();
        if (p != null)
        {
            jugador = p.transform;
        }

        GameObject cvGO = GameObject.Find("CanvasVictoria");
        if (cvGO != null)
        {
            panelVictoriaRef = cvGO;
            panelVictoriaRef.SetActive(false);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = colorBase;
        }

        Texture2D plumaTex = new Texture2D(32, 16);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float relativeX = (float)x / 31f;
                float distToQuill = Mathf.Abs(y - 7.5f);
                float thickness = Mathf.Sin(relativeX * Mathf.PI) * 5f;
                if (distToQuill <= thickness)
                {
                    float alpha = 1f - (distToQuill / (thickness + 0.1f));
                    plumaTex.SetPixel(x, y, new Color(0.85f, 0.6f, 0.6f, alpha));
                }
                else
                {
                    plumaTex.SetPixel(x, y, Color.clear);
                }
            }
        }
        plumaTex.Apply();
        spritePluma = Sprite.Create(plumaTex, new Rect(0, 0, 32, 16), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        if (muriendo) return;

        if (jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (!combateIniciado && distancia <= rangoDeteccion)
        {
            IniciarSecuenciaCombate();
        }

        if (combateIniciado && !dialogoTerminado)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                if (escribiendoDialogo)
                {
                    escribiendoDialogo = false;
                }
                else
                {
                    TerminarDialogo();
                }
            }
            return;
        }

        if (combateIniciado && dialogoTerminado)
        {
            bool jugadorEnRango = (distancia <= 15f && jugador.position.x >= 23.5f);

            if (jugadorEnRango)
            {
                cronometroPicotazo -= Time.deltaTime;

                if (cronometroPicotazo <= 0f && !estaPicando && distancia <= 1.8f)
                {
                    StartCoroutine(EjecutarPicotazo());
                }

                if (!estaPicando)
                {
                    cronometroConfusion += Time.deltaTime;
                    if (cronometroConfusion >= 7f)
                    {
                        StartCoroutine(DispararRayoConfusion());
                        cronometroConfusion = 0f;
                    }
                }

                ManejarVuelo();
                ManejarOleadasYCombate();
            }
            else
            {
                cronometroDisparo = 0f;
                cronometroConfusion = 0f;

                transform.position = Vector3.MoveTowards(transform.position, posicionInicial, Time.deltaTime * 3f);
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * 5f);

                float flapOffset = Mathf.Sin(Time.time * 6.0f) * 0.08f;
                float scaleX = baseScale.x * (1f + flapOffset);
                float scaleY = baseScale.y * (1f - flapOffset);
                float lookSign = (jugador.position.x < transform.position.x) ? 1f : -1f;
                transform.localScale = new Vector3(lookSign * scaleX, scaleY, baseScale.z);
            }
        }
    }

    void IniciarSecuenciaCombate()
    {
        combateIniciado = true;
        Player playerScript = jugador.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.enabled = false;
            Rigidbody2D playerRb = jugador.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = Vector2.zero;
            }
        }

        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.6f, 0.15f);
        }

        CrearUIFormat();
    }

    void CrearUIFormat()
    {
        Canvas canvas = GameObject.FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        dialogoPanel = new GameObject("DialoguePanel");
        dialogoPanel.transform.SetParent(canvas.transform, false);

        RectTransform rect = dialogoPanel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.2f, 0.04f);
        rect.anchorMax = new Vector2(0.8f, 0.18f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = Vector2.zero;

        Image borderImg = dialogoPanel.AddComponent<Image>();
        borderImg.color = new Color(0.85f, 0.6f, 0.15f, 0.9f);

        GameObject bgGO = new GameObject("Bg");
        bgGO.transform.SetParent(dialogoPanel.transform, false);
        RectTransform bgRect = bgGO.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = new Vector2(-4f, -4f);

        Image bgImg = bgGO.AddComponent<Image>();
        bgImg.color = new Color(0.08f, 0.08f, 0.08f, 0.95f);

        GameObject textGO = new GameObject("DialogueText");
        textGO.transform.SetParent(bgGO.transform, false);

        RectTransform tRect = textGO.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.offsetMin = new Vector2(25f, 12f);
        tRect.offsetMax = new Vector2(-25f, -12f);

        dialogoText = textGO.AddComponent<TextMeshProUGUI>();
        dialogoText.color = Color.white;
        dialogoText.fontSize = 17f;
        dialogoText.alignment = TextAlignmentOptions.MidlineLeft;

        string fullText = "Lechuza: \u00a1Bienvenido a Timbukt\u00fa, Berie! Aqu\u00ed ser\u00e1 tu fin por haberte resistido a ser erradicado por el cangrejo.\n\n[Presiona ESPACIO para continuar]";
        StartCoroutine(EfectoEscribir(fullText));
    }

    IEnumerator EfectoEscribir(string fullText)
    {
        escribiendoDialogo = true;
        dialogoText.text = "";
        foreach (char c in fullText)
        {
            if (!escribiendoDialogo)
            {
                dialogoText.text = fullText;
                break;
            }
            dialogoText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
        escribiendoDialogo = false;
    }

    void TerminarDialogo()
    {
        if (dialogoPanel != null)
        {
            Destroy(dialogoPanel);
        }
        dialogoTerminado = true;

        Player playerScript = jugador.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.enabled = true;
        }

        IniciarSiguienteOleada();
    }

    void ManejarVuelo()
    {
        if (estaPicando) return;

        float targetX = transform.position.x;
        float targetY = transform.position.y;
        float floorY = -0.4f;

        if (vida > 25)
        {
            estaVolando = false;
            estaAterrizando = false;

            float dirX = Mathf.Sign(jugador.position.x - transform.position.x);
            targetX = transform.position.x + dirX * 2.0f * Time.deltaTime;
            targetX = Mathf.Clamp(targetX, 26f, 38f);
            transform.position = new Vector3(targetX, floorY, posicionInicial.z);

            temporizadorPolvoCaminada -= Time.deltaTime;
            if (temporizadorPolvoCaminada <= 0f)
            {
                var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
                if (ui != null)
                {
                    ui.CrearPolvo(transform.position + new Vector3(0, -0.6f, 0), new Vector3(8f, 8f, 1f), new Color(0.9f, 0.8f, 0.6f, 0.6f), new Vector3(-Mathf.Sign(transform.localScale.x) * 0.4f, Random.Range(0.1f, 0.4f), 0f));
                }
                temporizadorPolvoCaminada = 0.22f;
            }
        }
        else
        {
            estaVolando = true;
            targetX = posicionInicial.x + Mathf.Sin(Time.time * 2.0f) * 6f;
            targetY = posicionInicial.y + Mathf.Sin(Time.time * velocidadVuelo * 1.5f) * (amplitudVuelo * 1.2f);
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(targetX, targetY, posicionInicial.z), Time.deltaTime * 4f);
        }

        float lookDir = jugador.position.x - transform.position.x;
        float lookSign = (lookDir != 0f) ? -Mathf.Sign(lookDir) : 1f;

        if (estaVolando)
        {
            float flapOffset = Mathf.Sin(Time.time * 10.0f) * 0.10f;
            float scaleX = baseScale.x * (1f + flapOffset);
            float scaleY = baseScale.y * (1f - flapOffset);
            transform.localScale = new Vector3(lookSign * scaleX, scaleY, baseScale.z);

            float tiltDir = Mathf.Clamp(Mathf.Cos(Time.time * 2.0f), -1f, 1f);
            float targetAngle = -tiltDir * 12f;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, targetAngle), Time.deltaTime * 6f);
        }
        else
        {
            float waddleOffset = Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.12f;
            float scaleX = baseScale.x * (1f - waddleOffset);
            float scaleY = baseScale.y * (1f + waddleOffset);
            transform.localScale = new Vector3(lookSign * scaleX, scaleY, baseScale.z);

            float targetAngle = Mathf.Sin(Time.time * 12f) * 8f;
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }
    }

    void ManejarOleadasYCombate()
    {
        enemigosVivos.RemoveAll(item => item == null);

        if (enemigosVivos.Count == 0 && !esperandoOleada && oleadaActual < 3)
        {
            StartCoroutine(SecuenciaSiguienteOleada());
        }

        cronometroDisparo += Time.deltaTime;
        float fireCooldown = cadenciaDisparo;
        if (vida <= 15)
        {
            fireCooldown = cadenciaDisparo * 0.4f;
        }
        else if (vida <= 35)
        {
            fireCooldown = cadenciaDisparo * 0.7f;
        }
        else if (oleadaActual >= 3)
        {
            fireCooldown = cadenciaDisparo * 0.85f;
        }

        if (cronometroDisparo >= fireCooldown)
        {
            DispararProyectil();
            cronometroDisparo = 0f;
        }
    }

    IEnumerator SecuenciaSiguienteOleada()
    {
        esperandoOleada = true;
        yield return new WaitForSeconds(1.5f);
        IniciarSiguienteOleada();
        esperandoOleada = false;
    }

    void IniciarSiguienteOleada()
    {
        oleadaActual++;
        if (oleadaActual > 3) return;

        int cantidad = 0;
        if (oleadaActual == 1) cantidad = 3;
        else if (oleadaActual == 2) cantidad = 5;
        else if (oleadaActual == 3) cantidad = 7;

        var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
        if (ui != null)
        {
            ui.TriggerHitStop(0.1f);
        }

        for (int i = 0; i < cantidad; i++)
        {
            float side = (i % 2 == 0) ? -6f : 6f;
            Vector3 spawnPos = new Vector3(jugador.position.x + side + Random.Range(-1.5f, 1.5f), transform.position.y - 3f, 0f);
            
            GameObject merc = new GameObject($"Mercenario_Oleada_{oleadaActual}_{i}");
            merc.transform.position = spawnPos;
            
            SpriteRenderer sr = merc.AddComponent<SpriteRenderer>();
            sr.sprite = spriteMercenario;
            sr.sortingOrder = 3;

            Rigidbody2D rb = merc.AddComponent<Rigidbody2D>();
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D col = merc.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.5f, 0.4f);

            merc.AddComponent<Mercenario>();
            enemigosVivos.Add(merc);
        }
    }

    void DispararProyectil()
    {
        StartCoroutine(EjecutarDisparoFeathers());
    }

    IEnumerator EjecutarDisparoFeathers()
    {
        int numBalas = 1;
        float anguloDispersion = 12f;
        float multVelocidad = 1f;
        int danoProyectil = 2;

        if (vida <= 15)
        {
            numBalas = 3;
            anguloDispersion = 24f;
            multVelocidad = 1.5f;
            danoProyectil = 3;
        }
        else if (vida <= 35)
        {
            numBalas = 2;
            anguloDispersion = 12f;
            multVelocidad = 1.15f;
            danoProyectil = 2;
        }

        Vector2 direction = (jugador.position - transform.position).normalized;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        for (int shot = 0; shot < 3; shot++)
        {
            if (muriendo || jugador == null) yield break;

            direction = (jugador.position - transform.position).normalized;
            baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            for (int i = 0; i < numBalas; i++)
            {
                float offset = 0f;
                if (numBalas == 2)
                {
                    offset = (i == 0) ? -anguloDispersion : anguloDispersion;
                }
                else if (numBalas == 3)
                {
                    offset = (i == 0) ? -anguloDispersion : (i == 1) ? 0f : anguloDispersion;
                }

                float finalAngle = baseAngle + offset;

                GameObject bullet = new GameObject("PlumaLechuza");
                bullet.transform.position = transform.position;
                bullet.transform.rotation = Quaternion.Euler(0, 0, finalAngle);

                SpriteRenderer sr = bullet.AddComponent<SpriteRenderer>();
                sr.sprite = spritePluma;
                sr.color = Color.white;
                sr.sortingOrder = 4;
                bullet.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

                CircleCollider2D col = bullet.AddComponent<CircleCollider2D>();
                col.radius = 0.15f;
                col.isTrigger = true;

                BalaLechuza balaScript = bullet.AddComponent<BalaLechuza>();
                balaScript.velocidad = 7f * multVelocidad;
                balaScript.dano = danoProyectil;
            }

            yield return new WaitForSeconds(0.15f);
        }
    }

    IEnumerator EjecutarPicotazo()
    {
        estaPicando = true;
        cronometroPicotazo = 1.5f;

        Vector3 posPrevia = transform.position;
        Vector3 dirAjugador = (jugador.position - transform.position).normalized;

        float elapsed = 0f;
        float duracionLunge = 0.12f;
        while (elapsed < duracionLunge)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duracionLunge;
            transform.position = Vector3.Lerp(posPrevia, posPrevia + dirAjugador * 0.8f, t);
            transform.rotation = Quaternion.Euler(0, 0, -Mathf.Sign(transform.localScale.x) * Mathf.Lerp(0f, 35f, t));
            yield return null;
        }

        if (jugador != null && Vector2.Distance(transform.position, jugador.position) <= 2.2f)
        {
            Player p = jugador.GetComponent<Player>();
            if (p != null)
            {
                p.RecibirDano(4);
            }
        }

        elapsed = 0f;
        float duracionRetorno = 0.22f;
        Vector3 posActual = transform.position;
        Quaternion rotActual = transform.rotation;
        while (elapsed < duracionRetorno)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duracionRetorno;
            transform.position = Vector3.Lerp(posActual, posPrevia, t);
            transform.rotation = Quaternion.Lerp(rotActual, Quaternion.identity, t);
            yield return null;
        }

        transform.position = posPrevia;
        transform.rotation = Quaternion.identity;
        estaPicando = false;
    }

    IEnumerator DispararRayoConfusion()
    {
        Vector3 posicionOjo = transform.position + new Vector3(0f, 0.4f, 0f);
        Vector3 posicionFijada = jugador.position;

        GameObject warningGO = new GameObject("RayoWarningLine");
        LineRenderer warningLine = warningGO.AddComponent<LineRenderer>();
        warningLine.startWidth = 0.02f;
        warningLine.endWidth = 0.02f;
        warningLine.positionCount = 2;
        warningLine.useWorldSpace = true;

        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            warningLine.material = new Material(shaderDefault);
        }
        warningLine.startColor = new Color(1f, 0f, 0.2f, 0.4f);
        warningLine.endColor = new Color(1f, 0f, 0.2f, 0.1f);
        warningLine.sortingOrder = 5;

        float lockTimer = 0f;
        while (lockTimer < 0.8f)
        {
            lockTimer += Time.deltaTime;
            posicionOjo = transform.position + new Vector3(0f, 0.4f, 0f);
            posicionFijada = jugador.position;

            warningLine.SetPosition(0, posicionOjo);
            warningLine.SetPosition(1, posicionFijada);
            yield return null;
        }

        Destroy(warningGO);

        GameObject rayGO = new GameObject("RayoConfusion");
        LineRenderer rayLine = rayGO.AddComponent<LineRenderer>();
        rayLine.startWidth = 0.18f;
        rayLine.endWidth = 0.18f;
        rayLine.positionCount = 2;
        rayLine.useWorldSpace = true;

        if (shaderDefault != null)
        {
            rayLine.material = new Material(shaderDefault);
        }
        rayLine.startColor = new Color(0.8f, 0.1f, 0.9f, 0.95f);
        rayLine.endColor = new Color(0.8f, 0.1f, 0.9f, 0.6f);
        rayLine.sortingOrder = 5;

        Vector3 finalDir = (posicionFijada - posicionOjo).normalized;
        Vector3 finalEnd = posicionOjo + finalDir * 22f;

        rayLine.SetPosition(0, posicionOjo);
        rayLine.SetPosition(1, finalEnd);

        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.2f, 0.1f);
        }

        RaycastHit2D hit = Physics2D.Linecast(posicionOjo, finalEnd);
        if (hit.collider != null)
        {
            Player p = hit.collider.GetComponent<Player>();
            if (p != null)
            {
                p.AplicarConfusion(4.0f);
            }
        }

        float fadeElapsed = 0f;
        float fadeDuration = 0.25f;
        while (fadeElapsed < fadeDuration)
        {
            fadeElapsed += Time.deltaTime;
            float t = fadeElapsed / fadeDuration;
            rayLine.startColor = new Color(0.8f, 0.1f, 0.9f, Mathf.Lerp(0.95f, 0f, t));
            rayLine.endColor = new Color(0.8f, 0.1f, 0.9f, Mathf.Lerp(0.6f, 0f, t));
            yield return null;
        }

        Destroy(rayGO);
    }

    public void TomarDano(int cantidad = 1)
    {
        if (muriendo || vida <= 0) return;

        if (oleadaActual < 3 && enemigosVivos.Count > 0)
        {
            return;
        }

        vida -= cantidad;

        ControladorVidaUI ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();

        if (vida <= 15 && !rabiaMaximaActivada)
        {
            rabiaMaximaActivada = true;
            rabiaMediaActivada = true;
            if (ui != null)
            {
                ui.TriggerRageWarning();
            }
        }
        else if (vida <= 35 && !rabiaMediaActivada)
        {
            rabiaMediaActivada = true;
            if (ui != null)
            {
                ui.TriggerScreenFlash(new Color(1f, 0.5f, 0f, 0.55f), 0.25f);
                ui.TriggerHitStop(0.12f);
            }
        }

        if (vida <= 0)
        {
            DerrotaJefa();
            return;
        }

        if (ui != null)
        {
            ui.TriggerScreenFlash(new Color(1f, 1f, 1f, 0.4f), 0.1f);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
            Invoke("ResetColor", 0.1f);
        }
    }

    void ResetColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = colorBase;
        }
    }

    void DerrotaJefa()
    {
        muriendo = true;
        GuardarMonedasPartidaExitosa();
        StartCoroutine(SecuenciaMuerte());
    }

    void GuardarMonedasPartidaExitosa()
    {
        Player p = GameObject.FindAnyObjectByType<Player>();
        if (p != null)
        {
            int monedasDelNivel = p.coins;
            int monedasTotales = PlayerPrefs.GetInt("TotalMonedas", 0);
            int nuevoTotal = monedasTotales + monedasDelNivel;
            PlayerPrefs.SetInt("TotalMonedas", nuevoTotal);
            PlayerPrefs.Save();
        }
    }

    IEnumerator SecuenciaMuerte()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Time.timeScale = 0.15f;

        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(1.8f, 0.4f);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float elapsed = 0f;
        float duration = 1.5f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            if (sr != null)
            {
                int tick = Mathf.FloorToInt(elapsed * 25f) % 3;
                if (tick == 0) sr.color = Color.magenta;
                else if (tick == 1) sr.color = Color.white;
                else sr.color = new Color(1f, 1f, 1f, 0f);
            }
            yield return null;
        }

        Time.timeScale = 1f;

        GameObject portalGO = new GameObject("PortalFuturista");
        portalGO.transform.position = transform.position;
        PortalFuturista portal = portalGO.AddComponent<PortalFuturista>();
        portal.panelVictoria = panelVictoriaRef;

        if (sr != null)
        {
            sr.color = Color.white;
            sr.enabled = false;
        }

        this.enabled = false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (spriteMercenario == null)
        {
            spriteMercenario = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Berie's_Adventure_Seaside_Asset_Pack_Free/Berie's_Adventure_Seaside_Asset_Pack_Free/PNG/character_enemy_sandbug_walk_1.png");
        }
        if (spriteBalaLechuza == null)
        {
            spriteBalaLechuza = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Armamento/municion.png");
        }
    }
#endif
}
