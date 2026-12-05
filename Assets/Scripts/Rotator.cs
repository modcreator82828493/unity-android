using UnityEngine;

public class Rotator : MonoBehaviour
{
    public Vector3 speed = new Vector3(30f, 60f, 0f);

    void Update()
    {
        transform.Rotate(speed * Time.deltaTime);
        // Тап по экрану меняет цвет куба
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            GetComponent<Renderer>().material.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        }
    }
}
