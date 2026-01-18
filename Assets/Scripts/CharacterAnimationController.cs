using UnityEngine;
using System.Collections;

public class CharacterAnimationController : MonoBehaviour
{
    [Header("Animation Settings")]
    public float rotationSpeed = 720f;
    public float bounceHeight = 0.3f;
    public float bounceDuration = 0.3f;

    private Vector3 originalScale;
    private float originalY;
    private bool isAnimating = false;
    private WalkingAnimation walkingAnim;

    void Start()
    {
        originalScale = transform.localScale;
        originalY = transform.position.y;
        walkingAnim = GetComponent<WalkingAnimation>();

        Debug.Log($"<color=cyan>===== CharacterAnimationController Start on {gameObject.name} =====</color>");

        if (walkingAnim != null)
        {
            Debug.Log($"<color=green>WalkingAnimation FOUND on {gameObject.name}</color>");
        }
        else
        {
            Debug.LogWarning($"<color=red>WalkingAnimation NOT FOUND on {gameObject.name}!</color>");
            Debug.LogWarning($"<color=red>Please add WalkingAnimation component to {gameObject.name}</color>");
        }
    }

    public void FaceDirection(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            StartCoroutine(RotateTowards(targetRotation));
        }
    }

    IEnumerator RotateTowards(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.rotation, targetRotation) > 1f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.rotation = targetRotation;
    }

    public void PlayAttackAnimation()
    {
        Debug.Log($"<color=red>PlayAttackAnimation called on {gameObject.name}</color>");

        if (isAnimating)
        {
            return;
        }

        StartCoroutine(AttackAnimationCoroutine());
    }

    IEnumerator AttackAnimationCoroutine()
    {
        isAnimating = true;
        Debug.Log($"<color=red>>>> {gameObject.name} Attack animation START</color>");

        Vector3 startPos = transform.position;
        Vector3 dashPos = startPos + transform.forward * 0.3f;

        float elapsed = 0f;
        float dashDuration = 0.15f;

        if (walkingAnim != null)
        {
            Debug.Log($"<color=cyan>Starting walking animation on {gameObject.name}</color>");
            walkingAnim.StartWalking();
        }
        else
        {
            Debug.LogWarning($"<color=orange>walkingAnim is NULL on {gameObject.name}</color>");
        }

        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dashDuration;
            transform.position = Vector3.Lerp(startPos, dashPos, t);
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        elapsed = 0f;
        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dashDuration;
            transform.position = Vector3.Lerp(dashPos, startPos, t);
            yield return null;
        }

        if (walkingAnim != null)
        {
            walkingAnim.StopWalking();
        }

        transform.position = startPos;
        isAnimating = false;

        Debug.Log($"<color=red><<< {gameObject.name} Attack animation END</color>");
    }

    public void PlayMoveAnimation()
    {
        Debug.Log($"<color=green>PlayMoveAnimation called on {gameObject.name}</color>");

        if (isAnimating)
        {
            return;
        }

        StartCoroutine(BounceAnimationCoroutine());
    }

    IEnumerator BounceAnimationCoroutine()
    {
        isAnimating = true;
        Debug.Log($"<color=green>>>> {gameObject.name} Bounce animation START</color>");

        if (walkingAnim != null)
        {
            Debug.Log($"<color=cyan>Starting walking animation on {gameObject.name}</color>");
            walkingAnim.StartWalking();
        }
        else
        {
            Debug.LogWarning($"<color=orange>walkingAnim is NULL on {gameObject.name}</color>");
        }

        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bounceDuration;

            float bounce = Mathf.Sin(t * Mathf.PI) * bounceHeight;
            Vector3 newPos = startPos;
            newPos.y = originalY + bounce;
            transform.position = newPos;

            yield return null;
        }

        Vector3 finalPos = transform.position;
        finalPos.y = originalY;
        transform.position = finalPos;

        if (walkingAnim != null)
        {
            walkingAnim.StopWalking();
        }

        isAnimating = false;

        Debug.Log($"<color=green><<< {gameObject.name} Bounce animation END</color>");
    }

    public void PlayHitAnimation()
    {
        Debug.Log($"<color=magenta>PlayHitAnimation called on {gameObject.name}</color>");

        if (isAnimating)
        {
            return;
        }

        StartCoroutine(HitAnimationCoroutine());
    }

    IEnumerator HitAnimationCoroutine()
    {
        isAnimating = true;
        Debug.Log($"<color=magenta>>>> {gameObject.name} Hit animation START</color>");

        float elapsed = 0f;
        float shrinkDuration = 0.1f;
        Vector3 shrinkScale = originalScale * 0.8f;

        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shrinkDuration;
            transform.localScale = Vector3.Lerp(originalScale, shrinkScale, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shrinkDuration;
            transform.localScale = Vector3.Lerp(shrinkScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
        isAnimating = false;

        Debug.Log($"<color=magenta><<< {gameObject.name} Hit animation END</color>");
    }
}