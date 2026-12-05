using UnityEngine;

// Вешается на каждую часть тела. Когда сустав ломается от удара,
// разлетаются маленькие красные кусочки.
public class JointBreakFx : MonoBehaviour
{
    public int pieces = 6;
    public Color color = new Color(0.8f, 0.1f, 0.1f);

    void OnJointBreak(float breakForce)
    {
        var sc = GetComponentInParent<StandController>();
        if (sc != null) sc.Disable(); // сломанный мелон больше не встаёт
        for (int i = 0; i < pieces; i++)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = "Piece";
            c.transform.position = transform.position + Random.insideUnitSphere * 0.1f;
            c.transform.localScale = Vector3.one * Random.Range(0.03f, 0.07f);
            c.GetComponent<Renderer>().material.color = color;
            var rb = c.AddComponent<Rigidbody>();
            rb.mass = 0.05f;
            rb.linearVelocity = Random.insideUnitSphere * 3f;
            Destroy(c, 3f);
        }
    }
}
