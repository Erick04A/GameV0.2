using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractiveButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 targetScale = Vector3.one;
    private Color targetColor = Color.white;
    private Image buttonImage;
    private Color originalColor;
    private AudioSource audioSource;

    public AudioClip hoverSound;
    public AudioClip clickSound;

    void Start()
    {
        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            originalColor = buttonImage.color;
            targetColor = originalColor;
        }

        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 12f);
        if (buttonImage != null)
        {
            buttonImage.color = Color.Lerp(buttonImage.color, targetColor, Time.deltaTime * 12f);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = new Vector3(1.08f, 1.08f, 1.08f);
        targetColor = new Color(1f, 0.85f, 0.2f, 1f);
        if (audioSource != null && hoverSound != null)
        {
            audioSource.PlayOneShot(hoverSound, 0.5f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        targetColor = originalColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = new Vector3(0.95f, 0.95f, 0.95f);
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound, 0.7f);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = new Vector3(1.08f, 1.08f, 1.08f);
    }
}
