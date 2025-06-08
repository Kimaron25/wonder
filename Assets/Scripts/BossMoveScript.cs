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
    [SerializeField] private List<GameObject> attackEffects = new List<GameObject>(); // Список текстур
    [SerializeField][Range(0, 6)] private int selectedEffectIndex = 0; // Выбор текстуры (0–6)

    private Vector2 originalPosition;
    private bool isMoving = false;
    private float moveProgress = 0f;

    private void Start()
    {
        originalPosition = imageToMove.rectTransform.anchoredPosition;

        // Скрываем все эффекты при старте
        foreach (var effect in attackEffects)
        {
            if (effect != null)
                effect.SetActive(false);
        }

        moveButton.onClick.AddListener(StartMove);
    }

    private void Update()
    {
        if (isMoving)
        {
            moveProgress += Time.deltaTime / moveDuration;

            if (moveProgress >= 1f)
            {
                moveProgress = 1f;
                isMoving = false;
                StartCoroutine(ShowSelectedAttackEffect());
            }

            float newX = originalPosition.x - (moveDistance * moveProgress);
            Vector2 newPosition = new Vector2(newX, originalPosition.y);
            imageToMove.rectTransform.anchoredPosition = newPosition;
        }
    }

    private void StartMove()
    {
        if (!isMoving)
        {
            originalPosition = imageToMove.rectTransform.anchoredPosition;
            isMoving = true;
            moveProgress = 0f;
        }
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
