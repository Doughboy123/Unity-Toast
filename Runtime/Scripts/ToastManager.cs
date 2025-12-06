using UnityEngine;
using UnityEngine.UI;

namespace CleverTap.ToastNotification
{

    public class ToastManager : MonoBehaviour
    {
        private static ToastManager instance;
        public static ToastManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<ToastManager>();

                    if (instance == null)
                    {
                        GameObject go = new GameObject("ToastManager");
                        instance = go.AddComponent<ToastManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }

        [SerializeField] private GameObject toastPrefab;
        [SerializeField] private Canvas toastCanvas;

        private ToastNotification currentToast;
        private bool isInitialized = false;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        private void Initialize()
        {
            if (isInitialized) return;

            if (toastPrefab == null)
            {
                toastPrefab = Resources.Load<GameObject>("ToastPrefab");

                if (toastPrefab == null)
                {
                    Debug.LogError("ToastPrefab not found in Resources folder!");
                    return;
                }
            }

            if (toastCanvas == null)
            {
                Canvas[] canvases = FindObjectsOfType<Canvas>();
                foreach (Canvas canvas in canvases)
                {
                    if (canvas.gameObject.name == "ToastCanvas")
                    {
                        toastCanvas = canvas;
                        break;
                    }
                }

                if (toastCanvas == null)
                {
                    CreateToastCanvas();
                }
            }

            isInitialized = true;
        }

        private void CreateToastCanvas()
        {
            GameObject canvasObj = new GameObject("ToastCanvas");
            canvasObj.transform.SetParent(transform);

            toastCanvas = canvasObj.AddComponent<Canvas>();
            toastCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            toastCanvas.sortingOrder = 9999;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            DontDestroyOnLoad(canvasObj);
        }

        public void ShowToast(string message, float duration = 2f)
        {
            if (!isInitialized)
            {
                Initialize();
            }

            if (toastPrefab == null || toastCanvas == null)
            {
                Debug.LogError("ToastManager not properly initialized!");
                return;
            }

            if (currentToast != null && currentToast.gameObject != null)
            {
                Destroy(currentToast.gameObject);
                currentToast = null;
            }

            GameObject toastObj = Instantiate(toastPrefab, toastCanvas.transform);
            currentToast = toastObj.GetComponent<ToastNotification>();

            if (currentToast == null)
            {
                Debug.LogError("Toast prefab is missing ToastNotification component!");
                Destroy(toastObj);
                return;
            }

            RectTransform toastRect = toastObj.GetComponent<RectTransform>();
            toastRect.anchoredPosition = new Vector2(0, 150f);

            currentToast.Show(message, duration);
        }

        public void ClearToast()
        {
            if (currentToast != null && currentToast.gameObject != null)
            {
                currentToast.Hide();
                currentToast = null;
            }
        }

        public static void Show(string message)
        {
            Instance.ShowToast(message);
        }

        public static void Show(string message, float duration)
        {
            Instance.ShowToast(message, duration);
        }

        public static void Clear()
        {
            Instance.ClearToast();
        }
    }
}