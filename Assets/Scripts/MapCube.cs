using UnityEngine;

// Большой куб снизу = карта/пол. Создаётся автоматически при старте.
// Свою текстуру карты можно закинуть в поле Texture.
public class MapCube : MonoBehaviour
{
    public Vector3 size = new Vector3(60f, 1f, 60f);
    public Color color = new Color(0.55f, 0.6f, 0.55f);
    public Texture2D texture;
    public float tileSize = 2f; // сколько метров занимает одна плитка текстуры

    void Awake()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "MapCube";
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(0f, -size.y / 2f, 0f); // верхняя грань на высоте 0
        go.transform.localScale = size;

        var mat = go.GetComponent<Renderer>().material;
        mat.color = color;
        if (texture != null)
        {
            texture.wrapMode = TextureWrapMode.Repeat;
            mat.mainTexture = texture;
            mat.color = Color.white;
            mat.mainTextureScale = new Vector2(size.x / tileSize, size.z / tileSize);
        }
    }
}
