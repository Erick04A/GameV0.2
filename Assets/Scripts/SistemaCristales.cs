using UnityEngine;

public class SistemaCristales : MonoBehaviour
{
    public GameObject prefabAzul;
    public GameObject prefabMorado;

    public int azulesRestantes = 2;
    public int moradosRestantes = 1;

    public GameObject objetoPistolaVisual; 
    public GameObject prefabBala;
    public Transform puntoDisparo;

    public float escalaBalaJugador = 1.4f;
    public Vector3 offsetGripArma = Vector3.zero;

    public int indiceSeleccionado = 0; 
    private GameObject cristalActualEnEscena;
    private int usosDelCristalActual = 0;
    private Vector3 posicionInicialNivel;

    private Vector3 posicionOriginalArma;
    private Quaternion rotacionOriginalArma;
    private float recoilTimer = 0f;

    public AudioClip shootClip;
    public AudioClip plantBlueClip;
    public AudioClip plantPurpleClip;
    private AudioSource audioSource;

    public int balasTenaza = 0;
    public float cronometroEnfriamientoTenaza = 0f;
    private GameObject objetoTenazaVisual;
    public Sprite spriteTenaza;
    private Sprite spriteMisil;
    private LineRenderer laserAimLine;

    void Start()
    {
        posicionInicialNivel = transform.position;
        audioSource = GetComponent<AudioSource>();
        
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Nivel2")
        {
            balasTenaza = 10;
            PlayerPrefs.SetInt("TieneTenaza", 1);
            PlayerPrefs.Save();
        }

        spriteTenaza = GenerarSpriteTenaza();
        CargarSpriteMisil();

        if (objetoPistolaVisual != null)
        {
            objetoPistolaVisual.SetActive(false);
            posicionOriginalArma = objetoPistolaVisual.transform.localPosition;
            rotacionOriginalArma = objetoPistolaVisual.transform.localRotation;

            objetoTenazaVisual = new GameObject("ClawCannonVisual");
            objetoTenazaVisual.transform.SetParent(objetoPistolaVisual.transform.parent, false);
            objetoTenazaVisual.transform.localPosition = objetoPistolaVisual.transform.localPosition;
            objetoTenazaVisual.transform.localRotation = objetoPistolaVisual.transform.localRotation;
            objetoTenazaVisual.transform.localScale = objetoPistolaVisual.transform.localScale * 1.25f;

            SpriteRenderer sr = objetoTenazaVisual.AddComponent<SpriteRenderer>();
            sr.sprite = spriteTenaza;
            
            SpriteRenderer pistolSr = objetoPistolaVisual.GetComponentInChildren<SpriteRenderer>();
            if (pistolSr != null)
            {
                sr.sortingOrder = pistolSr.sortingOrder;
            }

            objetoTenazaVisual.SetActive(false);
        }

        GameObject laserGO = new GameObject("LaserAimLine");
        laserGO.transform.SetParent(transform, false);
        laserAimLine = laserGO.AddComponent<LineRenderer>();
        laserAimLine.startWidth = 0.04f;
        laserAimLine.endWidth = 0.04f;
        laserAimLine.positionCount = 2;
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            laserAimLine.material = new Material(shaderDefault);
        }
        laserAimLine.sortingOrder = 5;
        laserAimLine.enabled = false;
    }

    private Sprite GenerarSpriteTenaza()
    {
        Texture2D tex = new Texture2D(32, 32);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float nx = (x - 16f) / 16f;
                float ny = (y - 16f) / 16f;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float angle = Mathf.Atan2(ny, nx) * Mathf.Rad2Deg;
                bool inClaw = false;
                if (d >= 0.4f && d <= 0.85f)
                {
                    if (angle < -40f || angle > 40f)
                    {
                        inClaw = true;
                    }
                }
                if (d < 0.4f && nx < 0 && ny > -0.25f && ny < 0.25f)
                {
                    inClaw = true;
                }
                if (inClaw)
                {
                    tex.SetPixel(x, y, new Color(0.9f, 0.25f, 0.25f, 1f));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }

    private void CargarSpriteMisil()
    {
        string path = System.IO.Path.Combine(Application.dataPath, "Sprites/bala_enemigo.png");
        if (System.IO.File.Exists(path))
        {
            byte[] data = System.IO.File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(data))
            {
                spriteMisil = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 32f);
            }
        }
    }

    void Update()
    {
        if (cronometroEnfriamientoTenaza > 0f)
        {
            cronometroEnfriamientoTenaza -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            int intentos = 0;
            do
            {
                indiceSeleccionado++;
                if (indiceSeleccionado > 3) indiceSeleccionado = 0;
                intentos++;
            }
            while (EstaVacio(indiceSeleccionado) && intentos < 4);

            ActualizarObjetosVisuales();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (indiceSeleccionado == 2)
            {
                Disparar(false);
            }
            else if (indiceSeleccionado == 3)
            {
                DispararTenaza(false);
            }
            else
            {
                IntentarPlantar();
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (indiceSeleccionado == 2)
            {
                Disparar(true);
            }
            else if (indiceSeleccionado == 3)
            {
                DispararTenaza(true);
            }
        }

        float localAngle = 0f;
        bool aiming = (indiceSeleccionado == 2 || (indiceSeleccionado == 3 && balasTenaza > 0 && PlayerPrefs.GetInt("TieneTenaza", 0) == 1));

        if (aiming)
        {
            GameObject activeVisual = (indiceSeleccionado == 2) ? objetoPistolaVisual : objetoTenazaVisual;
            if (activeVisual != null)
            {
                Camera cam = Camera.main;
                if (cam != null)
                {
                    Vector3 mPos = Input.mousePosition;
                    mPos.z = Mathf.Abs(cam.transform.position.z);
                    Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mPos);
                    mouseWorldPos.z = 0f;
                    Vector3 weaponPos = activeVisual.transform.position;
                    Vector3 dir = (mouseWorldPos - weaponPos).normalized;

                    Vector3 localDir = activeVisual.transform.parent.InverseTransformDirection(dir);
                    localAngle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg;
                    localAngle = Mathf.Clamp(localAngle, -80f, 80f);
                }
            }
        }

        if (objetoPistolaVisual != null && objetoPistolaVisual.activeSelf)
        {
            Vector3 posMeta = posicionOriginalArma + offsetGripArma;
            Quaternion targetRot = aiming ? Quaternion.Euler(0, 0, localAngle) : rotacionOriginalArma;

            if (recoilTimer > 0)
            {
                recoilTimer -= Time.deltaTime;
                float t = recoilTimer / 0.15f; 
                
                float kickback = t * 0.15f; 
                float rotKick = t * 15f;    
                
                objetoPistolaVisual.transform.localPosition = posMeta - new Vector3(kickback, -kickback * 0.25f, 0);
                objetoPistolaVisual.transform.localRotation = targetRot * Quaternion.Euler(0, 0, rotKick);
            }
            else
            {
                objetoPistolaVisual.transform.localPosition = Vector3.Lerp(objetoPistolaVisual.transform.localPosition, posMeta, Time.deltaTime * 10f);
                objetoPistolaVisual.transform.localRotation = Quaternion.Lerp(objetoPistolaVisual.transform.localRotation, targetRot, Time.deltaTime * 10f);
            }
        }
        else if (objetoTenazaVisual != null && objetoTenazaVisual.activeSelf)
        {
            Vector3 posMeta = posicionOriginalArma + offsetGripArma;
            Quaternion targetRot = aiming ? Quaternion.Euler(0, 0, localAngle) : rotacionOriginalArma;

            if (recoilTimer > 0)
            {
                recoilTimer -= Time.deltaTime;
                float t = recoilTimer / 0.15f; 
                
                float kickback = t * 0.22f; 
                float rotKick = t * -25f;    
                
                objetoTenazaVisual.transform.localPosition = posMeta - new Vector3(kickback, -kickback * 0.25f, 0);
                objetoTenazaVisual.transform.localRotation = targetRot * Quaternion.Euler(0, 0, rotKick);
            }
            else
            {
                objetoTenazaVisual.transform.localPosition = Vector3.Lerp(objetoTenazaVisual.transform.localPosition, posMeta, Time.deltaTime * 10f);
                objetoTenazaVisual.transform.localRotation = Quaternion.Lerp(objetoTenazaVisual.transform.localRotation, targetRot, Time.deltaTime * 10f);
            }
        }

        if (aiming && laserAimLine != null && puntoDisparo != null)
        {
            laserAimLine.enabled = true;
            if (indiceSeleccionado == 2)
            {
                laserAimLine.startColor = new Color(1f, 0f, 0f, 0.45f);
                laserAimLine.endColor = new Color(1f, 0f, 0f, 0.05f);
            }
            else
            {
                laserAimLine.startColor = new Color(1f, 0.35f, 0f, 0.55f);
                laserAimLine.endColor = new Color(1f, 0.35f, 0f, 0.05f);
            }

            Vector3 origen = puntoDisparo.position;
            Vector3 destino = origen + transform.right * 25f;
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 mPos = Input.mousePosition;
                mPos.z = Mathf.Abs(cam.transform.position.z);
                destino = cam.ScreenToWorldPoint(mPos);
                destino.z = 0f;
            }
            Vector3 dir = (destino - origen).normalized;

            RaycastHit2D[] hits = Physics2D.RaycastAll(origen, dir, 25f);
            Vector3 endPoint = origen + dir * 25f;
            foreach (var h in hits)
            {
                if (h.collider != null && !h.collider.CompareTag("Player") && h.collider.GetComponent<Bala>() == null && !h.collider.isTrigger)
                {
                    endPoint = h.point;
                    break;
                }
            }

            laserAimLine.SetPosition(0, origen);
            laserAimLine.SetPosition(1, endPoint);
        }
        else if (laserAimLine != null)
        {
            laserAimLine.enabled = false;
        }
    }

    public bool EstaVacio(int indice)
    {
        if (indice == 0 && azulesRestantes <= 0) return true;
        if (indice == 1 && moradosRestantes <= 0) return true;
        if (indice == 3 && (balasTenaza <= 0 || PlayerPrefs.GetInt("TieneTenaza", 0) == 0)) return true;
        return false; 
    }

    void ActualizarObjetosVisuales()
    {
        if (objetoPistolaVisual != null)
        {
            objetoPistolaVisual.SetActive(indiceSeleccionado == 2);
        }
        if (objetoTenazaVisual != null)
        {
            objetoTenazaVisual.SetActive(indiceSeleccionado == 3);
        }
    }

    void AutoCambiarItem()
    {
        int intentos = 0;
        do
        {
            indiceSeleccionado++;
            if (indiceSeleccionado > 3) indiceSeleccionado = 0;
            intentos++;
        }
        while (EstaVacio(indiceSeleccionado) && intentos < 4);

        ActualizarObjetosVisuales();
    }

    void IntentarPlantar()
    {
        if (cristalActualEnEscena != null) {
            Destroy(cristalActualEnEscena);
        }

        if (indiceSeleccionado == 0 && azulesRestantes > 0)
        {
            cristalActualEnEscena = Instantiate(prefabAzul, transform.position, Quaternion.identity);
            usosDelCristalActual = 2;
            azulesRestantes--;

            if (audioSource != null && plantBlueClip != null)
            {
                audioSource.PlayOneShot(plantBlueClip);
            }

            if (azulesRestantes <= 0)
            {
                AutoCambiarItem();
            }
        }
        else if (indiceSeleccionado == 1 && moradosRestantes > 0)
        {
            cristalActualEnEscena = Instantiate(prefabMorado, transform.position, Quaternion.identity);
            usosDelCristalActual = 999;
            moradosRestantes--;

            if (audioSource != null && plantPurpleClip != null)
            {
                audioSource.PlayOneShot(plantPurpleClip);
            }

            if (moradosRestantes <= 0)
            {
                AutoCambiarItem();
            }
        }
    }

    void Disparar(bool guiado)
    {
        if (prefabBala != null && puntoDisparo != null)
        {
            GameObject nuevaBala = Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
            nuevaBala.transform.localScale = nuevaBala.transform.localScale * escalaBalaJugador;
            
            if (guiado)
            {
                Vector3 mouseWorldPos = puntoDisparo.position + transform.right;
                Camera cam = Camera.main;
                if (cam != null)
                {
                    Vector3 mPos = Input.mousePosition;
                    mPos.z = Mathf.Abs(cam.transform.position.z);
                    mouseWorldPos = cam.ScreenToWorldPoint(mPos);
                    mouseWorldPos.z = 0f;
                }
                Vector3 shootDir = (mouseWorldPos - puntoDisparo.position).normalized;
                nuevaBala.transform.right = shootDir;
            }
            else
            {
                if (transform.localScale.x < 0)
                {
                    nuevaBala.transform.right = -transform.right;
                }
            }

            if (objetoPistolaVisual != null)
            {
                recoilTimer = 0.15f;
            }

            if (audioSource != null && shootClip != null)
            {
                audioSource.PlayOneShot(shootClip);
            }
        }
    }

    void DispararTenaza(bool guiado)
    {
        if (balasTenaza <= 0) return;
        if (cronometroEnfriamientoTenaza > 0f) return;

        if (prefabBala != null && puntoDisparo != null)
        {
            GameObject nuevaBala = Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
            nuevaBala.transform.localScale = nuevaBala.transform.localScale * escalaBalaJugador * 1.5f;
            
            if (guiado)
            {
                Vector3 mouseWorldPos = puntoDisparo.position + transform.right;
                Camera cam = Camera.main;
                if (cam != null)
                {
                    Vector3 mPos = Input.mousePosition;
                    mPos.z = Mathf.Abs(cam.transform.position.z);
                    mouseWorldPos = cam.ScreenToWorldPoint(mPos);
                    mouseWorldPos.z = 0f;
                }
                Vector3 shootDir = (mouseWorldPos - puntoDisparo.position).normalized;
                nuevaBala.transform.right = shootDir;
            }
            else
            {
                if (transform.localScale.x < 0)
                {
                    nuevaBala.transform.right = -transform.right;
                }
            }

            Bala b = nuevaBala.GetComponent<Bala>();
            if (b != null)
            {
                b.dano = 4;
                b.velocidad = 9f;
            }

            SpriteRenderer sr = nuevaBala.GetComponent<SpriteRenderer>();
            if (sr != null && spriteMisil != null)
            {
                sr.sprite = spriteMisil;
                sr.color = Color.white;
            }

            LineRenderer trail = nuevaBala.GetComponent<LineRenderer>();
            if (trail != null)
            {
                trail.startColor = new Color(1f, 0.25f, 0f, 0.75f);
                trail.endColor = new Color(1f, 0.25f, 0f, 0f);
                trail.startWidth = 0.18f;
            }

            balasTenaza--;
            cronometroEnfriamientoTenaza = 5f;
            recoilTimer = 0.15f;

            if (audioSource != null && shootClip != null)
            {
                audioSource.PlayOneShot(shootClip);
            }

            if (balasTenaza <= 0)
            {
                AutoCambiarItem();
            }
        }
    }

    public void Reaparecer()
    {
        Vector3 puntoDestino;

        if (cristalActualEnEscena != null)
        {
            puntoDestino = cristalActualEnEscena.transform.position;

            if (usosDelCristalActual <= 2)
            {
                usosDelCristalActual--;
                if (usosDelCristalActual <= 0)
                {
                    Destroy(cristalActualEnEscena);
                }
            }
        }
        else
        {
            puntoDestino = posicionInicialNivel;
        }

        transform.position = puntoDestino;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        CameraFollow camScript = Camera.main.GetComponent<CameraFollow>();
        if (camScript != null)
        {
            camScript.ResetearCamara(puntoDestino);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (shootClip == null)
        {
            shootClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/shoot.ogg");
        }
        if (plantBlueClip == null)
        {
            plantBlueClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/confirmation_003.ogg");
        }
        if (plantPurpleClip == null)
        {
            plantPurpleClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/confirmation_004.ogg");
        }
    }
#endif
}