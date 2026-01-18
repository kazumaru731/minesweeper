// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class WalkingAnimation : MonoBehaviour
{
    [Header("Walking Animation")]
    public bool isWalking = false;
    public float stepHeight = 0.15f;
    public float stepSpeed = 8f;

    private Transform leftFoot;
    private Transform rightFoot;
    private float walkCycle = 0f;
    private bool feetCreated = false;

    void Start()
    {
        Debug.Log($"<color=cyan>===== WalkingAnimation Start on {gameObject.name} =====</color>");
        Invoke("CreateFeet", 0.1f);
    }

    void CreateFeet()
    {
        if (feetCreated)
        {
            Debug.Log($"<color=orange>Feet already created for {gameObject.name}</color>");
            return;
        }

        Debug.Log($"<color=yellow>Creating feet for {gameObject.name}</color>");

        Transform existingLeft = transform.Find("LeftFoot");
        Transform existingRight = transform.Find("RightFoot");
        if (existingLeft != null) Destroy(existingLeft.gameObject);
        if (existingRight != null) Destroy(existingRight.gameObject);

        Renderer parentRenderer = GetComponent<Renderer>();
        Vector3 parentSize = Vector3.one;
        if (parentRenderer != null)
        {
            parentSize = parentRenderer.bounds.size;
            Debug.Log($"<color=cyan>Parent size: {parentSize}</color>");
        }

        // Use fixed size with minimum values to ensure visibility
        float footWidth = Mathf.Max(0.15f, parentSize.x * 0.3f);
        float footHeight = Mathf.Max(0.2f, parentSize.y * 0.4f);
        float footSpacing = Mathf.Max(0.2f, parentSize.x * 0.35f);
        float footYPos = -Mathf.Max(0.3f, parentSize.y * 0.4f);

        Debug.Log($"<color=cyan>Foot dimensions - Width: {footWidth}, Height: {footHeight}, Spacing: {footSpacing}, Y: {footYPos}</color>");

        GameObject leftFootObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        leftFootObj.name = "LeftFoot";
        leftFootObj.transform.SetParent(transform);
        leftFootObj.transform.localPosition = new Vector3(-footSpacing, footYPos, 0);
        leftFootObj.transform.localScale = new Vector3(footWidth, footHeight, footWidth);
        leftFootObj.transform.localRotation = Quaternion.Euler(90, 0, 0);
        leftFootObj.layer = gameObject.layer;
        leftFoot = leftFootObj.transform;

        GameObject rightFootObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        rightFootObj.name = "RightFoot";
        rightFootObj.transform.SetParent(transform);
        rightFootObj.transform.localPosition = new Vector3(footSpacing, footYPos, 0);
        rightFootObj.transform.localScale = new Vector3(footWidth, footHeight, footWidth);
        rightFootObj.transform.localRotation = Quaternion.Euler(90, 0, 0);
        rightFootObj.layer = gameObject.layer;
        rightFoot = rightFootObj.transform;

        if (parentRenderer != null)
        {
            Material footMaterial = new Material(parentRenderer.material);
            leftFootObj.GetComponent<Renderer>().material = footMaterial;
            rightFootObj.GetComponent<Renderer>().material = footMaterial;
        }

        Destroy(leftFootObj.GetComponent<Collider>());
        Destroy(rightFootObj.GetComponent<Collider>());

        feetCreated = true;
        Debug.Log($"<color=green>===== Feet created for {gameObject.name} =====</color>");
    }

    void Update()
    {
        if (!feetCreated || leftFoot == null || rightFoot == null)
        {
            return;
        }

        if (isWalking)
        {
            walkCycle += Time.deltaTime * stepSpeed;

            float leftVertical = Mathf.Max(0, Mathf.Sin(walkCycle)) * stepHeight;
            float leftForward = Mathf.Sin(walkCycle) * stepHeight * 0.8f;

            Renderer parentRenderer = GetComponent<Renderer>();
            float baseYPos = parentRenderer != null ? -parentRenderer.bounds.size.y * 0.4f : -0.4f;

            Vector3 leftPos = leftFoot.localPosition;
            leftPos.y = baseYPos + leftVertical;
            leftPos.z = leftForward;
            leftFoot.localPosition = leftPos;

            float rightVertical = Mathf.Max(0, Mathf.Sin(walkCycle + Mathf.PI)) * stepHeight;
            float rightForward = Mathf.Sin(walkCycle + Mathf.PI) * stepHeight * 0.8f;

            Vector3 rightPos = rightFoot.localPosition;
            rightPos.y = baseYPos + rightVertical;
            rightPos.z = rightForward;
            rightFoot.localPosition = rightPos;
        }
        else
        {
            walkCycle = 0f;

            Renderer parentRenderer = GetComponent<Renderer>();
            float baseYPos = parentRenderer != null ? -parentRenderer.bounds.size.y * 0.4f : -0.4f;

            Vector3 leftPos = leftFoot.localPosition;
            leftPos.y = Mathf.Lerp(leftPos.y, baseYPos, Time.deltaTime * 10f);
            leftPos.z = Mathf.Lerp(leftPos.z, 0f, Time.deltaTime * 10f);
            leftFoot.localPosition = leftPos;

            Vector3 rightPos = rightFoot.localPosition;
            rightPos.y = Mathf.Lerp(rightPos.y, baseYPos, Time.deltaTime * 10f);
            rightPos.z = Mathf.Lerp(rightPos.z, 0f, Time.deltaTime * 10f);
            rightFoot.localPosition = rightPos;
        }
    }

    public void StartWalking()
    {
        isWalking = true;
        Debug.Log($"<color=green>===== {gameObject.name} StartWalking() =====</color>");
    }

    public void StopWalking()
    {
        isWalking = false;
        Debug.Log($"<color=yellow>===== {gameObject.name} StopWalking() =====</color>");
    }

    void OnDestroy()
    {
        if (leftFoot != null) Destroy(leftFoot.gameObject);
        if (rightFoot != null) Destroy(rightFoot.gameObject);
    }
}