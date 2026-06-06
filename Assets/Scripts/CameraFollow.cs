using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    
    [Header("Configuración de Suavizado")]
    public float smoothSpeedY = 5f; 
    public float offsetVertical = 1f; 

    [Header("Límites")]
    public float limiteInferiorY = 0f; 

    [Header("Sacudida de Pantalla (Screen Shake)")]
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;
    private Vector3 shakeOffset = Vector3.zero;

    private float maxX = -Mathf.Infinity;
    private float limiteMaxCameraX = Mathf.Infinity;
    private bool arenaActive = false;
    private float wallFrozenX = 0f;
    private float minCameraX = -Mathf.Infinity;
    private GameObject muro;

    private void LateUpdate()
    {
        if (target == null) return;

        if (muro == null)
        {
            muro = GameObject.Find("MuroRetroceso");
        }

        if (limiteMaxCameraX == Mathf.Infinity)
        {
            JefeCangrejo jefe = GameObject.FindAnyObjectByType<JefeCangrejo>();
            if (jefe != null)
            {
                limiteMaxCameraX = jefe.transform.position.x - 8.3f;
                wallFrozenX = jefe.transform.position.x - 12.8f;
                minCameraX = wallFrozenX + 9.5f;
            }
            else
            {
                JefeLechuza lechuza = GameObject.FindAnyObjectByType<JefeLechuza>();
                if (lechuza != null)
                {
                    limiteMaxCameraX = lechuza.transform.position.x - 8.3f;
                    wallFrozenX = lechuza.transform.position.x - 12.8f;
                    minCameraX = wallFrozenX + 9.5f;
                }
            }
        }

        if (!arenaActive && maxX >= minCameraX && minCameraX != -Mathf.Infinity)
        {
            arenaActive = true;
        }

        if (arenaActive)
        {
            float targetCamX = target.position.x;
            maxX = Mathf.Clamp(targetCamX, minCameraX, wallFrozenX + 18.0f);
            if (muro != null)
            {
                muro.transform.position = new Vector3(minCameraX, transform.position.y, transform.position.z);
            }
        }
        else
        {
            if (target.position.x > maxX)
            {
                maxX = target.position.x;
            }
        }

        float targetY = target.position.y + offsetVertical;

        if (targetY < limiteInferiorY) {
            targetY = limiteInferiorY;
        }
        
        float smoothY = Mathf.Lerp(transform.position.y, targetY, smoothSpeedY * Time.deltaTime);

        Vector3 targetPosition = new Vector3(maxX, smoothY, transform.position.z);

        if (shakeDuration > 0)
        {
            shakeOffset = Random.insideUnitCircle * shakeMagnitude;
            shakeDuration -= Time.unscaledDeltaTime; 
            shakeMagnitude = Mathf.Lerp(shakeMagnitude, 0f, Time.unscaledDeltaTime * 4f);
        }
        else
        {
            shakeOffset = Vector3.zero;
        }

        transform.position = targetPosition + shakeOffset;
    }

    public void ActivarSacudida(float duracion, float magnitud)
    {
        shakeDuration = duracion;
        shakeMagnitude = magnitud;
    }

    public void ResetearCamara(Vector3 nuevaPosicion)
    {
        maxX = nuevaPosicion.x;
        float yReseteo = Mathf.Max(nuevaPosicion.y + offsetVertical, limiteInferiorY);
        transform.position = new Vector3(maxX, yReseteo, transform.position.z);
        arenaActive = false;
        if (muro == null)
        {
            muro = GameObject.Find("MuroRetroceso");
        }
        if (muro != null)
        {
            muro.transform.localPosition = Vector3.zero;
        }
    }
}