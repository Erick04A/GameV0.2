using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ControladorAmbiente : MonoBehaviour
{
    private Camera mainCam;
    private GameObject skyGO;
    private GameObject sunGO;
    private GameObject seaGO;
    private GameObject waveGO;
    private LineRenderer waveLine;
    
    private List<Transform> bgPlates = new List<Transform>();
    private List<float> bgOriginalX = new List<float>();

    private List<Transform> vegetation = new List<Transform>();
    private List<float> swayOffsets = new List<float>();
    private List<float> swaySpeeds = new List<float>();
    private List<float> swayAmps = new List<float>();

    private List<Transform> arrows = new List<Transform>();
    private List<Vector3> arrowInitialPositions = new List<Vector3>();
    private List<Vector3> arrowDirections = new List<Vector3>();

    private class WindWisp
    {
        public GameObject go;
        public LineRenderer lr;
        public float x;
        public float y;
        public float speed;
        public float length;
    }
    private List<WindWisp> wisps = new List<WindWisp>();

    private class Firefly
    {
        public GameObject go;
        public SpriteRenderer sr;
        public Vector3 position;
        public float speed;
        public float sinOffset;
        public float sinSpeed;
        public float sinAmp;
        public Vector3 direction;
    }
    private List<Firefly> fireflies = new List<Firefly>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void InitializeOnLoad()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MenuPrincipal")
        {
            return;
        }
        GameObject oldGo = GameObject.Find("ControladorAmbienteDynamic");
        if (oldGo != null)
        {
            DestroyImmediate(oldGo);
        }
        GameObject go = new GameObject("ControladorAmbienteDynamic");
        go.AddComponent<ControladorAmbiente>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (SceneManager.GetActiveScene().name == "MenuPrincipal")
        {
            Destroy(gameObject);
            return;
        }

        mainCam = Camera.main;
        if (mainCam == null) return;

        List<Transform> allTransforms = new List<Transform>();
        GameObject[] rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            allTransforms.AddRange(root.GetComponentsInChildren<Transform>(true));
        }

        foreach (Transform t in allTransforms)
        {
            if (t.gameObject == gameObject || t.parent == transform) continue;
            string nameLower = t.name.ToLower();
            if (nameLower.Contains("background"))
            {
                bgPlates.Add(t);
                bgOriginalX.Add(t.position.x);
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sortingOrder = -5;
                }
            }
            else if (nameLower.Contains("vegetation") || nameLower.Contains("palm") || nameLower.Contains("grass"))
            {
                vegetation.Add(t);
                swayOffsets.Add(Random.Range(0f, 10f));
                swaySpeeds.Add(Random.Range(1.2f, 2.5f));
                if (nameLower.Contains("palm") || nameLower.Contains("tree"))
                {
                    swayAmps.Add(Random.Range(3f, 6f));
                }
                else
                {
                    swayAmps.Add(Random.Range(7f, 14f));
                }
            }
            else if (nameLower.Contains("flecha") || nameLower.Contains("arrow") || nameLower.Contains("indicador"))
            {
                arrows.Add(t);
                arrowInitialPositions.Add(t.position);
                arrowDirections.Add(t.right);
            }
            else
            {
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    string spriteName = sr.sprite.name.ToLower();
                    if (spriteName.Contains("flecha") || spriteName.Contains("arrow"))
                    {
                        arrows.Add(t);
                        arrowInitialPositions.Add(t.position);
                        arrowDirections.Add(t.right);
                    }
                }
            }
        }

        if (bgPlates.Count == 0)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            Sprite whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

            skyGO = new GameObject("ProceduralSky");
            skyGO.transform.SetParent(transform);
            SpriteRenderer skySR = skyGO.AddComponent<SpriteRenderer>();
            skySR.sprite = whiteSprite;
            skySR.color = new Color(0.1f, 0.14f, 0.24f, 1f);
            skyGO.transform.localScale = new Vector3(120f, 60f, 1f);
            skySR.sortingOrder = -20;

            sunGO = new GameObject("ProceduralSun");
            sunGO.transform.SetParent(transform);
            SpriteRenderer sunSR = sunGO.AddComponent<SpriteRenderer>();
            Texture2D circleTex = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                    float alpha = Mathf.Clamp01(1f - (dist / 16f));
                    circleTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha));
                }
            }
            circleTex.Apply();
            sunSR.sprite = Sprite.Create(circleTex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
            sunSR.color = new Color(1f, 0.85f, 0.5f, 0.45f);
            sunGO.transform.localScale = new Vector3(4f, 4f, 1f);
            sunSR.sortingOrder = -19;

            seaGO = new GameObject("ProceduralSea");
            seaGO.transform.SetParent(transform);
            SpriteRenderer seaSR = seaGO.AddComponent<SpriteRenderer>();
            seaSR.sprite = whiteSprite;
            seaSR.color = new Color(0.15f, 0.28f, 0.42f, 1f);
            seaGO.transform.localScale = new Vector3(120f, 15f, 1f);
            seaSR.sortingOrder = -18;
        }

        Shader shaderDefault = Shader.Find("Sprites/Default");

        if (SceneManager.GetActiveScene().name != "Nivel2")
        {
            waveGO = new GameObject("WaveShoreline");
            waveGO.transform.SetParent(transform);
            waveLine = waveGO.AddComponent<LineRenderer>();
            waveLine.startWidth = 0.14f;
            waveLine.endWidth = 0.14f;
            waveLine.positionCount = 80;
            waveLine.useWorldSpace = true;
            if (shaderDefault != null)
            {
                waveLine.material = new Material(shaderDefault);
            }
            waveLine.startColor = new Color(1f, 1f, 1f, 0.65f);
            waveLine.endColor = new Color(1f, 1f, 1f, 0.65f);
            waveLine.sortingOrder = -2;
        }

        if (SceneManager.GetActiveScene().name == "Nivel2")
        {
            Texture2D fireflyTex = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                    float alpha = Mathf.Clamp01(1f - (dist / 16f));
                    fireflyTex.SetPixel(x, y, new Color(0.4f, 1f, 0.2f, alpha));
                }
            }
            fireflyTex.Apply();
            Sprite fireflySprite = Sprite.Create(fireflyTex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));

            for (int i = 0; i < 20; i++)
            {
                Firefly f = new Firefly();
                f.go = new GameObject("Firefly_" + i);
                f.go.transform.SetParent(transform);
                f.sr = f.go.AddComponent<SpriteRenderer>();
                f.sr.sprite = fireflySprite;
                f.sr.sortingOrder = 5;
                f.go.transform.localScale = new Vector3(0.18f, 0.18f, 1f);
                f.position = new Vector3(Random.Range(-10f, 42f), Random.Range(-2f, 4.5f), 0f);
                f.go.transform.position = f.position;
                f.speed = Random.Range(0.2f, 0.6f);
                f.sinOffset = Random.Range(0f, 100f);
                f.sinSpeed = Random.Range(0.8f, 1.8f);
                f.sinAmp = Random.Range(0.15f, 0.35f);
                f.direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f), 0f).normalized;
                fireflies.Add(f);
            }
        }

        float camX = mainCam.transform.position.x;
        float camWidth = mainCam.orthographicSize * mainCam.aspect;
        for (int i = 0; i < 4; i++)
        {
            WindWisp w = new WindWisp();
            w.go = new GameObject("WindWisp_" + i);
            w.go.transform.SetParent(transform);
            w.lr = w.go.AddComponent<LineRenderer>();
            w.lr.startWidth = 0.03f;
            w.lr.endWidth = 0.03f;
            w.lr.positionCount = 2;
            w.lr.useWorldSpace = true;
            if (shaderDefault != null)
            {
                w.lr.material = new Material(shaderDefault);
            }
            w.lr.startColor = new Color(1f, 1f, 1f, 0.12f);
            w.lr.endColor = new Color(1f, 1f, 1f, 0.0f);
            w.lr.sortingOrder = 3;
            w.x = Random.Range(camX - camWidth, camX + camWidth);
            w.y = Random.Range(-0.8f, 3.5f);
            w.speed = Random.Range(4f, 8f);
            w.length = Random.Range(1.5f, 3.5f);
            wisps.Add(w);
        }
    }

    void Update()
    {
        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null) return;
        }

        float camX = mainCam.transform.position.x;
        float camY = mainCam.transform.position.y;
        float camHeight = mainCam.orthographicSize;
        float camWidth = camHeight * mainCam.aspect;

        for (int i = 0; i < bgPlates.Count; i++)
        {
            if (bgPlates[i] == null) continue;
            float offset = camX * 0.35f;
            bgPlates[i].position = new Vector3(bgOriginalX[i] + offset, bgPlates[i].position.y, bgPlates[i].position.z);
        }

        if (skyGO != null)
        {
            skyGO.transform.position = new Vector3(camX * 0.97f, camY * 0.97f + 8f, 10f);
        }
        if (sunGO != null)
        {
            sunGO.transform.position = new Vector3(camX * 0.95f + 12f, camY * 0.95f + 9f, 10f);
        }
        if (seaGO != null)
        {
            seaGO.transform.position = new Vector3(camX * 0.9f, -3.2f, 10f);
        }

        if (waveLine != null)
        {
            int count = waveLine.positionCount;
            float leftBound = camX - camWidth - 10f;
            float rightBound = camX + camWidth + 25f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / (count - 1);
                float x = Mathf.Lerp(leftBound, rightBound, t);
                float tide = Mathf.Sin(Time.time * 0.7f) * 0.18f;
                float ripple = Mathf.Sin(x * 0.4f + Time.time * 1.2f) * 0.05f;
                float y = -0.71f + tide + ripple;
                waveLine.SetPosition(i, new Vector3(x, y, 0f));
            }
        }

        for (int i = 0; i < arrows.Count; i++)
        {
            if (arrows[i] == null) continue;
            float offset = Mathf.PingPong(Time.time * 1.5f, 0.4f);
            arrows[i].position = arrowInitialPositions[i] + arrowDirections[i] * offset;
        }

        for (int i = 0; i < vegetation.Count; i++)
        {
            if (vegetation[i] == null) continue;
            float angle = Mathf.Sin(Time.time * swaySpeeds[i] + swayOffsets[i]) * swayAmps[i];
            vegetation[i].rotation = Quaternion.Euler(0, 0, angle);
        }

        for (int i = 0; i < wisps.Count; i++)
        {
            WindWisp w = wisps[i];
            w.x -= w.speed * Time.deltaTime;
            if (w.x < camX - camWidth - w.length - 2f)
            {
                w.x = camX + camWidth + Random.Range(2f, 8f);
                w.y = Random.Range(-0.8f, 3.5f);
                w.speed = Random.Range(4f, 8f);
                w.length = Random.Range(1.5f, 3.5f);
            }
            w.lr.SetPosition(0, new Vector3(w.x, w.y, 0f));
            w.lr.SetPosition(1, new Vector3(w.x + w.length, w.y, 0f));
        }

        for (int i = 0; i < fireflies.Count; i++)
        {
            Firefly f = fireflies[i];
            f.position += f.direction * f.speed * Time.deltaTime;
            f.sinOffset += Time.deltaTime * f.sinSpeed;
            Vector3 sway = new Vector3(Mathf.Sin(f.sinOffset) * f.sinAmp, Mathf.Cos(f.sinOffset * 0.7f) * f.sinAmp, 0f);
            f.go.transform.position = f.position + sway;
            if (f.sr != null)
            {
                float glow = 0.4f + Mathf.PingPong(Time.time * 0.8f + f.sinOffset, 0.6f);
                f.sr.color = new Color(0.4f, 1f, 0.2f, glow);
            }
            if (f.position.x < -12f) f.position.x = 44f;
            else if (f.position.x > 44f) f.position.x = -12f;
            if (f.position.y < -3.5f) f.position.y = 5.5f;
            else if (f.position.y > 5.5f) f.position.y = -3.5f;
        }
    }
}
