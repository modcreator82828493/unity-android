using System.Collections.Generic;
using UnityEngine;

// Вешай на пустой объект. При старте собирает ragdoll-человечка из примитивов.
public class RagdollBuilder : MonoBehaviour
{
    public Color skinColor = new Color(1f, 0.75f, 0.35f);
    public Texture2D skinTexture; // текстура тела (руки, ноги, торс)
    public Texture2D headTexture; // текстура головы (необязательно)
    public bool autoEyes = true;  // глаза из шариков на голове
    public float totalMass = 70f;
    public float jointStiffness = 0f; // 0 = полностью "тряпичный"
    public bool standing = true;      // мелон стоит на ногах
    public bool breakable = true;     // распадаться на куски от сильного удара
    public float breakForce = 6000f;  // меньше = ломается легче
    public float breakTorque = 6000f;

    readonly List<Collider> cols = new List<Collider>();

    void Start()
    {
        Build();
    }

    public void Build()
    {
        Vector3 o = transform.position;

        Rigidbody pelvis = Box("Pelvis", o + new Vector3(0, 1.0f, 0), new Vector3(0.34f, 0.2f, 0.2f), null, 0.2f);
        Rigidbody torso  = Box("Torso",  o + new Vector3(0, 1.32f, 0), new Vector3(0.38f, 0.45f, 0.22f), pelvis, 0.35f, new Vector3(0, -0.5f, 0), -20, 20, 30, 15);
        Rigidbody head   = Ball("Head",  o + new Vector3(0, 1.69f, 0), 0.28f, torso, 0.08f, new Vector3(0, -0.5f, 0));
        if (autoEyes) AddEyes(head.transform);

        for (int s = -1; s <= 1; s += 2) // -1 левая, 1 правая
        {
            string side = s < 0 ? "L" : "R";
            Rigidbody uArm = Limb("UpperArm_" + side, o + new Vector3(0.27f * s, 1.52f, 0), 0.3f, 0.055f, torso, 0.04f, -70, 70, 80, 40);
            Rigidbody fArm = Limb("ForeArm_" + side, o + new Vector3(0.27f * s, 1.22f, 0), 0.3f, 0.05f, uArm, 0.03f, -5, 90, 5, 5);
            Rigidbody uLeg = Limb("Thigh_" + side, o + new Vector3(0.1f * s, 0.95f, 0), 0.42f, 0.075f, pelvis, 0.1f, -60, 60, 70, 20);
            Rigidbody lLeg = Limb("Shin_" + side, o + new Vector3(0.1f * s, 0.53f, 0), 0.42f, 0.065f, uLeg, 0.06f, -100, 5, 5, 5);
        }

        // Части одного человечка не сталкиваются друг с другом (стабильнее)
        for (int i = 0; i < cols.Count; i++)
            for (int j = i + 1; j < cols.Count; j++)
                Physics.IgnoreCollision(cols[i], cols[j]);

        // Распределяем массу
        float sum = 0;
        foreach (var rb in GetComponentsInChildren<Rigidbody>()) sum += rb.mass;
        foreach (var rb in GetComponentsInChildren<Rigidbody>()) rb.mass = rb.mass / sum * totalMass;

        if (standing)
        {
            var sc = gameObject.AddComponent<StandController>();
            sc.Init(transform.Find("Pelvis").GetComponent<Rigidbody>(),
                    new List<Rigidbody>(GetComponentsInChildren<Rigidbody>()), totalMass);
        }
    }

    // Глаза смотрят в сторону -Z (на камеру)
    void AddEyes(Transform head)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var eye = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DestroyImmediate(eye.GetComponent<Collider>());
            eye.name = "Eye";
            eye.transform.SetParent(head, false);
            eye.transform.localPosition = new Vector3(0.22f * side, 0.1f, -0.5f);
            eye.transform.localScale = new Vector3(0.26f, 0.26f, 0.08f);
            eye.GetComponent<Renderer>().material.color = Color.white;

            var pupil = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DestroyImmediate(pupil.GetComponent<Collider>());
            pupil.name = "Pupil";
            pupil.transform.SetParent(eye.transform, false);
            pupil.transform.localPosition = new Vector3(0f, 0f, -0.6f);
            pupil.transform.localScale = new Vector3(0.5f, 0.5f, 0.6f);
            pupil.GetComponent<Renderer>().material.color = Color.black;
        }
    }

    // --- Помощники ---

    Rigidbody Box(string n, Vector3 pos, Vector3 size, Rigidbody parent, float mass,
                  Vector3 anchor = default, float twistLow = -20, float twistHigh = 20, float sw1 = 30, float sw2 = 15)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.localScale = size;
        return Finish(go, n, pos, parent, mass, anchor, twistLow, twistHigh, sw1, sw2);
    }

    Rigidbody Ball(string n, Vector3 pos, float d, Rigidbody parent, float mass, Vector3 anchor)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); // квадратная голова
        go.transform.localScale = Vector3.one * d;
        return Finish(go, n, pos, parent, mass, anchor, -40, 40, 40, 30);
    }

    // pos = верх конечности (место сустава); конечность растёт вниз
    Rigidbody Limb(string n, Vector3 top, float length, float radius, Rigidbody parent, float mass,
                   float twistLow, float twistHigh, float sw1, float sw2)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); // квадратные руки и ноги
        go.transform.localScale = new Vector3(radius * 2.2f, length, radius * 2.2f);
        Vector3 center = top + Vector3.down * (length / 2f);
        return Finish(go, n, center, parent, mass, new Vector3(0, 0.5f, 0), twistLow, twistHigh, sw1, sw2);
    }

    Rigidbody Finish(GameObject go, string n, Vector3 pos, Rigidbody parent, float mass,
                     Vector3 anchor, float twistLow, float twistHigh, float sw1, float sw2)
    {
        go.name = n;
        go.transform.SetParent(transform, true);
        go.transform.position = pos;
        var mat = go.GetComponent<Renderer>().material;
        mat.color = skinColor;
        Texture2D tex = (n == "Head" && headTexture != null) ? headTexture : skinTexture;
        if (tex != null) { mat.mainTexture = tex; mat.color = Color.white; }
        cols.Add(go.GetComponent<Collider>());

        var rb = go.AddComponent<Rigidbody>();
        rb.mass = mass;
        rb.angularDamping = 0.4f;
        rb.linearDamping = 0.05f;
        rb.solverIterations = 20;
        rb.solverVelocityIterations = 10;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (parent != null)
        {
            var j = go.AddComponent<CharacterJoint>();
            j.connectedBody = parent;
            j.anchor = anchor;
            j.axis = Vector3.right;
            j.swingAxis = Vector3.forward;
            j.enablePreprocessing = false;
            j.lowTwistLimit  = new SoftJointLimit { limit = twistLow };
            j.highTwistLimit = new SoftJointLimit { limit = twistHigh };
            j.swing1Limit    = new SoftJointLimit { limit = sw1 };
            j.swing2Limit    = new SoftJointLimit { limit = sw2 };
            if (breakable)
            {
                j.breakForce = breakForce;
                j.breakTorque = breakTorque;
                go.AddComponent<JointBreakFx>();
            }
            if (jointStiffness > 0)
            {
                j.twistLimitSpring = new SoftJointLimitSpring { spring = jointStiffness, damper = 5f };
                j.swingLimitSpring = new SoftJointLimitSpring { spring = jointStiffness, damper = 5f };
            }
        }
        return rb;
    }
}
