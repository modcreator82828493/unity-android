using UnityEngine;

// Меню предметов внизу экрана. Выбери предмет и тапни по карте: он появится над этим местом.
// HAND = обычный режим (таскать мелонов).
public class ItemSpawner : MonoBehaviour
{
    public static bool HandMode = true;

    static readonly string[] Names = { "HAND", "BALL", "CRATE", "BARREL", "ANVIL", "PLANK", "BOMB", "TIRE", "BALLOON", "WMELON" };
    int selected = 0;

    static float UiScale() { return Mathf.Max(1f, Screen.height / 540f); }

    static Rect Btn(int i)
    {
        return new Rect(10 + i * 94, Screen.height / UiScale() - 54, 90, 44);
    }

    public static bool IsOverUI(Vector2 screenPos)
    {
        float s = UiScale();
        var p = new Vector2(screenPos.x / s, (Screen.height - screenPos.y) / s);
        for (int i = 0; i < Names.Length; i++) if (Btn(i).Contains(p)) return true;
        return false;
    }

    void Update()
    {
        HandMode = selected == 0;
        if (selected == 0) return;
        if (!InputCompat.PrimaryDown || IsOverUI(InputCompat.PointerPos)) return;
        if (RagdollSpawner.IsOverUI(InputCompat.PointerPos)) return;

        var cam = Camera.main;
        Ray r = cam.ScreenPointToRay(InputCompat.PointerPos);
        Vector3 p = Physics.Raycast(r, out RaycastHit hit, 100f) ? hit.point : r.GetPoint(8f);
        Spawn(selected, p + Vector3.up * 2f);
    }

    void OnGUI()
    {
        float s = UiScale();
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        var old = GUI.color;
        for (int i = 0; i < Names.Length; i++)
        {
            GUI.color = i == selected ? new Color(1f, 0.85f, 0.3f) : Color.white;
            if (GUI.Button(Btn(i), Names[i])) selected = i;
        }
        GUI.color = old;
    }

    // ---------- создание предметов ----------

    GameObject Make(PrimitiveType type, Vector3 pos, Vector3 scale, float mass, Color color, string name)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        var rb = go.AddComponent<Rigidbody>();
        rb.mass = mass;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Destroy(go, 90f);
        return go;
    }

    void UseMeshCollider(GameObject go)
    {
        Destroy(go.GetComponent<Collider>());
        var mc = go.AddComponent<MeshCollider>();
        mc.convex = true;
    }

    void Spawn(int id, Vector3 p)
    {
        switch (Names[id])
        {
            case "BALL":
                Make(PrimitiveType.Sphere, p, Vector3.one * 1.2f, 40f, new Color(0.2f, 0.2f, 0.25f), "Ball");
                break;
            case "CRATE":
                Make(PrimitiveType.Cube, p, Vector3.one * 0.7f, 10f, new Color(0.6f, 0.4f, 0.2f), "Crate");
                break;
            case "BARREL":
                {
                    var go = Make(PrimitiveType.Cylinder, p, new Vector3(0.6f, 0.5f, 0.6f), 15f, new Color(0.8f, 0.15f, 0.1f), "Barrel");
                    UseMeshCollider(go);
                    break;
                }
            case "ANVIL":
                Make(PrimitiveType.Cube, p, new Vector3(0.8f, 0.5f, 0.5f), 120f, new Color(0.15f, 0.15f, 0.18f), "Anvil");
                break;
            case "PLANK":
                Make(PrimitiveType.Cube, p, new Vector3(2.4f, 0.12f, 0.4f), 8f, new Color(0.55f, 0.35f, 0.15f), "Plank");
                break;
            case "BOMB":
                {
                    var go = Make(PrimitiveType.Sphere, p, Vector3.one * 0.5f, 5f, Color.black, "Bomb");
                    go.AddComponent<Bomb>();
                    break;
                }
            case "TIRE":
                {
                    var go = Make(PrimitiveType.Cylinder, p, new Vector3(1f, 0.15f, 1f), 10f, new Color(0.1f, 0.1f, 0.1f), "Tire");
                    go.transform.rotation = Quaternion.Euler(0, 0, 90);
                    UseMeshCollider(go);
                    break;
                }
            case "BALLOON":
                {
                    var go = Make(PrimitiveType.Sphere, p, Vector3.one * 0.7f, 0.2f, new Color(0.9f, 0.1f, 0.15f), "Balloon");
                    go.AddComponent<Balloon>();
                    break;
                }
            case "WMELON":
                Make(PrimitiveType.Sphere, p, Vector3.one * 0.8f, 20f, new Color(0.2f, 0.6f, 0.2f), "Watermelon");
                break;
        }
    }
}

// Бомба: через пару секунд взрывается и разносит мелонов
public class Bomb : MonoBehaviour
{
    public float fuse = 2f;
    public float radius = 6f;
    public float power = 100f;

    void Start() { Invoke(nameof(Explode), fuse); }

    void Explode()
    {
        Vector3 pos = transform.position;
        foreach (var c in Physics.OverlapSphere(pos, radius))
        {
            var rb = c.attachedRigidbody;
            if (rb != null) rb.AddExplosionForce(power, pos, radius, 0.8f, ForceMode.Impulse);
            var sc = c.GetComponentInParent<StandController>();
            if (sc != null) sc.Limp(3f);
        }
        var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(flash.GetComponent<Collider>());
        flash.transform.position = pos;
        flash.GetComponent<Renderer>().material.color = new Color(1f, 0.8f, 0.2f);
        flash.AddComponent<FlashFx>();
        Destroy(gameObject);
    }
}

// Вспышка взрыва: быстро растёт и исчезает
public class FlashFx : MonoBehaviour
{
    float t;
    void Update()
    {
        t += Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.Lerp(0.5f, 7f, t / 0.25f);
        if (t > 0.25f) Destroy(gameObject);
    }
}

// Воздушный шарик: летит вверх
public class Balloon : MonoBehaviour
{
    Rigidbody rb;
    void Start() { rb = GetComponent<Rigidbody>(); rb.linearDamping = 1.5f; }
    void FixedUpdate()
    {
        rb.AddForce(Vector3.up * rb.mass * 9.81f * 1.6f);
        if (transform.position.y > 40f) Destroy(gameObject);
    }
}
