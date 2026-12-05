using System.Collections.Generic;
using UnityEngine;

// Заставляет мелона стоять: поддерживает таз на нужной высоте и держит части тела вертикально.
// После сильного удара мелон на пару секунд "обмякает", потом встаёт снова.
// Если сломался хоть один сустав, мелон больше не встаёт.
public class StandController : MonoBehaviour
{
    public float hoverHeight = 0.9f;      // высота таза над землёй
    public float hoverSpring = 40f;
    public float hoverDamping = 8f;
    public float maxLift = 30f;
    public float uprightStrength = 60f;   // сила выпрямления
    public float uprightDamping = 8f;
    public float impactLimit = 8f;        // скорость удара, после которой мелон обмякает
    public float limpTime = 2.5f;

    Rigidbody pelvis;
    List<Rigidbody> parts = new List<Rigidbody>();
    float totalMass;
    float limpUntil;
    bool disabled;

    public void Init(Rigidbody pelvisBody, List<Rigidbody> allParts, float mass)
    {
        pelvis = pelvisBody;
        parts = allParts;
        totalMass = mass;
        foreach (var rb in parts)
            rb.gameObject.AddComponent<ImpactSensor>().owner = this;
    }

    public void Limp(float seconds) { limpUntil = Mathf.Max(limpUntil, Time.time + seconds); }
    public void Disable() { disabled = true; }

    void FixedUpdate()
    {
        if (disabled || pelvis == null || Time.time < limpUntil) return;

        float height;
        if (!GroundHeight(out height) || height > hoverHeight + 0.8f) return; // в воздухе не работает

        float accel = hoverSpring * (hoverHeight - height) - hoverDamping * pelvis.linearVelocity.y;
        accel = Mathf.Clamp(accel + 9.81f, 0f, maxLift);
        pelvis.AddForce(Vector3.up * accel * totalMass, ForceMode.Force);

        foreach (var rb in parts)
        {
            Vector3 axis = Vector3.Cross(rb.transform.up, Vector3.up);
            rb.AddTorque(axis * uprightStrength - rb.angularVelocity * uprightDamping, ForceMode.Acceleration);
        }
    }

    bool GroundHeight(out float h)
    {
        h = 0f;
        var hits = Physics.RaycastAll(pelvis.position, Vector3.down, 3f);
        float best = float.MaxValue;
        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;
            if (hit.distance < best) best = hit.distance;
        }
        if (best == float.MaxValue) return false;
        h = best;
        return true;
    }
}

// Следит за ударами по частям тела
public class ImpactSensor : MonoBehaviour
{
    public StandController owner;

    void OnCollisionEnter(Collision c)
    {
        if (owner == null) return;
        if (c.transform.IsChildOf(owner.transform)) return;
        if (c.relativeVelocity.magnitude > owner.impactLimit) owner.Limp(owner.limpTime);
    }
}
