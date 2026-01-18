using UnityEngine;
using UnityEditor;

public class CreateItemPrefabs
{
    [MenuItem("Tools/Create Torch Prefab")]
    public static void CreateTorch()
    {
        // たいまつの基本オブジェクト
        GameObject torch = new GameObject("TorchPrefab");
        
        // 見た目用のシリンダー（たいまつの本体）
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "TorchBody";
        body.transform.SetParent(torch.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
        
        // マテリアルの設定（茶色）
        Material bodyMat = new Material(Shader.Find("Standard"));
        bodyMat.color = new Color(0.4f, 0.2f, 0.1f);
        body.GetComponent<Renderer>().material = bodyMat;
        
        // 炎の部分（球体）
        GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flame.name = "Flame";
        flame.transform.SetParent(torch.transform);
        flame.transform.localPosition = new Vector3(0, 0.4f, 0);
        flame.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        
        // マテリアルの設定（オレンジ）
        Material flameMat = new Material(Shader.Find("Standard"));
        flameMat.color = new Color(1f, 0.5f, 0f);
        flameMat.SetFloat("_Mode", 3); // Transparent
        flameMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        flameMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        flameMat.SetInt("_ZWrite", 0);
        flameMat.DisableKeyword("_ALPHATEST_ON");
        flameMat.DisableKeyword("_ALPHABLEND_ON");
        flameMat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        flameMat.renderQueue = 3000;
        flameMat.SetColor("_EmissionColor", new Color(1f, 0.5f, 0f) * 2f);
        flameMat.EnableKeyword("_EMISSION");
        flame.GetComponent<Renderer>().material = flameMat;
        
        // Colliderを削除（物理的接触なし）
        Object.DestroyImmediate(body.GetComponent<Collider>());
        Object.DestroyImmediate(flame.GetComponent<Collider>());
        
        // Torchスクリプトを追加
        torch.AddComponent<Torch>();
        
        // Prefabとして保存
        string path = "Assets/Prefab/TorchPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(torch, path);
        
        Debug.Log($"<color=green>Torch Prefab created at {path}</color>");
        
        // 作成したオブジェクトを削除
        Object.DestroyImmediate(torch);
        
        AssetDatabase.Refresh();
    }
    
    [MenuItem("Tools/Create Ladder Prefab")]
    public static void CreateLadder()
    {
        // はしごの基本オブジェクト
        GameObject ladder = new GameObject("LadderPrefab");
        
        // はしごの左側の棒
        GameObject leftPole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        leftPole.name = "LeftPole";
        leftPole.transform.SetParent(ladder.transform);
        leftPole.transform.localPosition = new Vector3(-0.3f, 0, 0);
        leftPole.transform.localRotation = Quaternion.Euler(90, 0, 0);
        leftPole.transform.localScale = new Vector3(0.05f, 0.5f, 0.05f);
        
        // はしごの右側の棒
        GameObject rightPole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rightPole.name = "RightPole";
        rightPole.transform.SetParent(ladder.transform);
        rightPole.transform.localPosition = new Vector3(0.3f, 0, 0);
        rightPole.transform.localRotation = Quaternion.Euler(90, 0, 0);
        rightPole.transform.localScale = new Vector3(0.05f, 0.5f, 0.05f);
        
        // はしごの段（3つ）
        for (int i = 0; i < 3; i++)
        {
            GameObject rung = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rung.name = $"Rung{i}";
            rung.transform.SetParent(ladder.transform);
            rung.transform.localPosition = new Vector3(0, 0.05f, -0.3f + i * 0.3f);
            rung.transform.localScale = new Vector3(0.6f, 0.05f, 0.05f);
            
            // マテリアルの設定（茶色）
            Material rungMat = new Material(Shader.Find("Standard"));
            rungMat.color = new Color(0.5f, 0.3f, 0.1f);
            rung.GetComponent<Renderer>().material = rungMat;
            
            // Colliderを削除
            Object.DestroyImmediate(rung.GetComponent<Collider>());
        }
        
        // 棒のマテリアル
        Material poleMat = new Material(Shader.Find("Standard"));
        poleMat.color = new Color(0.4f, 0.2f, 0.1f);
        leftPole.GetComponent<Renderer>().material = poleMat;
        rightPole.GetComponent<Renderer>().material = poleMat;
        
        // Colliderを削除
        Object.DestroyImmediate(leftPole.GetComponent<Collider>());
        Object.DestroyImmediate(rightPole.GetComponent<Collider>());
        
        // Ladderスクリプトを追加
        ladder.AddComponent<Ladder>();
        
        // Prefabとして保存
        string path = "Assets/Prefab/LadderPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(ladder, path);
        
        Debug.Log($"<color=green>Ladder Prefab created at {path}</color>");
        
        // 作成したオブジェクトを削除
        Object.DestroyImmediate(ladder);
        
        AssetDatabase.Refresh();
    }
}
