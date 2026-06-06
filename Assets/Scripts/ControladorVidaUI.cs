using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ControladorVidaUI : MonoBehaviour
{
    private Player jugador;
    private JefeCangrejo jefe;
    private JefeLechuza jefeLechuza;
    private SistemaCristales sistemaCristales;

    private int playerMaxVida = 10;
    private int jefeMaxVida = 30;

    private GameObject canvasGO;
    private GameObject playerPanelGO;
    private GameObject jefePanelGO;

    private Image playerFillImage;
    private Image jefeFillImage;

    private TextMeshProUGUI playerText;
    private TextMeshProUGUI jefeText;

    private GameObject pauseButtonGO;
    private GameObject mainPausePanelGO;
    private GameObject confirmExitPanelGO;

    private GameObject inventarioPanelGO;
    private GameObject[] slotCards = new GameObject[4];
    private Image[] slotBorders = new Image[4];
    private Image[] slotIcons = new Image[4];
    private TextMeshProUGUI[] slotCountTexts = new TextMeshProUGUI[4];

    private Sprite spriteAzul;
    private Sprite spriteMorado;
    private Sprite spritePistola;
    private Sprite spriteTenaza;

    private float playerCurrentFill = 1f;
    private float playerTargetFill = 1f;
    private float jefeCurrentFill = 1f;
    private float jefeTargetFill = 1f;

    private float[] slotCurrentScales = new float[] { 0.9f, 0.9f, 0.9f, 0.9f };
    private float[] slotCurrentAlphas = new float[] { 0.45f, 0.45f, 0.45f, 0.45f };

    private Sprite solidWhiteSprite;
    private Sprite roundedPanelSprite;
    private Sprite roundedButtonSprite;
    private Coroutine hitStopCoroutine;
    private float lightningTimer = 2f;

    void Start()
    {
        Time.timeScale = 1f;
        jugador = GetComponent<Player>();
        if (jugador != null)
        {
            playerMaxVida = jugador.vidaActual;
        }

        sistemaCristales = GetComponent<SistemaCristales>();

        jefe = GameObject.FindAnyObjectByType<JefeCangrejo>();
        if (jefe != null)
        {
            jefeMaxVida = jefe.vida;
        }
        else
        {
            jefeLechuza = GameObject.FindAnyObjectByType<JefeLechuza>();
            if (jefeLechuza != null)
            {
                jefeMaxVida = jefeLechuza.vida;
            }
        }

        CrearSpritesProcedimentales();
        ObtenerSpritesInventario();
        ConstruirUI();
    }

    void CrearSpritesProcedimentales()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        solidWhiteSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        roundedPanelSprite = GenerarSpriteRedondeado(64, 64, 16);
        roundedButtonSprite = GenerarSpriteRedondeado(64, 64, 20);
    }

    Sprite GenerarSpriteRedondeado(int width, int height, int radius)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] cols = tex.GetPixels();
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.clear;
        tex.SetPixels(cols);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool inside = true;
                if (x < radius && y > height - 1 - radius)
                {
                    float dx = radius - x;
                    float dy = radius - (height - 1 - y);
                    if (dx * dx + dy * dy > radius * radius) inside = false;
                }
                else if (x > width - 1 - radius && y > height - 1 - radius)
                {
                    float dx = radius - (width - 1 - x);
                    float dy = radius - (height - 1 - y);
                    if (dx * dx + dy * dy > radius * radius) inside = false;
                }
                else if (x < radius && y < radius)
                {
                    float dx = radius - x;
                    float dy = radius - y;
                    if (dx * dx + dy * dy > radius * radius) inside = false;
                }
                else if (x > width - 1 - radius && y < radius)
                {
                    float dx = radius - (width - 1 - x);
                    float dy = radius - y;
                    if (dx * dx + dy * dy > radius * radius) inside = false;
                }

                if (inside)
                {
                    tex.SetPixel(x, y, Color.white);
                }
            }
        }
        tex.Apply();
        Vector4 border = new Vector4(radius, radius, radius, radius);
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }

    void ObtenerSpritesInventario()
    {
        if (sistemaCristales != null)
        {
            if (sistemaCristales.prefabAzul != null)
            {
                SpriteRenderer sr = sistemaCristales.prefabAzul.GetComponentInChildren<SpriteRenderer>();
                if (sr != null) spriteAzul = sr.sprite;
            }

            if (sistemaCristales.prefabMorado != null)
            {
                SpriteRenderer sr = sistemaCristales.prefabMorado.GetComponentInChildren<SpriteRenderer>();
                if (sr != null) spriteMorado = sr.sprite;
            }

            if (sistemaCristales.objetoPistolaVisual != null)
            {
                SpriteRenderer sr = sistemaCristales.objetoPistolaVisual.GetComponentInChildren<SpriteRenderer>();
                if (sr != null) spritePistola = sr.sprite;
            }
            spriteTenaza = sistemaCristales.spriteTenaza;
        }
    }

    void ConstruirUI()
    {
        canvasGO = new GameObject("Canvas_Vida_Dinamico");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 99;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        playerPanelGO = new GameObject("PlayerPanel");
        playerPanelGO.transform.SetParent(canvasGO.transform, false);
        
        RectTransform playerRect = playerPanelGO.AddComponent<RectTransform>();
        playerRect.anchorMin = new Vector2(0, 1);
        playerRect.anchorMax = new Vector2(0, 1);
        playerRect.pivot = new Vector2(0, 1);
        playerRect.anchoredPosition = new Vector2(40, -40);
        playerRect.sizeDelta = new Vector2(350, 100);

        Image playerPanelBg = playerPanelGO.AddComponent<Image>();
        playerPanelBg.sprite = roundedPanelSprite;
        playerPanelBg.type = Image.Type.Sliced;
        playerPanelBg.color = new Color(0.08f, 0.08f, 0.08f, 0.75f);

        GameObject pBarBgGO = new GameObject("BarBackground");
        pBarBgGO.transform.SetParent(playerPanelGO.transform, false);
        RectTransform pBarBgRect = pBarBgGO.AddComponent<RectTransform>();
        pBarBgRect.anchorMin = new Vector2(0, 0);
        pBarBgRect.anchorMax = new Vector2(1, 0);
        pBarBgRect.pivot = new Vector2(0.5f, 0f);
        pBarBgRect.anchoredPosition = new Vector2(0, 15);
        pBarBgRect.sizeDelta = new Vector2(-40, 20);

        Image pBarBgImg = pBarBgGO.AddComponent<Image>();
        pBarBgImg.sprite = roundedPanelSprite;
        pBarBgImg.type = Image.Type.Sliced;
        pBarBgImg.color = new Color(0.2f, 0.1f, 0.1f, 1f);

        GameObject pBarFillGO = new GameObject("BarFill");
        pBarFillGO.transform.SetParent(pBarBgGO.transform, false);
        RectTransform pBarFillRect = pBarFillGO.AddComponent<RectTransform>();
        pBarFillRect.anchorMin = Vector2.zero;
        pBarFillRect.anchorMax = Vector2.one;
        pBarFillRect.sizeDelta = Vector2.zero;

        playerFillImage = pBarFillGO.AddComponent<Image>();
        playerFillImage.sprite = roundedPanelSprite;
        playerFillImage.type = Image.Type.Filled;
        playerFillImage.fillMethod = Image.FillMethod.Horizontal;
        playerFillImage.fillAmount = 1f;
        playerFillImage.color = new Color(0.2f, 0.82f, 0.38f, 1f);

        GameObject pTextGO = new GameObject("PlayerText");
        pTextGO.transform.SetParent(playerPanelGO.transform, false);
        RectTransform pTextRect = pTextGO.AddComponent<RectTransform>();
        pTextRect.anchorMin = new Vector2(0, 1);
        pTextRect.anchorMax = new Vector2(1, 1);
        pTextRect.pivot = new Vector2(0.5f, 1f);
        pTextRect.anchoredPosition = new Vector2(0, -15);
        pTextRect.sizeDelta = new Vector2(-40, 35);

        playerText = pTextGO.AddComponent<TextMeshProUGUI>();
        playerText.text = "HP Cerdito: 10 / 10";
        playerText.fontSize = 24;
        playerText.fontStyle = FontStyles.Bold;
        playerText.color = Color.white;
        playerText.alignment = TextAlignmentOptions.Left;

        jefePanelGO = new GameObject("JefePanel");
        jefePanelGO.transform.SetParent(canvasGO.transform, false);
        
        RectTransform jefeRect = jefePanelGO.AddComponent<RectTransform>();
        jefeRect.anchorMin = new Vector2(0.5f, 1);
        jefeRect.anchorMax = new Vector2(0.5f, 1);
        jefeRect.pivot = new Vector2(0.5f, 1);
        jefeRect.anchoredPosition = new Vector2(0, -40);
        jefeRect.sizeDelta = new Vector2(550, 110);

        Image jefePanelBg = jefePanelGO.AddComponent<Image>();
        jefePanelBg.sprite = roundedPanelSprite;
        jefePanelBg.type = Image.Type.Sliced;
        jefePanelBg.color = new Color(0.12f, 0.05f, 0.05f, 0.85f);

        GameObject jBarBgGO = new GameObject("BarBackground");
        jBarBgGO.transform.SetParent(jefePanelGO.transform, false);
        RectTransform jBarBgRect = jBarBgGO.AddComponent<RectTransform>();
        jBarBgRect.anchorMin = new Vector2(0, 0);
        jBarBgRect.anchorMax = new Vector2(1, 0);
        jBarBgRect.pivot = new Vector2(0.5f, 0f);
        jBarBgRect.anchoredPosition = new Vector2(0, 18);
        jBarBgRect.sizeDelta = new Vector2(-40, 24);

        Image jBarBgImg = jBarBgGO.AddComponent<Image>();
        jBarBgImg.sprite = roundedPanelSprite;
        jBarBgImg.type = Image.Type.Sliced;
        jBarBgImg.color = new Color(0.15f, 0.08f, 0.08f, 1f);

        GameObject jBarFillGO = new GameObject("BarFill");
        jBarFillGO.transform.SetParent(jBarBgGO.transform, false);
        RectTransform jBarFillRect = jBarFillGO.AddComponent<RectTransform>();
        jBarFillRect.anchorMin = Vector2.zero;
        jBarFillRect.anchorMax = Vector2.one;
        jBarFillRect.sizeDelta = Vector2.zero;

        jefeFillImage = jBarFillGO.AddComponent<Image>();
        jefeFillImage.sprite = roundedPanelSprite;
        jefeFillImage.type = Image.Type.Filled;
        jefeFillImage.fillMethod = Image.FillMethod.Horizontal;
        jefeFillImage.fillAmount = 1f;
        jefeFillImage.color = new Color(0.85f, 0.12f, 0.12f, 1f);

        GameObject jTextGO = new GameObject("JefeText");
        jTextGO.transform.SetParent(jefePanelGO.transform, false);
        RectTransform jTextRect = jTextGO.AddComponent<RectTransform>();
        jTextRect.anchorMin = new Vector2(0, 1);
        jTextRect.anchorMax = new Vector2(1, 1);
        jTextRect.pivot = new Vector2(0.5f, 1f);
        jTextRect.anchoredPosition = new Vector2(0, -15);
        jTextRect.sizeDelta = new Vector2(-40, 40);

        jefeText = jTextGO.AddComponent<TextMeshProUGUI>();
        jefeText.text = "JEFE CANGREJO: 30 / 30";
        jefeText.fontSize = 26;
        jefeText.fontStyle = FontStyles.Bold;
        jefeText.color = new Color(1f, 0.3f, 0.3f, 1f);
        jefeText.alignment = TextAlignmentOptions.Center;

        jefePanelGO.SetActive(false);

        ConstruirHUDInventario();
        ConstruirBotonPausaYPaneles();
    }

    void ConstruirHUDInventario()
    {
        inventarioPanelGO = new GameObject("InventoryPanel");
        inventarioPanelGO.transform.SetParent(canvasGO.transform, false);

        RectTransform invRect = inventarioPanelGO.AddComponent<RectTransform>();
        invRect.anchorMin = new Vector2(1, 1);
        invRect.anchorMax = new Vector2(1, 1);
        invRect.pivot = new Vector2(1, 1);
        invRect.anchoredPosition = new Vector2(-40, -40);
        invRect.sizeDelta = new Vector2(480, 110);

        Image invBg = inventarioPanelGO.AddComponent<Image>();
        invBg.sprite = roundedPanelSprite;
        invBg.type = Image.Type.Sliced;
        invBg.color = new Color(0.08f, 0.08f, 0.08f, 0.65f);

        string[] nombres = { "Slot_Azul", "Slot_Morado", "Slot_Arma", "Slot_Tenaza" };
        float[] posicionesX = { -345f, -235f, -125f, -15f };
        Sprite[] spritesDeItem = { spriteAzul, spriteMorado, spritePistola, spriteTenaza };
        Color[] fallbackColores = { new Color(0f, 0.5f, 1f, 0.8f), new Color(0.6f, 0.2f, 0.8f, 0.8f), new Color(0.5f, 0.5f, 0.5f, 0.8f), new Color(0.9f, 0.3f, 0.3f, 0.8f) };

        for (int i = 0; i < 4; i++)
        {
            GameObject cardGO = new GameObject(nombres[i]);
            cardGO.transform.SetParent(inventarioPanelGO.transform, false);
            slotCards[i] = cardGO;

            RectTransform cardRect = cardGO.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(1, 0.5f);
            cardRect.anchorMax = new Vector2(1, 0.5f);
            cardRect.pivot = new Vector2(1, 0.5f);
            cardRect.anchoredPosition = new Vector2(posicionesX[i], 0);
            cardRect.sizeDelta = new Vector2(90, 90);

            Image cardBg = cardGO.AddComponent<Image>();
            cardBg.sprite = roundedPanelSprite;
            cardBg.type = Image.Type.Sliced;
            cardBg.color = new Color(0.12f, 0.12f, 0.12f, 0.85f);

            GameObject borderGO = new GameObject("Border");
            borderGO.transform.SetParent(cardGO.transform, false);
            RectTransform borderRect = borderGO.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = new Vector2(6, 6);

            slotBorders[i] = borderGO.AddComponent<Image>();
            slotBorders[i].sprite = roundedPanelSprite;
            slotBorders[i].type = Image.Type.Sliced;
            slotBorders[i].color = new Color(1f, 0.8f, 0f, 0.9f);
            slotBorders[i].enabled = false;

            GameObject iconGO = new GameObject("Icon");
            iconGO.transform.SetParent(cardGO.transform, false);
            RectTransform iconRect = iconGO.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = new Vector2(0, 10);
            iconRect.sizeDelta = new Vector2(48, 48);

            slotIcons[i] = iconGO.AddComponent<Image>();
            if (spritesDeItem[i] != null)
            {
                slotIcons[i].sprite = spritesDeItem[i];
                slotIcons[i].color = Color.white;
                slotIcons[i].preserveAspect = true;
            }
            else
            {
                slotIcons[i].sprite = solidWhiteSprite;
                slotIcons[i].color = fallbackColores[i];
            }

            GameObject countGO = new GameObject("CountText");
            countGO.transform.SetParent(cardGO.transform, false);
            RectTransform countRect = countGO.AddComponent<RectTransform>();
            countRect.anchorMin = new Vector2(0, 0);
            countRect.anchorMax = new Vector2(1, 0);
            countRect.pivot = new Vector2(0.5f, 0f);
            countRect.anchoredPosition = new Vector2(0, 5);
            countRect.sizeDelta = new Vector2(0, 30);

            slotCountTexts[i] = countGO.AddComponent<TextMeshProUGUI>();
            slotCountTexts[i].text = "x0";
            slotCountTexts[i].fontSize = 20;
            slotCountTexts[i].fontStyle = FontStyles.Bold;
            slotCountTexts[i].color = Color.white;
            slotCountTexts[i].alignment = TextAlignmentOptions.Center;
        }
    }

    void Update()
    {
        if (jefe == null && jefeLechuza == null)
        {
            jefe = GameObject.FindAnyObjectByType<JefeCangrejo>();
            if (jefe != null)
            {
                jefeMaxVida = jefe.vida;
            }
            else
            {
                jefeLechuza = GameObject.FindAnyObjectByType<JefeLechuza>();
                if (jefeLechuza != null)
                {
                    jefeMaxVida = jefeLechuza.vida;
                }
            }
        }

        bool enCombate = false;

        if (jugador != null)
        {
            if (jefe != null)
            {
                float distancia = Vector2.Distance(jugador.transform.position, jefe.transform.position);
                int vidaJefe = Mathf.Max(0, jefe.vida);
                enCombate = (distancia <= jefe.rangoDeteccion) && (vidaJefe > 0);
            }
            else if (jefeLechuza != null)
            {
                float distancia = Vector2.Distance(jugador.transform.position, jefeLechuza.transform.position);
                int vidaJefe = Mathf.Max(0, jefeLechuza.vida);
                enCombate = (distancia <= jefeLechuza.rangoDeteccion) && (vidaJefe > 0);
            }
        }

        if (enCombate)
        {
            playerPanelGO.SetActive(true);
            jefePanelGO.SetActive(true);

            if (jugador != null)
            {
                int vidaActual = Mathf.Max(0, jugador.vidaActual);
                playerText.text = $"HP Cerdito: {vidaActual} / {playerMaxVida}";
                
                playerTargetFill = (float)vidaActual / playerMaxVida;
                playerCurrentFill = Mathf.Lerp(playerCurrentFill, playerTargetFill, Time.deltaTime * 6f);
                playerFillImage.fillAmount = playerCurrentFill;
            }

            if (jefe != null)
            {
                int vidaJefe = Mathf.Max(0, jefe.vida);
                jefeText.text = $"JEFE CANGREJO: {vidaJefe} / {jefeMaxVida}";
                
                jefeTargetFill = (float)vidaJefe / jefeMaxVida;
                jefeCurrentFill = Mathf.Lerp(jefeCurrentFill, jefeTargetFill, Time.deltaTime * 6f);
                jefeFillImage.fillAmount = jefeCurrentFill;
            }
            else if (jefeLechuza != null)
            {
                int vidaJefe = Mathf.Max(0, jefeLechuza.vida);
                jefeText.text = $"JEFA LECHUZA: {vidaJefe} / {jefeMaxVida}";
                
                jefeTargetFill = (float)vidaJefe / jefeMaxVida;
                jefeCurrentFill = Mathf.Lerp(jefeCurrentFill, jefeTargetFill, Time.deltaTime * 6f);
                jefeFillImage.fillAmount = jefeCurrentFill;
            }
        }
        else
        {
            playerPanelGO.SetActive(false);
            jefePanelGO.SetActive(false);
        }

        if (sistemaCristales != null)
        {
            int seleccionado = sistemaCristales.indiceSeleccionado;

            slotCountTexts[0].text = $"x{sistemaCristales.azulesRestantes}";
            slotCountTexts[1].text = $"x{sistemaCristales.moradosRestantes}";
            slotCountTexts[2].text = "INF";
            if (sistemaCristales.cronometroEnfriamientoTenaza > 0f)
            {
                slotCountTexts[3].text = $"x{sistemaCristales.balasTenaza} ({sistemaCristales.cronometroEnfriamientoTenaza:F1}s)";
            }
            else
            {
                slotCountTexts[3].text = $"x{sistemaCristales.balasTenaza}";
            }

            float[] posicionesBaseX = { -15f, -125f, -235f, -345f };
            int contadorActivos = 0;

            for (int i = 3; i >= 0; i--)
            {
                bool vacio = (i == 0 && sistemaCristales.azulesRestantes <= 0) || 
                             (i == 1 && sistemaCristales.moradosRestantes <= 0) ||
                             (i == 3 && (sistemaCristales.balasTenaza <= 0 || PlayerPrefs.GetInt("TieneTenaza", 0) == 0));

                if (!vacio)
                {
                    slotCards[i].SetActive(true);
                    float targetX = posicionesBaseX[contadorActivos];
                    
                    RectTransform rect = slotCards[i].GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        float currentX = rect.anchoredPosition.x;
                        float newX = Mathf.Lerp(currentX, targetX, Time.deltaTime * 8f);
                        rect.anchoredPosition = new Vector2(newX, rect.anchoredPosition.y);
                    }
                    
                    contadorActivos++;
                }
                else
                {
                    slotCards[i].SetActive(false);
                }
            }

            for (int i = 0; i < 4; i++)
            {
                bool esSeleccionado = (i == seleccionado);

                float targetScale = esSeleccionado ? 1.15f : 0.90f;
                float targetAlpha = esSeleccionado ? 1.0f : 0.45f;

                if (i == 3 && sistemaCristales.cronometroEnfriamientoTenaza > 0f)
                {
                    targetAlpha *= 0.5f;
                }

                slotCurrentScales[i] = Mathf.Lerp(slotCurrentScales[i], targetScale, Time.deltaTime * 10f);
                slotCurrentAlphas[i] = Mathf.Lerp(slotCurrentAlphas[i], targetAlpha, Time.deltaTime * 10f);

                slotCards[i].transform.localScale = Vector3.one * slotCurrentScales[i];

                Image cardBg = slotCards[i].GetComponent<Image>();
                if (cardBg != null)
                {
                    cardBg.color = new Color(0.12f, 0.12f, 0.12f, slotCurrentAlphas[i] * 0.85f);
                }

                if (slotIcons[i] != null)
                {
                    Color c = slotIcons[i].color;
                    slotIcons[i].color = new Color(c.r, c.g, c.b, slotCurrentAlphas[i]);
                }

                if (slotCountTexts[i] != null)
                {
                    slotCountTexts[i].color = new Color(1f, 1f, 1f, slotCurrentAlphas[i]);
                }

                if (slotBorders[i] != null)
                {
                    slotBorders[i].enabled = esSeleccionado;
                }
            }
        }

        if (jugador != null && jugador.transform.position.x > 18f && !muriendo)
        {
            lightningTimer -= Time.deltaTime;
            if (lightningTimer <= 0f)
            {
                lightningTimer = Random.Range(3.5f, 6.5f);
                TriggerScreenFlash(new Color(1f, 0.1f, 0.2f, 0.35f), 0.15f);
                
                CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
                if (cam != null)
                {
                    cam.ActivarSacudida(0.25f, 0.08f);
                }

                float randX = jugador.transform.position.x + Random.Range(-7f, 7f);
                StartCoroutine(GenerarRayo(new Vector3(randX, 10f, 0f), new Vector3(randX + Random.Range(-1.5f, 1.5f), -2f, 0f)));
            }
        }
    }

    private System.Collections.IEnumerator GenerarRayo(Vector3 start, Vector3 end)
    {
        GameObject lightningGO = new GameObject("LightningBolt");
        LineRenderer line = lightningGO.AddComponent<LineRenderer>();
        line.startWidth = 0.14f;
        line.endWidth = 0.02f;
        
        Shader shaderDefault = Shader.Find("Sprites/Default");
        if (shaderDefault != null)
        {
            line.material = new Material(shaderDefault);
        }
        
        line.startColor = new Color(1f, 0.1f, 0.2f, 1f);
        line.endColor = new Color(1f, 0.1f, 0.2f, 0.5f);
        line.sortingOrder = 5;
        
        System.Collections.Generic.List<Vector3> points = new System.Collections.Generic.List<Vector3>();
        points.Add(start);
        
        int segments = 8;
        Vector3 current = start;
        for (int i = 1; i < segments; i++)
        {
            float t = (float)i / segments;
            Vector3 targetPoint = Vector3.Lerp(start, end, t);
            targetPoint.x += Random.Range(-0.8f, 0.8f);
            points.Add(targetPoint);
        }
        points.Add(end);
        
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
        {
            line.SetPosition(i, points[i]);
        }
        
        yield return new WaitForSeconds(0.12f);
        
        float elapsed = 0f;
        float dur = 0.08f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dur;
            line.startColor = new Color(1f, 0.1f, 0.2f, Mathf.Lerp(1f, 0f, t));
            line.endColor = new Color(1f, 0.1f, 0.2f, Mathf.Lerp(0.5f, 0f, t));
            yield return null;
        }
        Destroy(lightningGO);
    }

    void ConstruirBotonPausaYPaneles()
    {
        pauseButtonGO = new GameObject("PauseButton");
        pauseButtonGO.transform.SetParent(canvasGO.transform, false);

        RectTransform btnRect = pauseButtonGO.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0f, 0f);
        btnRect.anchorMax = new Vector2(0f, 0f);
        btnRect.pivot = new Vector2(0f, 0f);
        btnRect.anchoredPosition = new Vector2(40f, 40f);
        btnRect.sizeDelta = new Vector2(130f, 50f);

        Image btnBorder = pauseButtonGO.AddComponent<Image>();
        btnBorder.sprite = roundedButtonSprite;
        btnBorder.type = Image.Type.Sliced;
        btnBorder.color = new Color(1f, 0.78f, 0f, 0.5f);

        GameObject btnBgGO = new GameObject("Bg");
        btnBgGO.transform.SetParent(pauseButtonGO.transform, false);
        RectTransform btnBgRect = btnBgGO.AddComponent<RectTransform>();
        btnBgRect.anchorMin = Vector2.zero;
        btnBgRect.anchorMax = Vector2.one;
        btnBgRect.sizeDelta = new Vector2(-4f, -4f);

        Image btnBg = btnBgGO.AddComponent<Image>();
        btnBg.sprite = roundedButtonSprite;
        btnBg.type = Image.Type.Sliced;
        btnBg.color = new Color(0.08f, 0.08f, 0.08f, 0.88f);

        GameObject btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(btnBgGO.transform, false);
        RectTransform btnTextRect = btnTextGO.AddComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI btnText = btnTextGO.AddComponent<TextMeshProUGUI>();
        btnText.text = "PAUSA";
        btnText.fontSize = 18;
        btnText.fontStyle = FontStyles.Bold;
        btnText.color = Color.white;
        btnText.alignment = TextAlignmentOptions.Center;

        Button btn = btnBgGO.AddComponent<Button>();
        btn.onClick.AddListener(AbrirMenuPausa);

        mainPausePanelGO = new GameObject("MainPausePanel");
        mainPausePanelGO.transform.SetParent(canvasGO.transform, false);

        RectTransform panelRect = mainPausePanelGO.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(400f, 280f);

        Image panelBorder = mainPausePanelGO.AddComponent<Image>();
        panelBorder.sprite = roundedPanelSprite;
        panelBorder.type = Image.Type.Sliced;
        panelBorder.color = new Color(1f, 0.78f, 0f, 0.65f);

        GameObject panelBgGO = new GameObject("Bg");
        panelBgGO.transform.SetParent(mainPausePanelGO.transform, false);
        RectTransform panelBgRect = panelBgGO.AddComponent<RectTransform>();
        panelBgRect.anchorMin = Vector2.zero;
        panelBgRect.anchorMax = Vector2.one;
        panelBgRect.sizeDelta = new Vector2(-4f, -4f);

        Image panelBg = panelBgGO.AddComponent<Image>();
        panelBg.sprite = roundedPanelSprite;
        panelBg.type = Image.Type.Sliced;
        panelBg.color = new Color(0.06f, 0.06f, 0.06f, 0.95f);

        GameObject titleGO = new GameObject("TitleText");
        titleGO.transform.SetParent(panelBgGO.transform, false);
        RectTransform titleRect = titleGO.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -25);
        titleRect.sizeDelta = new Vector2(0, 45);

        TextMeshProUGUI titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "<color=#FFD700>JUEGO PAUSADO</color>";
        titleText.fontSize = 28;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;

        CrearBotonMenu(panelBgGO.transform, "BtnContinuar", "CONTINUAR", new Vector2(0, 10), new Vector2(260, 50), ContinuarJuego);
        CrearBotonMenu(panelBgGO.transform, "BtnSalir", "SALIR", new Vector2(0, -60), new Vector2(260, 50), PreguntarSalir, true);

        mainPausePanelGO.SetActive(false);

        confirmExitPanelGO = new GameObject("ConfirmExitPanel");
        confirmExitPanelGO.transform.SetParent(canvasGO.transform, false);

        RectTransform confRect = confirmExitPanelGO.AddComponent<RectTransform>();
        confRect.anchorMin = new Vector2(0.5f, 0.5f);
        confRect.anchorMax = new Vector2(0.5f, 0.5f);
        confRect.pivot = new Vector2(0.5f, 0.5f);
        confRect.anchoredPosition = Vector2.zero;
        confRect.sizeDelta = new Vector2(450f, 320f);

        Image confBorder = confirmExitPanelGO.AddComponent<Image>();
        confBorder.sprite = roundedPanelSprite;
        confBorder.type = Image.Type.Sliced;
        confBorder.color = new Color(0.9f, 0.2f, 0.2f, 0.75f);

        GameObject confBgGO = new GameObject("Bg");
        confBgGO.transform.SetParent(confirmExitPanelGO.transform, false);
        RectTransform confBgRect = confBgGO.AddComponent<RectTransform>();
        confBgRect.anchorMin = Vector2.zero;
        confBgRect.anchorMax = Vector2.one;
        confBgRect.sizeDelta = new Vector2(-4f, -4f);

        Image confBg = confBgGO.AddComponent<Image>();
        confBg.sprite = roundedPanelSprite;
        confBg.type = Image.Type.Sliced;
        confBg.color = new Color(0.08f, 0.05f, 0.05f, 0.98f);

        GameObject msgGO = new GameObject("WarningMsgText");
        msgGO.transform.SetParent(confBgGO.transform, false);
        RectTransform msgRect = msgGO.AddComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0, 1);
        msgRect.anchorMax = new Vector2(1, 1);
        msgRect.pivot = new Vector2(0.5f, 1f);
        msgRect.anchoredPosition = new Vector2(0, -30);
        msgRect.sizeDelta = new Vector2(-40, 150);

        TextMeshProUGUI msgText = msgGO.AddComponent<TextMeshProUGUI>();
        msgText.text = "ESTAS SEGURO DE SALIR?\n\n<size=17><color=#FF6666>Perderas todas las monedas y el progreso de este nivel.</color></size>";
        msgText.fontSize = 22;
        msgText.fontStyle = FontStyles.Bold;
        msgText.alignment = TextAlignmentOptions.Center;

        CrearBotonMenu(confBgGO.transform, "BtnSi", "SI", new Vector2(-95, -95), new Vector2(160, 50), ConfirmarSalir, true);
        CrearBotonMenu(confBgGO.transform, "BtnNo", "NO", new Vector2(95, -95), new Vector2(160, 50), CancelarSalir);

        confirmExitPanelGO.SetActive(false);
    }

    void CrearBotonMenu(Transform parent, string goName, string textVal, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction action, bool isRed = false)
    {
        GameObject btnBorderGO = new GameObject(goName);
        btnBorderGO.transform.SetParent(parent, false);

        RectTransform rect = btnBorderGO.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Image border = btnBorderGO.AddComponent<Image>();
        border.sprite = roundedButtonSprite;
        border.type = Image.Type.Sliced;
        border.color = isRed ? new Color(0.9f, 0.2f, 0.2f, 0.7f) : new Color(1f, 0.78f, 0f, 0.5f);

        GameObject btnBgGO = new GameObject("Bg");
        btnBgGO.transform.SetParent(btnBorderGO.transform, false);
        RectTransform bgRect = btnBgGO.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = new Vector2(-4f, -4f);

        Image bg = btnBgGO.AddComponent<Image>();
        bg.sprite = roundedButtonSprite;
        bg.type = Image.Type.Sliced;
        bg.color = isRed ? new Color(0.18f, 0.05f, 0.05f, 0.95f) : new Color(0.1f, 0.1f, 0.1f, 0.95f);

        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(btnBgGO.transform, false);
        RectTransform txtRect = textGO.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI txt = textGO.AddComponent<TextMeshProUGUI>();
        txt.text = textVal;
        txt.fontSize = 20;
        txt.fontStyle = FontStyles.Bold;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.Center;

        Button btn = btnBgGO.AddComponent<Button>();
        btn.onClick.AddListener(action);
    }

    public void TriggerScreenFlash(Color color, float duration)
    {
        if (canvasGO == null) return;
        GameObject flashGO = new GameObject("ScreenFlash");
        flashGO.transform.SetParent(canvasGO.transform, false);
        
        RectTransform rect = flashGO.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        
        Image img = flashGO.AddComponent<Image>();
        img.sprite = solidWhiteSprite;
        img.color = color;
        
        StartCoroutine(AnimarScreenFlash(flashGO, img, duration));
    }

    private System.Collections.IEnumerator AnimarScreenFlash(GameObject obj, Image img, float duration)
    {
        float elapsed = 0f;
        Color initialColor = img.color;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            if (img != null)
            {
                img.color = new Color(initialColor.r, initialColor.g, initialColor.b, Mathf.Lerp(initialColor.a, 0f, t));
            }
            yield return null;
        }
        Destroy(obj);
    }

    public void TriggerHitStop(float duration)
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            Time.timeScale = 1f;
        }
        hitStopCoroutine = StartCoroutine(AnimarHitStop(duration));
    }

    private System.Collections.IEnumerator AnimarHitStop(float duration)
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        hitStopCoroutine = null;
    }

    public void CrearPolvo(Vector3 posicion, Vector3 escalaInicial, Color color, Vector3 velocidad)
    {
        GameObject p = new GameObject("PolvoProcedimental");
        p.transform.position = posicion;
        p.transform.localScale = escalaInicial;
        
        SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
        sr.sprite = solidWhiteSprite;
        sr.color = color;
        sr.sortingOrder = 3;
        
        StartCoroutine(AnimarPolvo(p, sr, velocidad));
    }

    private System.Collections.IEnumerator AnimarPolvo(GameObject obj, SpriteRenderer sr, Vector3 vel)
    {
        float elapsed = 0f;
        float duration = 0.4f;
        Vector3 initialScale = obj.transform.localScale;
        Color initialColor = sr.color;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            if (obj == null) yield break;
            obj.transform.position += vel * Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
            sr.color = new Color(initialColor.r, initialColor.g, initialColor.b, Mathf.Lerp(initialColor.a, 0f, t));
            yield return null;
        }
        Destroy(obj);
    }

    public void CrearChispas(Vector3 posicion, Color color, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            GameObject spark = new GameObject("ProceduralSpark");
            spark.transform.position = posicion;
            
            float size = Random.Range(0.08f, 0.18f);
            spark.transform.localScale = new Vector3(size, size, 1f);
            
            SpriteRenderer sr = spark.AddComponent<SpriteRenderer>();
            sr.sprite = solidWhiteSprite;
            sr.color = color;
            sr.sortingOrder = 4;
            
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float force = Random.Range(3f, 7f);
            Vector3 vel = new Vector3(Mathf.Cos(angle) * force, Mathf.Sin(angle) * force + Random.Range(1f, 3f), 0f);
            
            StartCoroutine(AnimarChispa(spark, sr, vel));
        }
    }

    private System.Collections.IEnumerator AnimarChispa(GameObject obj, SpriteRenderer sr, Vector3 vel)
    {
        float elapsed = 0f;
        float duration = Random.Range(0.25f, 0.35f);
        Vector3 initialScale = obj.transform.localScale;
        Color initialColor = sr.color;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            if (obj == null) yield break;
            
            vel += (Vector3)Physics2D.gravity * 0.15f * Time.deltaTime;
            obj.transform.position += vel * Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
            sr.color = new Color(initialColor.r, initialColor.g, initialColor.b, Mathf.Lerp(initialColor.a, 0f, t));
            
            yield return null;
        }
        Destroy(obj);
    }

    public void TriggerRageWarning()
    {
        StartCoroutine(AnimarRageWarning());
    }

    private System.Collections.IEnumerator AnimarRageWarning()
    {
        GameObject banner = new GameObject("RageWarningBanner");
        banner.transform.SetParent(canvasGO.transform, false);
        
        RectTransform rect = banner.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(-1920f, 0f);
        rect.sizeDelta = new Vector2(0f, 160f);
        
        Image img = banner.AddComponent<Image>();
        img.sprite = roundedPanelSprite;
        img.type = Image.Type.Sliced;
        img.color = new Color(0.18f, 0.04f, 0.04f, 0.88f);
        
        GameObject borderGO = new GameObject("Border");
        borderGO.transform.SetParent(banner.transform, false);
        RectTransform borderRect = borderGO.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(4f, 4f);
        
        Image borderImg = borderGO.AddComponent<Image>();
        borderImg.sprite = roundedPanelSprite;
        borderImg.type = Image.Type.Sliced;
        borderImg.color = new Color(1f, 0.15f, 0.15f, 0.6f);
        
        GameObject textGO = new GameObject("RageText");
        textGO.transform.SetParent(banner.transform, false);
        RectTransform txtRect = textGO.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI txt = textGO.AddComponent<TextMeshProUGUI>();
        txt.text = "<color=#FF3333><size=28>ADVERTENCIA</size></color>\n<size=46><b>MODO FURIA ACTIVADO</b></size>";
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.Center;
        txt.fontStyle = FontStyles.Bold;
        txt.lineSpacing = -10f;
        
        float elapsed = 0f;
        float dur = 0.4f;
        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / dur;
            rect.anchoredPosition = new Vector2(Mathf.Lerp(-1920f, 0f, Mathf.Sin(t * Mathf.PI * 0.5f)), 0f);
            yield return null;
        }
        
        rect.anchoredPosition = Vector2.zero;
        
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.8f, 0.35f);
        }
        
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(0.8f);
        Time.timeScale = 1f;
        
        elapsed = 0f;
        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / dur;
            rect.anchoredPosition = new Vector2(Mathf.Lerp(0f, 1920f, t * t), 0f);
            yield return null;
        }
        
        Destroy(banner);
    }

    private bool muriendo
    {
        get
        {
            if (jugador != null && jugador.vidaActual <= 0) return true;
            if (jefe != null && jefe.vida <= 0) return true;
            if (jefeLechuza != null && jefeLechuza.vida <= 0) return true;
            return false;
        }
    }

    void AbrirMenuPausa()
    {
        Time.timeScale = 0f;
        if (pauseButtonGO != null) pauseButtonGO.SetActive(false);
        if (mainPausePanelGO != null) mainPausePanelGO.SetActive(true);
        if (confirmExitPanelGO != null) confirmExitPanelGO.SetActive(false);
        Cursor.visible = true;
    }

    void ContinuarJuego()
    {
        Time.timeScale = 1f;
        if (pauseButtonGO != null) pauseButtonGO.SetActive(true);
        if (mainPausePanelGO != null) mainPausePanelGO.SetActive(false);
        if (confirmExitPanelGO != null) confirmExitPanelGO.SetActive(false);
    }

    void PreguntarSalir()
    {
        if (mainPausePanelGO != null) mainPausePanelGO.SetActive(false);
        if (confirmExitPanelGO != null) confirmExitPanelGO.SetActive(true);
    }

    void ConfirmarSalir()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    void CancelarSalir()
    {
        if (mainPausePanelGO != null) mainPausePanelGO.SetActive(true);
        if (confirmExitPanelGO != null) confirmExitPanelGO.SetActive(false);
    }
}
