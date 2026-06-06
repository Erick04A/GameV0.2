using UnityEngine;
using UnityEngine.SceneManagement;

public class JefeCangrejo : MonoBehaviour
{
    public Transform jugador;
    public GameObject balaEnemigaPrefab;
    public Transform puntoDisparo;
    public int vida = 30;

    public GameObject panelVictoria;
    
    public float cadenciaDisparo = 1.5f;
    private float cronometro;

    public float amplitud = 2f; 
    public float velocidadMov = 2f; 
    private Vector3 posicionInicial;

    public float rangoDeteccion = 10f;
    public bool invertirGiro = true;

    private Vector3 escalaOriginal;
    private LineRenderer laserApuntado;
    private float shakeTimer = 0f;
    private float shakeIntensity = 0.12f;
    private float anguloSwayAcumulado = 0f;
    private float dustTimer = 0f;

    private bool haEntradoEnCombate = false;
    public bool enFaseFuria = false;
    private bool muriendo = false;
    private LineRenderer reticulaApuntado;

    public AudioClip humClip;
    public AudioClip shootClip;
    public AudioClip alertBeepClip;
    private AudioSource audioSourceHum;
    private float beepTimer = 0f;

    void Start()
    {
        posicionInicial = transform.position;
        escalaOriginal = transform.localScale;

        if (jugador == null) {
            Player p = GameObject.FindAnyObjectByType<Player>();
            if(p != null) jugador = p.transform;
        }

        if (panelVictoria != null) panelVictoria.SetActive(false);

        ConfigurarLaser();

        audioSourceHum = gameObject.AddComponent<AudioSource>();
        audioSourceHum.clip = humClip;
        audioSourceHum.loop = true;
        audioSourceHum.volume = 0f;
        audioSourceHum.playOnAwake = false;
        audioSourceHum.spatialBlend = 1f;
        audioSourceHum.minDistance = 3f;
        audioSourceHum.maxDistance = 15f;
        audioSourceHum.Play();
    }

    void ConfigurarLaser()
    {
        laserApuntado = GetComponent<LineRenderer>();
        if (laserApuntado == null)
        {
            laserApuntado = gameObject.AddComponent<LineRenderer>();
        }

        laserApuntado.startWidth = 0.03f;
        laserApuntado.endWidth = 0.03f;
        laserApuntado.positionCount = 2;
        
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            laserApuntado.material = new Material(shaderDefault);
        }

        Color colorLaser = new Color(1f, 0f, 0f, 0.3f);
        laserApuntado.startColor = colorLaser;
        laserApuntado.endColor = colorLaser;
        laserApuntado.sortingOrder = 5;

