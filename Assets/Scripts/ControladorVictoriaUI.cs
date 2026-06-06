using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorVictoriaUI : MonoBehaviour
{
    void Start()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        Button btnReiniciar = null;
        Button btnMenu = null;

        foreach (Button btn in buttons)
        {
            TextMeshProUGUI txt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
            {
                string textLower = txt.text.ToLower();
                if (textLower.Contains("reiniciar"))
                {
                    btnReiniciar = btn;
                }
                else if (textLower.Contains("menu") || textLower.Contains("principal"))
                {
                    btnMenu = btn;
                }
            }
        }

        if (btnReiniciar != null)
        {
            btnReiniciar.onClick.RemoveAllListeners();
            btnReiniciar.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            });
        }

        if (btnMenu != null)
        {
            btnMenu.onClick.RemoveAllListeners();
            btnMenu.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MenuPrincipal");
            });
        }

        if (SceneManager.GetActiveScene().name == "SampleScene")
        {
            PlayerPrefs.SetInt("NivelMaxDesbloqueado", 2);
            PlayerPrefs.SetInt("TieneTenaza", 1);
            PlayerPrefs.Save();

            GameObject annTextGO = new GameObject("AnnouncementText");
            annTextGO.transform.SetParent(transform, false);
            RectTransform annRect = annTextGO.AddComponent<RectTransform>();
            annRect.anchorMin = new Vector2(0.5f, 0.5f);
            annRect.anchorMax = new Vector2(0.5f, 0.5f);
            annRect.pivot = new Vector2(0.5f, 0.5f);
            annRect.anchoredPosition = new Vector2(0f, 120f);
            annRect.sizeDelta = new Vector2(800f, 100f);

            TextMeshProUGUI annText = annTextGO.AddComponent<TextMeshProUGUI>();
            annText.text = "<color=#FFD700><b>\u00a1NUEVO ARMAMENTO ADQUIRIDO!</b></color>\n<size=20>Se ha a\u00f1adido el Ca\u00f1\u00f3n Tenaza a tu inventario.</size>";
            annText.alignment = TextAlignmentOptions.Center;
            annText.fontSize = 28;

            if (btnReiniciar != null)
            {
                RectTransform rTrans = btnReiniciar.GetComponent<RectTransform>();
                rTrans.anchoredPosition = new Vector2(0f, -50f);
            }

            if (btnMenu != null)
            {
                RectTransform mTrans = btnMenu.GetComponent<RectTransform>();
                mTrans.anchoredPosition = new Vector2(0f, -100f);
            }

            Button refBtn = (btnReiniciar != null) ? btnReiniciar : btnMenu;
            if (refBtn != null)
            {
                GameObject nextBtnGO = new GameObject("Button_SiguienteNivel");
                nextBtnGO.transform.SetParent(transform, false);

                RectTransform nextTrans = nextBtnGO.AddComponent<RectTransform>();
                RectTransform refTrans = refBtn.GetComponent<RectTransform>();
                nextTrans.anchorMin = refTrans.anchorMin;
                nextTrans.anchorMax = refTrans.anchorMax;
                nextTrans.pivot = refTrans.pivot;
                nextTrans.sizeDelta = refTrans.sizeDelta;
                nextTrans.localScale = refTrans.localScale;
                nextTrans.anchoredPosition = new Vector2(0f, 0f);

                Image origImg = refBtn.GetComponent<Image>();
                Image nextImg = nextBtnGO.AddComponent<Image>();
                if (origImg != null)
                {
                    nextImg.sprite = origImg.sprite;
                    nextImg.type = origImg.type;
                    nextImg.color = origImg.color;
                }

                Button nextBtn = nextBtnGO.AddComponent<Button>();
                nextBtn.onClick.AddListener(() =>
                {
                    Time.timeScale = 1f;
                    SceneManager.LoadScene("Nivel2");
                });

                TextMeshProUGUI origText = refBtn.GetComponentInChildren<TextMeshProUGUI>();
                GameObject textGO = new GameObject("Text (TMP)");
                textGO.transform.SetParent(nextBtnGO.transform, false);

                RectTransform tRect = textGO.AddComponent<RectTransform>();
                tRect.anchorMin = Vector2.zero;
                tRect.anchorMax = Vector2.one;
                tRect.sizeDelta = Vector2.zero;

                TextMeshProUGUI nextText = textGO.AddComponent<TextMeshProUGUI>();
                if (origText != null)
                {
                    nextText.font = origText.font;
                    nextText.fontStyle = origText.fontStyle;
                    nextText.fontSize = origText.fontSize;
                    nextText.color = origText.color;
                    nextText.alignment = origText.alignment;
                }
                nextText.text = "SIGUIENTE NIVEL";

                InteractiveButton origIb = refBtn.GetComponent<InteractiveButton>();
                if (origIb != null)
                {
                    InteractiveButton nextIb = nextBtnGO.AddComponent<InteractiveButton>();
                    nextIb.hoverSound = origIb.hoverSound;
                    nextIb.clickSound = origIb.clickSound;
                }
            }
        }
    }
}
