using UnityEngine;

// Вешай на камеру. Мышь (и касание на телефоне) хватает и таскает любой Rigidbody.
public class DragObject : MonoBehaviour
{
    public float spring = 60f;
    public float damper = 8f;
    public float maxForce = 400f;

    Camera cam;
    Rigidbody grabbed;
    StandController grabbedStand;
    Vector3 localPoint;
    float dist;

    void Start() { cam = GetComponent<Camera>(); if (cam == null) cam = Camera.main; }

    void Update()
    {
        if (InputCompat.PrimaryDown && ItemSpawner.HandMode && !RagdollSpawner.IsOverUI(InputCompat.PointerPos) && !ItemSpawner.IsOverUI(InputCompat.PointerPos))
        {
            Ray r = cam.ScreenPointToRay(InputCompat.PointerPos);
            if (Physics.Raycast(r, out RaycastHit hit, 100f))
            {
                grabbed = hit.rigidbody;
                if (grabbed != null)
                {
                    localPoint = grabbed.transform.InverseTransformPoint(hit.point);
                    dist = hit.distance;
                    grabbedStand = grabbed.GetComponentInParent<StandController>();
                }
            }
        }
        if (InputCompat.PrimaryUp) grabbed = null;
    }

    void FixedUpdate()
    {
        if (grabbed == null) return;
        if (grabbedStand != null) grabbedStand.Limp(0.6f); // пока держим, мелон обмякает
        Vector3 target = cam.ScreenPointToRay(InputCompat.PointerPos).GetPoint(dist);
        Vector3 grabWorld = grabbed.transform.TransformPoint(localPoint);
        Vector3 f = (target - grabWorld) * spring - grabbed.GetPointVelocity(grabWorld) * damper;
        f = Vector3.ClampMagnitude(f, maxForce);
        grabbed.AddForceAtPosition(f, grabWorld, ForceMode.Acceleration);
    }
}