        ConfigurarReticula();
    }

    void ConfigurarReticula()
    {
        GameObject reticulaGO = new GameObject("ReticulaApuntadoJefe");
        reticulaGO.transform.SetParent(transform);
        reticulaApuntado = reticulaGO.AddComponent<LineRenderer>();
        reticulaApuntado.positionCount = 33;
        reticulaApuntado.loop = true;
        reticulaApuntado.startWidth = 0.04f;
        reticulaApuntado.endWidth = 0.04f;
        reticulaApuntado.useWorldSpace = true;
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            reticulaApuntado.material = new Material(shaderDefault);
        }
        reticulaApuntado.startColor = new Color(1f, 0f, 0f, 0.4f);
        reticulaApuntado.endColor = new Color(1f, 0f, 0f, 0.4f);
        reticulaApuntado.sortingOrder = 6;
        reticulaApuntado.enabled = false;
    }

    void Update()
    {
        if (muriendo)
        {
            if (audioSourceHum != null)
            {
                audioSourceHum.volume = Mathf.MoveTowards(audioSourceHum.volume, 0f, Time.deltaTime * 2f);
            }
            return;
        }

        if (jugador == null)
        {
            if (laserApuntado != null) laserApuntado.enabled = false;
            if (reticulaApuntado != null) reticulaApuntado.enabled = false;
            if (audioSourceHum != null)
            {
                audioSourceHum.volume = Mathf.MoveTowards(audioSourceHum.volume, 0f, Time.deltaTime * 2f);
            }
            return;
        }

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);
        bool jugadorEnRango = distanciaAlJugador <= rangoDeteccion;

        if (audioSourceHum != null)
        {
            float targetVol = (jugadorEnRango && vida > 0) ? 0.65f : 0f;
            audioSourceHum.volume = Mathf.MoveTowards(audioSourceHum.volume, targetVol, Time.deltaTime * 1.5f);
        }

        if (jugadorEnRango && !haEntradoEnCombate)
        {
            haEntradoEnCombate = true;
            CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.ActivarSacudida(0.8f, 0.22f);
            }
        }

        if (vida <= 15 && !enFaseFuria)
        {
            enFaseFuria = true;
            velocidadMov *= 1.45f;
            cadenciaDisparo *= 0.60f;
            
            CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.ActivarSacudida(1.3f, 0.35f);
            }
            
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(1f, 0.45f, 0.45f, 1f);

            var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
            if (ui != null)
            {
                ui.TriggerRageWarning();
            }
        }

        float ratioCarga = cronometro / cadenciaDisparo;
        bool estaCargandoDisparo = jugadorEnRango && (ratioCarga > 0.7f);

        if (estaCargandoDisparo && vida > 0 && !muriendo)
        {
            beepTimer -= Time.deltaTime;
            if (beepTimer <= 0f)
            {
                AudioSource audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                }
                if (audioSource != null && alertBeepClip != null)
                {
                    audioSource.PlayOneShot(alertBeepClip, 0.4f);
                }
                float interval = Mathf.Lerp(0.35f, 0.08f, Mathf.Clamp01((ratioCarga - 0.7f) / 0.3f));
                beepTimer = interval;
            }
        }
        else
        {
            beepTimer = 0f;
        }

        float nuevoX = transform.position.x;
        if (!estaCargandoDisparo)
        {
            nuevoX = posicionInicial.x + Mathf.Sin(Time.time * velocidadMov) * amplitud;
        }

        Vector3 offsetDisparo = Vector3.zero;
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            offsetDisparo = Random.insideUnitCircle * shakeIntensity;
        }

        transform.position = new Vector3(nuevoX, posicionInicial.y, posicionInicial.z) + offsetDisparo;

        float direccionX = jugador.position.x - transform.position.x;
        if (direccionX != 0)
        {
            float signo = Mathf.Sign(direccionX);
            if (invertirGiro) signo = -signo;
            
            float freqRespiracion = enFaseFuria ? 8f : 5f;
            float ampRespiracion = enFaseFuria ? 0.06f : 0.04f;
            float pulsoRespiracionY = Mathf.Sin(Time.time * freqRespiracion) * ampRespiracion;
            float pulsoRespiracionX = -pulsoRespiracionY * 0.5f;

            transform.localScale = new Vector3(
                signo * (Mathf.Abs(escalaOriginal.x) + pulsoRespiracionX), 
                escalaOriginal.y + pulsoRespiracionY, 
                escalaOriginal.z
            );
        }

        if (!estaCargandoDisparo)
        {
            float freqSway = enFaseFuria ? 3.5f : 2.5f;
            float ampSway = enFaseFuria ? 9f : 6f;
            anguloSwayAcumulado = Mathf.Sin(Time.time * velocidadMov * freqSway) * ampSway;
            transform.rotation = Quaternion.Euler(0, 0, anguloSwayAcumulado);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }

        if (jugadorEnRango)
        {
            ActualizarLaser();

            cronometro += Time.deltaTime;
            if (cronometro >= cadenciaDisparo)
            {
                DispararAlJugador();
                cronometro = 0;
            }
        }
        else
        {
            if (laserApuntado != null) laserApuntado.enabled = false;
            if (reticulaApuntado != null) reticulaApuntado.enabled = false;
            cronometro = Mathf.Max(0f, cronometro - Time.deltaTime);
        }

        if (!estaCargandoDisparo && jugadorEnRango)
        {
            dustTimer -= Time.deltaTime;
            if (dustTimer <= 0f)
            {
                float interval = enFaseFuria ? 0.06f : 0.14f;
                float scale = enFaseFuria ? 0.65f : 0.38f;
                SpawnDust(scale);
                dustTimer = interval;
            }
        }
    }

    private void SpawnDust(float scaleVal)
    {
        var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
        if (ui != null)
        {
            float randX = Random.Range(-0.9f, 0.9f);
            Vector3 pos = transform.position + new Vector3(randX, -0.9f, 0);
            Vector3 vel = new Vector3(Mathf.Sign(randX) * Random.Range(1.2f, 3.2f) * (enFaseFuria ? 1.9f : 1f), Random.Range(0.5f, 1.5f) * (enFaseFuria ? 1.6f : 1f), 0);
            ui.CrearPolvo(pos, new Vector3(scaleVal, scaleVal, 1f), new Color(0.9f, 0.8f, 0.6f, 0.82f), vel);
        }
    }

    void ActualizarLaser()
    {
        if (laserApuntado == null || puntoDisparo == null) return;

        Vector2 origen = puntoDisparo.position;
        Vector2 destino = ObtenerCentroJugador();

        laserApuntado.enabled = true;
        laserApuntado.SetPosition(0, origen);
        laserApuntado.SetPosition(1, destino);

        if (enFaseFuria)
        {
            bool parpadeoFuria = (Mathf.FloorToInt(Time.time * 50f) % 2) == 0;
            laserApuntado.startColor = parpadeoFuria ? new Color(1f, 0.4f, 0f, 0.95f) : new Color(1f, 0.15f, 0f, 0.15f);
            laserApuntado.endColor = laserApuntado.startColor;
            
            laserApuntado.startWidth = 0.05f;
            laserApuntado.endWidth = 0.05f;
        }
        else
        {
            float ratioCarga = cronometro / cadenciaDisparo;
            if (ratioCarga > 0.7f)
            {
                bool parpadeo = (Mathf.FloorToInt(Time.time * 40f) % 2) == 0;
                laserApuntado.startColor = parpadeo ? new Color(1f, 0f, 0f, 0.95f) : new Color(1f, 0f, 0f, 0.05f);
                laserApuntado.endColor = laserApuntado.startColor;
                
                laserApuntado.startWidth = 0.07f;
                laserApuntado.endWidth = 0.07f;
            }
            else
            {
                laserApuntado.startColor = new Color(1f, 0f, 0f, 0.2f);
                laserApuntado.endColor = laserApuntado.startColor;
                
                laserApuntado.startWidth = 0.015f;
                laserApuntado.endWidth = 0.015f;
            }
        }

        if (reticulaApuntado != null)
        {
            reticulaApuntado.enabled = true;
            float ratioCarga = cronometro / cadenciaDisparo;
            float maxRadio = 1.3f;
            float minRadio = 0.28f;
            float radioActual = Mathf.Lerp(maxRadio, minRadio, Mathf.Clamp01(ratioCarga));
            Vector2 centro = ObtenerCentroJugador();
            int segmentos = reticulaApuntado.positionCount - 1;
            for (int i = 0; i <= segmentos; i++)
            {
                float angulo = i * 2f * Mathf.PI / segmentos;
                float x = centro.x + Mathf.Cos(angulo) * radioActual;
                float y = centro.y + Mathf.Sin(angulo) * radioActual;
                reticulaApuntado.SetPosition(i, new Vector3(x, y, 0f));
            }
            if (enFaseFuria)
            {
                bool parpadeo = (Mathf.FloorToInt(Time.time * 50f) % 2) == 0;
                Color col = parpadeo ? new Color(1f, 0.4f, 0f, 0.95f) : new Color(1f, 0.15f, 0f, 0.15f);
                reticulaApuntado.startColor = col;
                reticulaApuntado.endColor = col;
                reticulaApuntado.startWidth = 0.06f;
                reticulaApuntado.endWidth = 0.06f;
            }
            else
            {
                if (ratioCarga > 0.7f)
                {
                    bool parpadeo = (Mathf.FloorToInt(Time.time * 40f) % 2) == 0;
                    Color col = parpadeo ? new Color(1f, 0f, 0f, 0.95f) : new Color(1f, 0f, 0f, 0.05f);
                    reticulaApuntado.startColor = col;
                    reticulaApuntado.endColor = col;
                    reticulaApuntado.startWidth = 0.08f;
                    reticulaApuntado.endWidth = 0.08f;
                }
                else
                {
                    Color col = new Color(1f, 0f, 0f, 0.25f);
                    reticulaApuntado.startColor = col;
                    reticulaApuntado.endColor = col;
                    reticulaApuntado.startWidth = 0.03f;
                    reticulaApuntado.endWidth = 0.03f;
                }
            }
        }
    }

    Vector2 ObtenerCentroJugador()
    {
        Collider2D col = jugador.GetComponent<Collider2D>();
        if (col != null)
        {
            return col.bounds.center;
        }
        return (Vector2)jugador.position + new Vector2(0f, 0.5f);
    }

    void DispararAlJugador()
    {
        if (puntoDisparo == null || balaEnemigaPrefab == null) return;

        Vector2 origen = puntoDisparo.position;
        Vector2 destino = ObtenerCentroJugador();
        
        Vector2 direccion = (destino - origen).normalized;
        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

        GameObject bala = Instantiate(balaEnemigaPrefab, origen, Quaternion.Euler(0, 0, angulo));
        bala.transform.localScale = bala.transform.localScale * 0.85f;
        shakeTimer = 0.15f;

        Collider2D miCollider = GetComponent<Collider2D>();
        Collider2D balaCollider = bala.GetComponent<Collider2D>();
        if (miCollider != null && balaCollider != null)
        {
            Physics2D.IgnoreCollision(miCollider, balaCollider);
        }

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        if (audioSource != null && shootClip != null)
        {
            audioSource.PlayOneShot(shootClip);
        }
    }

    public void TomarDano(int cantidad = 1)
    {
        if (muriendo || vida <= 0) return;

        vida -= cantidad;
        
        if (vida <= 0)
        {
            DerrotaJefe();
            return;
        }

        var ui = GameObject.FindAnyObjectByType<ControladorVidaUI>();
        if (ui != null)
        {
            ui.TriggerScreenFlash(new Color(1f, 1f, 1f, 0.45f), 0.12f);
            ui.TriggerHitStop(0.05f);
        }

        var cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.12f, 0.15f);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if(sr != null) {
            sr.color = Color.red;
            Invoke("ResetColor", 0.1f);
        }
    }

    void ResetColor() { 
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if(sr != null) 
        {
            sr.color = enFaseFuria ? new Color(1f, 0.45f, 0.45f, 1f) : Color.white; 
        }
    }

    void DerrotaJefe()
    {
        muriendo = true;
        PlayerPrefs.SetInt("TieneTenaza", 1);
        PlayerPrefs.Save();
        GuardarMonedasPartidaExitosa();
        StartCoroutine(SecuenciaMuerteCinematica());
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

    System.Collections.IEnumerator SecuenciaMuerteCinematica()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (laserApuntado != null) laserApuntado.enabled = false;
        if (reticulaApuntado != null) reticulaApuntado.enabled = false;

        Time.timeScale = 0.15f;

        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(1.8f, 0.45f);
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
                if (tick == 0) sr.color = Color.red;
                else if (tick == 1) sr.color = Color.white;
                else sr.color = new Color(1f, 1f, 1f, 0f);
            }
            yield return null;
        }

        Time.timeScale = 1f;

        GameObject portalGO = new GameObject("PortalFuturista");
        portalGO.transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
        PortalFuturista portal = portalGO.AddComponent<PortalFuturista>();
        portal.panelVictoria = panelVictoria;

        if (sr != null)
        {
            sr.color = Color.white;
            sr.enabled = false;
        }

        this.enabled = false;
    }

    public void BotonReiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BotonMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal"); 
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (humClip == null)
        {
            humClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/boss_hum.ogg");
        }
        if (shootClip == null || shootClip.name == "boss_shoot")
        {
            shootClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/intimidating_laser.ogg");
        }
        if (alertBeepClip == null)
        {
            alertBeepClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/toggle_001.ogg");
        }
    }
#endif
}