using UnityEngine;
using UnityEngine.InputSystem;

public class KeyBindingManager : MonoBehaviour
{
    public static KeyBindingManager Instance { get; private set; }
    
    [Header("Movement Keys")]
    public Key moveUpKey = Key.W;
    public Key moveDownKey = Key.S;
    public Key moveLeftKey = Key.A;
    public Key moveRightKey = Key.D;
    
    [Header("Action Keys")]
    public Key digKey = Key.Space;
    public Key attackKey = Key.E;
    public Key useItemKey = Key.Q;
    public Key cancelKey = Key.Escape;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadKeyBindings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void SaveKeyBindings()
    {
        PlayerPrefs.SetInt("MoveUpKey", (int)moveUpKey);
        PlayerPrefs.SetInt("MoveDownKey", (int)moveDownKey);
        PlayerPrefs.SetInt("MoveLeftKey", (int)moveLeftKey);
        PlayerPrefs.SetInt("MoveRightKey", (int)moveRightKey);
        PlayerPrefs.SetInt("DigKey", (int)digKey);
        PlayerPrefs.SetInt("AttackKey", (int)attackKey);
        PlayerPrefs.SetInt("UseItemKey", (int)useItemKey);
        PlayerPrefs.SetInt("CancelKey", (int)cancelKey);
        PlayerPrefs.Save();
        Debug.Log("キー設定を保存しました");
    }
    
    public void LoadKeyBindings()
    {
        if (PlayerPrefs.HasKey("MoveUpKey"))
        {
            moveUpKey = (Key)PlayerPrefs.GetInt("MoveUpKey");
            moveDownKey = (Key)PlayerPrefs.GetInt("MoveDownKey");
            moveLeftKey = (Key)PlayerPrefs.GetInt("MoveLeftKey");
            moveRightKey = (Key)PlayerPrefs.GetInt("MoveRightKey");
            digKey = (Key)PlayerPrefs.GetInt("DigKey");
            attackKey = (Key)PlayerPrefs.GetInt("AttackKey");
            useItemKey = (Key)PlayerPrefs.GetInt("UseItemKey");
            cancelKey = (Key)PlayerPrefs.GetInt("CancelKey");
            Debug.Log("キー設定を読み込みました");
        }
    }
    
    public void ResetToDefault()
    {
        moveUpKey = Key.W;
        moveDownKey = Key.S;
        moveLeftKey = Key.A;
        moveRightKey = Key.D;
        digKey = Key.Space;
        attackKey = Key.E;
        useItemKey = Key.Q;
        cancelKey = Key.Escape;
        SaveKeyBindings();
        Debug.Log("キー設定をデフォルトに戻しました");
    }
    
    public bool IsKeyPressed(Key key)
    {
        return Keyboard.current[key].wasPressedThisFrame;
    }
}
