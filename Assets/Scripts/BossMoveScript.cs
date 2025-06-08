using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class SmoothImageMover : MonoBehaviour
{
    [Header("Настройки перемещения")]
    [SerializeField] private Image imageToMove;
    [SerializeField] private Button moveButton;
    [SerializeField] private float moveDistance = 100f;
    [SerializeField] private float moveDuration = 1f;

    [Header("Текстуры атаки")]
    [SerializeField] private List<GameObject> attackEffects = new List<GameObject>();
    [SerializeField][Range(0, 6)] private int selectedEffectIndex = 0;

    private Vector2 originalPosition;
    private bool isMoving = false;

    private void Start()
    {
        originalPosition = imageToMove.rectTransform.anchoredPosition;

        foreach (var effect in attackEffects)
        {
            if (effect != null)
                effect.SetActive(false);
        }

        moveButton.onClick.AddListener(() =>
        {
            if (!isMoving)
                StartCoroutine(AttackSequence());
        });
    }

    private IEnumerator AttackSequence()
    {
        isMoving = true;

        // 1. Движение вперёд
        yield return MoveImage(Vector2.left * moveDistance);

        // 2. Атака
        yield return ShowSelectedAttackEffect();

        // 3. Движение назад
        yield return MoveImage(Vector2.right * moveDistance);

        isMoving = false;
    }

    private IEnumerator MoveImage(Vector2 offset)
    {
        Vector2 startPos = imageToMove.rectTransform.anchoredPosition;
        Vector2 targetPos = startPos + offset;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            imageToMove.rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        imageToMove.rectTransform.anchoredPosition = targetPos;
    }

    private IEnumerator ShowSelectedAttackEffect()
    {
        if (selectedEffectIndex >= 0 && selectedEffectIndex < attackEffects.Count)
        {
            GameObject selectedEffect = attackEffects[selectedEffectIndex];

            if (selectedEffect != null)
            {
                selectedEffect.SetActive(true);
                yield return new WaitForSeconds(1f);
                selectedEffect.SetActive(false);
            }
        }
    }

    public void ResetPosition()
    {
        isMoving = false;
        imageToMove.rectTransform.anchoredPosition = originalPosition;

        foreach (var effect in attackEffects)
        {
            if (effect != null)
                effect.SetActive(false);
        }
    }
}
