using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ControladorMenu : MonoBehaviour
{
    private Sprite roundedPanelSprite;

    public Sprite coinIconSprite;
    public AudioClip hoverSound;
    public AudioClip clickSound;

    private GameObject mainPlayButton;
    private GameObject mainNivelesButton;
    private GameObject seleccionNivelPanel;

    void Start()
    {
        Time.timeScale = 1f;
        CrearSpritesProcedimentales();
        ConstruirUIMonedasMenu();

        Button btn = GameObject.FindAnyObjectByType<Button>();
        if (btn != null)
        {
            mainPlayButton = btn.gameObject;
            InteractiveButton ib = btn.gameObject.GetComponent<InteractiveButton>();
            if (ib == null)
            {
                ib = btn.gameObject.AddComponent<InteractiveButton>();
            }
            ib.hoverSound = hoverSound;
            ib.clickSound = clickSound;

            RectTransform origRect = btn.GetComponent<RectTransform>();
            origRect.anchoredPosition = new Vector2(0f, -20f);

            Image origImg = btn.GetComponent<Image>();

            GameObject nivelesButtonGO = new GameObject("Button_Niveles");
            nivelesButtonGO.transform.SetParent(btn.transform.parent, false);
            mainNivelesButton = nivelesButtonGO;

            RectTransform nivRect = nivelesButtonGO.AddComponent<RectTransform>();
            nivRect.anchorMin = origRect.anchorMin;
            nivRect.anchorMax = origRect.anchorMax;
            nivRect.pivot = origRect.pivot;
            nivRect.sizeDelta = origRect.sizeDelta;
            nivRect.anchoredPosition = new Vector2(0f, -80f);
            nivRect.localScale = origRect.localScale;

            Image nivImg = nivelesButtonGO.AddComponent<Image>();
            if (origImg != null)
            {
                nivImg.sprite = origImg.sprite;
                nivImg.type = origImg.type;
                nivImg.color = origImg.color;
            }

            Button nivBtn = nivelesButtonGO.AddComponent<Button>();
            nivBtn.onClick.AddListener(AbrirSeleccionNivel);

            TextMeshProUGUI origText = btn.GetComponentInChildren<TextMeshProUGUI>();
            GameObject textGO = new GameObject("Text (TMP)");
            textGO.transform.SetParent(nivelesButtonGO.transform, false);

            RectTransform tRect = textGO.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI nivText = textGO.AddComponent<TextMeshProUGUI>();
            if (origText != null)
            {
                nivText.font = origText.font;
                nivText.fontStyle = origText.fontStyle;
                nivText.fontSize = origText.fontSize;
                nivText.color = origText.color;
                nivText.alignment = origText.alignment;
            }
            nivText.text = "NIVELES";

            InteractiveButton ibNiv = nivelesButtonGO.AddComponent<InteractiveButton>();
            ibNiv.hoverSound = hoverSound;
            ibNiv.clickSound = clickSound;
        }
    }

    void CrearSpritesProcedimentales()
    {
        roundedPanelSprite = GenerarSpriteRedondeado(64, 64, 16);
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

    void ConstruirUIMonedasMenu()
    {
        Canvas canvas = GameObject.FindAnyObjectByType<Canvas>();
        GameObject targetCanvasGO;

        if (canvas != null)
        {
            targetCanvasGO = canvas.gameObject;
        }
        else
        {
            targetCanvasGO = new GameObject("Canvas_Menu_Dinamico");
            Canvas c = targetCanvasGO.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 99;

            CanvasScaler scaler = targetCanvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            targetCanvasGO.AddComponent<GraphicRaycaster>();
        }

        GameObject borderGO = new GameObject("MenuMonedasBorder");
        borderGO.transform.SetParent(targetCanvasGO.transform, false);

        RectTransform borderRect = borderGO.AddComponent<RectTransform>();
        borderRect.anchorMin = new Vector2(1f, 0f);
        borderRect.anchorMax = new Vector2(1f, 0f);
        borderRect.pivot = new Vector2(1f, 0f);
        borderRect.anchoredPosition = new Vector2(-40f, 40f);
        borderRect.sizeDelta = new Vector2(140f, 48f);

        Image borderImg = borderGO.AddComponent<Image>();
        borderImg.sprite = roundedPanelSprite;
        borderImg.type = Image.Type.Sliced;
        borderImg.color = new Color(1f, 0.78f, 0f, 0.5f);

        GameObject monedasPanel = new GameObject("MenuMonedasPanel");
        monedasPanel.transform.SetParent(borderGO.transform, false);

        RectTransform rect = monedasPanel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(-4f, -4f);

        Image bg = monedasPanel.AddComponent<Image>();
        bg.sprite = roundedPanelSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.08f, 0.08f, 0.08f, 0.88f);

        GameObject iconGO = new GameObject("CoinIcon");
        iconGO.transform.SetParent(monedasPanel.transform, false);
        RectTransform iconRect = iconGO.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0f, 0.5f);
        iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.pivot = new Vector2(0f, 0.5f);
        iconRect.anchoredPosition = new Vector2(10f, 0f);
        iconRect.sizeDelta = new Vector2(28f, 28f);

        Image iconImg = iconGO.AddComponent<Image>();
        iconImg.sprite = coinIconSprite;

        GameObject textGO = new GameObject("TotalCoinsText");
        textGO.transform.SetParent(monedasPanel.transform, false);
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0.5f);
        textRect.anchorMax = new Vector2(1f, 0.5f);
        textRect.pivot = new Vector2(0f, 0.5f);
        textRect.anchoredPosition = new Vector2(45f, 0f);
        textRect.sizeDelta = new Vector2(-55f, 32f);

        int monedasTotales = PlayerPrefs.GetInt("TotalMonedas", 0);

        TextMeshProUGUI tmpText = textGO.AddComponent<TextMeshProUGUI>();
        tmpText.text = $"x{monedasTotales}";
        tmpText.color = new Color(1f, 0.85f, 0.2f, 1f);
        tmpText.alignment = TextAlignmentOptions.Left;
        tmpText.fontSize = 22f;
        tmpText.fontStyle = FontStyles.Bold;
    }

    public void EmpezarJuego()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void AbrirSeleccionNivel()
    {
        if (mainPlayButton != null) mainPlayButton.SetActive(false);
        if (mainNivelesButton != null) mainNivelesButton.SetActive(false);

        Canvas canvas = GameObject.FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        seleccionNivelPanel = new GameObject("SeleccionNivelPanel");
        seleccionNivelPanel.transform.SetParent(canvas.transform, false);

        RectTransform pRect = seleccionNivelPanel.AddComponent<RectTransform>();
        pRect.anchorMin = Vector2.zero;
        pRect.anchorMax = Vector2.one;
        pRect.sizeDelta = Vector2.zero;

        Image bg = seleccionNivelPanel.AddComponent<Image>();
        bg.sprite = roundedPanelSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.05f, 0.05f, 0.08f, 0.96f);

        GameObject titleGO = new GameObject("TitleText");
        titleGO.transform.SetParent(seleccionNivelPanel.transform, false);
        RectTransform tRect = titleGO.AddComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0.5f, 0.8f);
        tRect.anchorMax = new Vector2(0.5f, 0.8f);
        tRect.anchoredPosition = Vector2.zero;
        tRect.sizeDelta = new Vector2(600f, 60f);

        TextMeshProUGUI titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "SELECCIÓN DE NIVEL";
        titleText.color = new Color(1f, 0.85f, 0.2f, 1f);
        titleText.fontSize = 32f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;

        Sprite buttonSprite = null;
        TMP_FontAsset font = null;
        if (mainPlayButton != null)
        {
            Image img = mainPlayButton.GetComponent<Image>();
            if (img != null) buttonSprite = img.sprite;
            TextMeshProUGUI txt = mainPlayButton.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) font = txt.font;
        }

        CrearBotonNivel("NIVEL 1: Playas de Ecuador", 1, new Vector2(0f, 50f), buttonSprite, font, true);

        bool level2Unlocked = PlayerPrefs.GetInt("NivelMaxDesbloqueado", 1) >= 2;
        CrearBotonNivel(level2Unlocked ? "NIVEL 2: Ruinas de Timbuktú" : "NIVEL 2: [BLOQUEADO]", 2, new Vector2(0f, -15f), buttonSprite, font, level2Unlocked);

        CrearBotonVolver(buttonSprite, font);
    }

    private void CrearBotonNivel(string text, int levelIndex, Vector2 pos, Sprite btnSprite, TMP_FontAsset font, bool enabled)
    {
        GameObject btnGO = new GameObject($"Boton_Nivel_{levelIndex}");
        btnGO.transform.SetParent(seleccionNivelPanel.transform, false);

        RectTransform rect = btnGO.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(320f, 50f);

        Image img = btnGO.AddComponent<Image>();
        img.sprite = btnSprite;
        img.type = Image.Type.Sliced;
        img.color = enabled ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.5f);

        Button btn = btnGO.AddComponent<Button>();
        if (enabled)
        {
            btn.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                if (levelIndex == 1) SceneManager.LoadScene("SampleScene");
                else if (levelIndex == 2) SceneManager.LoadScene("Nivel2");
            });
        }

        GameObject txtGO = new GameObject("Text");
        txtGO.transform.SetParent(btnGO.transform, false);
        RectTransform tRect = txtGO.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI txtComp = txtGO.AddComponent<TextMeshProUGUI>();
        txtComp.text = text;
        txtComp.font = font;
        txtComp.fontSize = 18f;
        txtComp.color = enabled ? Color.white : new Color(0.8f, 0.8f, 0.8f, 0.6f);
        txtComp.fontStyle = FontStyles.Bold;
        txtComp.alignment = TextAlignmentOptions.Center;

        InteractiveButton ib = btnGO.AddComponent<InteractiveButton>();
        ib.hoverSound = hoverSound;
        ib.clickSound = clickSound;
    }

    private void CrearBotonVolver(Sprite btnSprite, TMP_FontAsset font)
    {
        GameObject btnGO = new GameObject("Boton_Volver");
        btnGO.transform.SetParent(seleccionNivelPanel.transform, false);

        RectTransform rect = btnGO.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.2f);
        rect.anchorMax = new Vector2(0.5f, 0.2f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(200f, 40f);

        Image img = btnGO.AddComponent<Image>();
        img.sprite = btnSprite;
        img.type = Image.Type.Sliced;

        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(CerrarSeleccionNivel);

        GameObject txtGO = new GameObject("Text");
        txtGO.transform.SetParent(btnGO.transform, false);
        RectTransform tRect = txtGO.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI txtComp = txtGO.AddComponent<TextMeshProUGUI>();
        txtComp.text = "VOLVER";
        txtComp.font = font;
        txtComp.fontSize = 16f;
        txtComp.color = Color.white;
        txtComp.fontStyle = FontStyles.Bold;
        txtComp.alignment = TextAlignmentOptions.Center;

        InteractiveButton ib = btnGO.AddComponent<InteractiveButton>();
        ib.hoverSound = hoverSound;
        ib.clickSound = clickSound;
    }

    private void CerrarSeleccionNivel()
    {
        if (seleccionNivelPanel != null)
        {
            Destroy(seleccionNivelPanel);
        }

        if (mainPlayButton != null) mainPlayButton.SetActive(true);
        if (mainNivelesButton != null) mainNivelesButton.SetActive(true);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (coinIconSprite == null)
        {
            coinIconSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Berie's_Adventure_Seaside_Asset_Pack_Free/Berie's_Adventure_Seaside_Asset_Pack_Free/PNG/collectibles_coin_gold_1.png");
        }
        if (hoverSound == null)
        {
            hoverSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/toggle_001.ogg");
        }
        if (clickSound == null)
        {
            clickSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/confirmation_003.ogg");
        }
    }
#endif
}