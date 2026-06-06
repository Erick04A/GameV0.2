using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5;
    private Rigidbody2D rb2D;
    private float move;

    public float jumpForce = 4;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;

    public int vidaActual = 15;

    public int coins;
    public TMP_Text textCoins;

    public AudioSource audioSource;
    public AudioClip coinClip;
    public AudioClip barrelClip;
    public AudioClip jumpClip;
    public AudioClip walkClip;
    public AudioClip hurtClip;
    public AudioClip missileHurtClip;
    public AudioClip spikeHurtClip;
    public AudioClip screamClip;
    private float stepTimer = 0f;

    private Animator animator;
    private float dustTimer = 0f;
    private float invincibilityTimer = 0f;
    private bool wasGrounded;
    private bool isFallingScreamTriggered = false;
    private float confusionTimer = 0f;

    void Start()
    {
        Time.timeScale = 1f;
        vidaActual = 15;
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        if (textCoins != null) textCoins.text = coins.ToString();

        if (GetComponent<ControladorVidaUI>() == null)
        {
            gameObject.AddComponent<ControladorVidaUI>();
        }

        wasGrounded = true;
    }

    void Update()
    {
        if (confusionTimer > 0f)
        {
            confusionTimer -= Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 20f) * 15f);
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(0.8f, 0.4f, 0.9f, 1f);
            }
        }
        else
        {
            transform.rotation = Quaternion.identity;
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.white;
            }
        }

        move = Input.GetAxisRaw("Horizontal");
        if (confusionTimer > 0f)
        {
            move = -move;
        }
        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

        SistemaCristales sistema = GetComponent<SistemaCristales>();
        bool aiming = (sistema != null && (sistema.indiceSeleccionado == 2 || (sistema.indiceSeleccionado == 3 && sistema.balasTenaza > 0 && PlayerPrefs.GetInt("TieneTenaza", 0) == 1)));

        if (aiming)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 mPos = Input.mousePosition;
                mPos.z = Mathf.Abs(cam.transform.position.z);
                Vector3 mousePos = cam.ScreenToWorldPoint(mPos);
                float facing = mousePos.x >= transform.position.x ? 1f : -1f;
                transform.localScale = new Vector3(facing, 1f, 1f);
            }
        }
        else
        {
            if (move != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(move), 1f, 1f);
            }
        }

        if (Input.GetButtonDown("Jump") && isGrounded && confusionTimer <= 0f)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
            SpawnDust(18f, new Vector3(0, -0.27f, 0));
            if (audioSource != null && jumpClip != null)
            {
                audioSource.PlayOneShot(jumpClip);
            }
        }

        if (animator != null)
        {
            if (HasParameter("Speed")) animator.SetFloat("Speed", Mathf.Abs(move));
            if (HasParameter("VerticalVelocity")) animator.SetFloat("VerticalVelocity", rb2D.linearVelocity.y);
            if (HasParameter("IsGrounded")) animator.SetBool("IsGrounded", isGrounded);
        }

        if (isGrounded && Mathf.Abs(move) > 0.1f)
        {
            dustTimer -= Time.deltaTime;
            if (dustTimer <= 0f)
            {
                SpawnDust(10f, new Vector3(-Mathf.Sign(move) * 0.2f, -0.1f, 0));
                dustTimer = 0.15f;
            }
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                if (audioSource != null && walkClip != null)
                {
                    audioSource.PlayOneShot(walkClip, 0.45f);
                }
                stepTimer = 0.32f;
            }
        }
        else
        {
            stepTimer = 0f;
        }

        if (isGrounded && !wasGrounded)
        {
            SpawnLandingDust();
        }
        wasGrounded = isGrounded;

        if (isGrounded)
        {
            if (isFallingScreamTriggered)
            {
                isFallingScreamTriggered = false;
                if (audioSource != null && audioSource.clip == screamClip)
                {
                    audioSource.Stop();
                    audioSource.clip = null;
                }
            }
        }

        if (!isGrounded && rb2D.linearVelocity.y < -6f && !isFallingScreamTriggered)
        {
            isFallingScreamTriggered = true;
            if (audioSource != null && screamClip != null)
            {
                audioSource.Stop();
                audioSource.clip = screamClip;
                audioSource.Play();
            }
        }

        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }
    }

    private void SpawnDust(float scaleVal, Vector3 localOffset)
    {
        var ui = GetComponent<ControladorVidaUI>();
        if (ui != null)
        {
            Vector3 vel = new Vector3(-Mathf.Sign(transform.localScale.x) * 0.8f, Random.Range(0.2f, 0.6f), 0);
            ui.CrearPolvo(transform.position + localOffset, new Vector3(scaleVal, scaleVal, 1f), new Color(0.9f, 0.8f, 0.6f, 0.8f), vel);
        }
    }

    private void SpawnLandingDust()
    {
        var ui = GetComponent<ControladorVidaUI>();
        if (ui != null)
        {
            for (int i = 0; i < 8; i++)
            {
                float size = Random.Range(12f, 25f);
                float speedX = Random.Range(1.8f, 4.2f);
                if (i % 2 == 0) speedX = -speedX;
                Vector3 vel = new Vector3(speedX, Random.Range(0.4f, 1.8f), 0f);
                Vector3 offset = new Vector3(Mathf.Sign(speedX) * 0.15f, -0.1f, 0f);
                ui.CrearPolvo(transform.position + offset, new Vector3(size, size, 1f), new Color(0.9f, 0.8f, 0.6f, 0.75f), vel);
            }
        }
    }

    private bool HasParameter(string paramName)
    {
        if (animator == null) return false;
        foreach (var param in animator.parameters)
        {
            if (param.name == paramName) return true;
        }
        return false;
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    public void RecibirDano(int cantidad = 1)
    {
        if (vidaActual <= 0) return;
        if (invincibilityTimer > 0f) return;

        AudioClip clipAUsar = (missileHurtClip != null) ? missileHurtClip : hurtClip;
        if (audioSource != null && clipAUsar != null)
        {
            if (audioSource.clip == screamClip) audioSource.Stop();
            audioSource.PlayOneShot(clipAUsar);
        }

        vidaActual -= cantidad;
        invincibilityTimer = 1.2f;

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            StartCoroutine(SecuenciaMuerteCinematica());
            return;
        }

        var ui = GetComponent<ControladorVidaUI>();
        if (ui != null)
        {
            ui.TriggerScreenFlash(new Color(1f, 0f, 0f, 0.5f), 0.2f);
            ui.TriggerHitStop(0.08f);
        }

        var cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.2f, 0.18f);
        }
    }

    private System.Collections.IEnumerator SecuenciaMuerteCinematica()
    {
        Time.timeScale = 0.1f;
        
        var ui = GetComponent<ControladorVidaUI>();
        if (ui != null)
        {
            ui.TriggerScreenFlash(new Color(0f, 0f, 0f, 0.85f), 0.4f);
        }

        var cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.ActivarSacudida(0.4f, 0.3f);
        }

        yield return new WaitForSecondsRealtime(0.4f);
        Time.timeScale = 1f;
        MuerteYReaparecerReal();
    }

    public void AplicarConfusion(float duracion)
    {
        confusionTimer = duracion;
    }

    public void StopFallingScream()
    {
        isFallingScreamTriggered = false;
        if (audioSource != null && audioSource.clip == screamClip)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
    }

    private void MuerteYReaparecerReal()
    {
        vidaActual = 15;
        StopFallingScream();
        
        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero;
        }
        
        SistemaCristales sistema = GetComponent<SistemaCristales>();
        if (sistema != null)
        {
            sistema.Reaparecer();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemigo") || collision.GetComponent<JefeCangrejo>() != null)
        {
            RecibirDano(3);
            return;
        }

        if (collision.transform.CompareTag("Coin"))
        {
            audioSource.PlayOneShot(coinClip);
            Destroy(collision.gameObject);
            coins++;
            if (textCoins != null) textCoins.text = coins.ToString();
        }

        if (collision.transform.CompareTag("Spikes"))
        {
            if (collision.GetComponent<JefeCangrejo>() != null)
            {
                RecibirDano(3);
            }
            else
            {
                AudioClip spikeClip = (spikeHurtClip != null) ? spikeHurtClip : hurtClip;
                if (audioSource != null && spikeClip != null)
                {
                    if (audioSource.clip == screamClip) audioSource.Stop();
                    audioSource.PlayOneShot(spikeClip);
                }
                StartCoroutine(SecuenciaMuerteCinematica());
            }
        }

        if (collision.transform.CompareTag("Barrel"))
        {
            audioSource.PlayOneShot(barrelClip);
            
            Vector2 knockbackDir = (rb2D.position - (Vector2)collision.transform.position).normalized;
            rb2D.linearVelocity = Vector2.zero;
            rb2D.AddForce(knockbackDir * 3, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();
            foreach (BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }
            
            collision.GetComponent<Animator>().enabled = true;
            Destroy(collision.gameObject, 0.5f);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemigo") || collision.GetComponent<JefeCangrejo>() != null)
        {
            RecibirDano(3);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemigo") || collision.collider.GetComponent<JefeCangrejo>() != null)
        {
            RecibirDano(3);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemigo") || collision.collider.GetComponent<JefeCangrejo>() != null)
        {
            RecibirDano(3);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (jumpClip == null)
        {
            jumpClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/jump.ogg");
        }
        if (walkClip == null)
        {
            walkClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/walking.ogg");
        }
        if (hurtClip == null || (hurtClip != null && (hurtClip.name == "impact_blow_2150" || hurtClip.name == "man_in_pain" || hurtClip.name == "ow_pain" || hurtClip.name == "hurt")))
        {
            hurtClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/cartoon_hurt_2195.mp3");
        }
        if (spikeHurtClip == null || (spikeHurtClip != null && (spikeHurtClip.name == "spike_slice_2152" || spikeHurtClip.name == "hurt" || spikeHurtClip.name == "cartoon_ugh_395")))
        {
            spikeHurtClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/cartoon_metal_resonant_2609.mp3");
        }
        if (screamClip == null || (screamClip != null && (screamClip.name == "scream_falling_cartoon" || screamClip.name == "scream" || screamClip.name == "male_falling_scream" || screamClip.name == "cartoon_fall_whistle_395")))
        {
            screamClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/short_whistle_fall_406.mp3");
        }
        if (missileHurtClip == null || (missileHurtClip != null && (missileHurtClip.name == "punch_fast_2047")))
        {
            missileHurtClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MusicAndSounds/Sonidos/cartoon_hit_746.mp3");
        }
    }
#endif
}