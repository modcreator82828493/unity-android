using System.Collections.Generic;
using UnityEngine;

// Фон в квадратном стиле: голубое небо, далёкие блочные горы, плывущие облака и солнце.
public class BackgroundScenery : MonoBehaviour
{
    public Color skyColor = new Color(0.45f, 0.72f, 0.98f);
    public int cloudCount = 14;
    public float cloudSpeed = 0.6f;

    readonly List<Transform> clouds = new List<Transform>();

    void Start()
    {
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = skyColor;
        }
        var rnd = new System.Random(5);
        BuildHills(rnd);
        BuildClouds(rnd);
        Block(transform, new Vector3(35f, 24f, 60f), new Vector3(7f, 7f, 1f), new Color(1f, 0.93f, 0.45f)); // солнце
    }

    void Update()
    {
        foreach (var c in clouds)
        {
            c.position += Vector3.right * cloudSpeed * Time.deltaTime;
            if (c.position.x > 90f) c.position = new Vector3(-90f, c.position.y, c.position.z);
        }
    }

    static float R(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

    GameObject Block(Transform parent, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());           // фон не мешает физике
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        return go;
    }

    void BuildHills(System.Random r)
    {
        var root = new GameObject("Hills").transform;
        root.SetParent(transform, false);
        // дальние сине-серые горы и ближние зелёные холмы
        for (int layer = 0; layer < 2; layer++)
        {
            float z = layer == 0 ? 75f : 45f;
            float maxH = layer == 0 ? 26f : 10f;
            for (float x = -110f; x <= 110f; x += 7f)
            {
                float h = R(r, 3f, maxH);
                Color c = layer == 0
                    ? Color.Lerp(new Color(0.45f, 0.55f, 0.7f), new Color(0.6f, 0.68f, 0.8f), (float)r.NextDouble())
                    : Color.Lerp(new Color(0.3f, 0.6f, 0.28f), new Color(0.4f, 0.72f, 0.35f), (float)r.NextDouble());
                Block(root, new Vector3(x + R(r, -1f, 1f), h / 2f - 0.5f, z + R(r, -3f, 3f)), new Vector3(8f, h, 8f), c);
            }
        }
    }

    void BuildClouds(System.Random r)
    {
        for (int i = 0; i < cloudCount; i++)
        {
            var cloud = new GameObject("Cloud").transform;
            cloud.SetParent(transform, false);
            cloud.position = new Vector3(R(r, -90f, 90f), R(r, 14f, 28f), R(r, 30f, 65f));
            int blocks = r.Next(3, 6);
            for (int b = 0; b < blocks; b++)
            {
                Block(cloud, new Vector3(b * 3f - blocks * 1.5f, R(r, -0.5f, 0.8f), R(r, -1f, 1f)),
                      new Vector3(R(r, 3f, 5f), R(r, 1.5f, 2.5f), R(r, 2f, 3.5f)), Color.white);
            }
            clouds.Add(cloud);
        }
    }
}
