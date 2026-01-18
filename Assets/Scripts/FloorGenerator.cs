using UnityEngine;

public class FloorGenerator : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public Material floorMaterial;
    
    void Start()
    {
        GenerateFloor();
    }
    
    public void GenerateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = new Vector3((width - 1) / 2f, -0.01f, (height - 1) / 2f);
        floor.transform.localScale = new Vector3(width / 10f, 1, height / 10f);
        
        if (floorMaterial != null)
        {
            floor.GetComponent<Renderer>().material = floorMaterial;
        }
        else
        {
            Material defaultMaterial = new Material(Shader.Find("Standard"));
            defaultMaterial.color = new Color(0.85f, 0.85f, 0.85f);
            
            Texture2D tileTexture = CreateTileTexture();
            defaultMaterial.mainTexture = tileTexture;
            defaultMaterial.mainTextureScale = new Vector2(width, height);
            
            floor.GetComponent<Renderer>().material = defaultMaterial;
        }
    }
    
    Texture2D CreateTileTexture()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (x == 0 || y == 0 || x == size - 1 || y == size - 1)
                {
                    texture.SetPixel(x, y, new Color(0.6f, 0.6f, 0.6f));
                }
                else
                {
                    texture.SetPixel(x, y, new Color(0.9f, 0.9f, 0.9f));
                }
            }
        }
        
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return texture;
    }
}
