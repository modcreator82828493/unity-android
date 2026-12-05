using System.Collections.Generic;
using UnityEngine;

// Ставит новых человечков. Кнопки NEW / CLEAR на экране (работают касанием), Space на ПК.
public class RagdollSpawner : MonoBehaviour
{
    public Texture2D skinTexture;
    public Texture2D headTexture;
    public bool spawnOnStart = true;
    public float breakForce = 6000f;  // прочность суставов: меньше = ломается легче
    public float breakTorque = 6000f;
    public float spawnHeight = 1.5f;
    public float spawnRange = 2f;

    readonly List<GameObject> spawned = new List<GameObject>();

    static readonly Rect NewBtn = new Rect(10, 10, 150, 50);
    static readonly Rect ClearBtn = new Rect(170, 10, 150, 50);

    void Start() { if (spawnOnStart) Spawn(); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) Spawn();
    }

    public GameObject Spawn()
    {
        var pos = new Vector3(Random.Range(-spawnRange, spawnRange), spawnHeight, Random.Range(-spawnRange, spawnRange));
        var go = new GameObject("Ragdoll");
        go.transform.position = pos;
        var b = go.AddComponent<RagdollBuilder>();
        b.skinTexture = skinTexture;
        b.headTexture = headTexture;
        b.breakForce = breakForce;
        b.breakTorque = breakTorque;
        spawned.Add(go);
        return go;
    }

    public void Clear()
    {
        foreach (var g in spawned) if (g != null) Destroy(g);
        spawned.Clear();
    }

    static float UiScale() { return Mathf.Max(1f, Screen.height / 540f); }

    // true, если точка экрана (Input.mousePosition) попала на кнопку
    public static bool IsOverUI(Vector2 screenPos)
    {
        float s = UiScale();
        var p = new Vector2(screenPos.x / s, (Screen.height - screenPos.y) / s);
        return NewBtn.Contains(p) || ClearBtn.Contains(p);
    }

    void OnGUI()
    {
        float s = UiScale();
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        if (GUI.Button(NewBtn, "NEW")) Spawn();
        if (GUI.Button(ClearBtn, "CLEAR")) Clear();
    }
}
