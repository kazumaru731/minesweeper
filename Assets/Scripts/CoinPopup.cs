using UnityEngine;
using TMPro;
using System.Collections;

public class CoinPopup : MonoBehaviour
{
    public static CoinPopup Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void ShowCoinGain(Vector3 worldPosition, int amount)
    {
        StartCoroutine(ShowCoinGainCoroutine(worldPosition, amount));
    }
    
    IEnumerator ShowCoinGainCoroutine(Vector3 worldPosition, int amount)
    {
        // ポップアップオブジェクト作成
        GameObject popupObj = new GameObject("CoinPopup");
        popupObj.transform.position = worldPosition + Vector3.up * 1.5f;
        
        // コインオブジェクト作成（3D）
        GameObject coinObj = CreateCoinObject();
        coinObj.transform.SetParent(popupObj.transform, false);
        coinObj.transform.localPosition = new Vector3(-0.3f, 0, 0);
        coinObj.transform.localScale = Vector3.one * 0.4f;
        
        // 獲得数テキスト作成（3D TextMesh）
        GameObject textObj = new GameObject("AmountText");
        textObj.transform.SetParent(popupObj.transform, false);
        textObj.transform.localPosition = new Vector3(0.3f, 0, 0);
        textObj.transform.localRotation = Quaternion.identity;
        
        TextMesh textMesh = textObj.AddComponent<TextMesh>();
        textMesh.text = $"+{amount}";
        textMesh.fontSize = 50;
        textMesh.fontStyle = FontStyle.Bold;
        textMesh.color = new Color(1f, 0.9f, 0.2f); // 明るい黄色
        textMesh.anchor = TextAnchor.MiddleLeft;
        textMesh.characterSize = 0.1f;
        
        // テキストにアウトラインを追加（より見やすく）
        MeshRenderer textRenderer = textObj.GetComponent<MeshRenderer>();
        if (textRenderer != null)
        {
            textRenderer.material.shader = Shader.Find("GUI/Text Shader");
        }
        
        // アニメーション
        float duration = 0.8f; // 1.5秒から0.8秒に短縮
        float elapsed = 0f;
        Vector3 startPos = popupObj.transform.position;
        Vector3 startScale = popupObj.transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // 上に移動しながら少し大きくなる
            popupObj.transform.position = startPos + Vector3.up * (t * 2f);
            popupObj.transform.localScale = startScale * (1f + t * 0.3f);
            
            // コインを回転
            coinObj.transform.Rotate(Vector3.up, 360f * Time.deltaTime * 2f);
            
            // カメラの方を向く
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                Vector3 directionToCamera = mainCamera.transform.position - popupObj.transform.position;
                directionToCamera.y = 0; // Y軸は固定
                if (directionToCamera != Vector3.zero)
                {
                    popupObj.transform.rotation = Quaternion.LookRotation(-directionToCamera);
                }
            }
            
            // フェードアウト
            float alpha = 1f - t;
            
            // コインのマテリアルを更新
            MeshRenderer coinRenderer = coinObj.GetComponent<MeshRenderer>();
            if (coinRenderer != null && coinRenderer.material != null)
            {
                Color coinColor = coinRenderer.material.color;
                coinColor.a = alpha;
                coinRenderer.material.color = coinColor;
            }
            
            // テキストのアルファを更新
            Color textColor = textMesh.color;
            textColor.a = alpha;
            textMesh.color = textColor;
            
            yield return null;
        }
        
        Destroy(popupObj);
    }
    
    GameObject CreateCoinObject()
    {
        GameObject coin = new GameObject("Coin3D");
        
        // コインの形状作成（円柱を薄く）
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.SetParent(coin.transform, false);
        cylinder.transform.localScale = new Vector3(1f, 0.1f, 1f); // 薄い円柱
        cylinder.transform.localRotation = Quaternion.Euler(0, 0, 0);
        
        // マテリアル作成（ゴールド）
        MeshRenderer renderer = cylinder.GetComponent<MeshRenderer>();
        Material coinMaterial = new Material(Shader.Find("Standard"));
        
        // メタリックなゴールド
        coinMaterial.color = new Color(1f, 0.84f, 0.0f); // ゴールド
        coinMaterial.SetFloat("_Metallic", 0.8f);
        coinMaterial.SetFloat("_Glossiness", 0.9f);
        
        // 透明度対応
        coinMaterial.SetFloat("_Mode", 3); // Transparent mode
        coinMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        coinMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        coinMaterial.SetInt("_ZWrite", 0);
        coinMaterial.DisableKeyword("_ALPHATEST_ON");
        coinMaterial.EnableKeyword("_ALPHABLEND_ON");
        coinMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        coinMaterial.renderQueue = 3000;
        
        renderer.material = coinMaterial;
        
        // コリジョンを削除（不要）
        Collider collider = cylinder.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
        
        // 縁を追加（オプション）
        GameObject edge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        edge.transform.SetParent(coin.transform, false);
        edge.transform.localScale = new Vector3(1.05f, 0.12f, 1.05f);
        edge.transform.localRotation = Quaternion.Euler(0, 0, 0);
        
        MeshRenderer edgeRenderer = edge.GetComponent<MeshRenderer>();
        Material edgeMaterial = new Material(Shader.Find("Standard"));
        edgeMaterial.color = new Color(0.8f, 0.6f, 0.0f); // 濃いゴールド
        edgeMaterial.SetFloat("_Metallic", 0.9f);
        edgeMaterial.SetFloat("_Glossiness", 0.95f);
        
        // 透明度対応
        edgeMaterial.SetFloat("_Mode", 3);
        edgeMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        edgeMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        edgeMaterial.SetInt("_ZWrite", 0);
        edgeMaterial.DisableKeyword("_ALPHATEST_ON");
        edgeMaterial.EnableKeyword("_ALPHABLEND_ON");
        edgeMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        edgeMaterial.renderQueue = 3000;
        
        edgeRenderer.material = edgeMaterial;
        
        Collider edgeCollider = edge.GetComponent<Collider>();
        if (edgeCollider != null)
        {
            Destroy(edgeCollider);
        }
        
        return coin;
    }
}
