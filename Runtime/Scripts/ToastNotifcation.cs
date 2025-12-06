using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace CleverTap.ToastNotification
{

    public class ToastNotification : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text messageText;
        [SerializeField] private RectTransform rectTransform;

        private Coroutine displayCoroutine;
        private float duration = 2f;
        private float slideInDuration = 0.3f;
        private float fadeOutDuration = 0.3f;

        public bool IsActive { get; private set; }

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();
        }

        public void Show(string message, float displayDuration = 2f)
        {
            if (IsActive)
            {
                Debug.LogWarning("Toast is already active");
                return;
            }

            duration = displayDuration;
            messageText.text = message;

            if (displayCoroutine != null)
                StopCoroutine(displayCoroutine);

            displayCoroutine = StartCoroutine(DisplayToastRoutine());
        }

        private IEnumerator DisplayToastRoutine()
        {
            IsActive = true;

            canvasGroup.alpha = 1f;
            Vector2 targetPos = rectTransform.anchoredPosition;
            Vector2 startPos = new Vector2(Screen.width, targetPos.y);
            rectTransform.anchoredPosition = startPos;

            float elapsed = 0f;
            while (elapsed < slideInDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / slideInDuration;
                float eased = EaseOut(t);
                rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, eased);
                yield return null;
            }

            rectTransform.anchoredPosition = targetPos;

            yield return new WaitForSeconds(duration);

            elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeOutDuration;
                canvasGroup.alpha = 1f - t;
                yield return null;
            }

            canvasGroup.alpha = 0f;
            IsActive = false;

            Destroy(gameObject);
        }

        public void Hide()
        {
            if (displayCoroutine != null)
                StopCoroutine(displayCoroutine);

            IsActive = false;
            Destroy(gameObject);
        }

        private float EaseOut(float t)
        {
            return 1f - Mathf.Pow(1f - t, 3f);
        }
    }
}