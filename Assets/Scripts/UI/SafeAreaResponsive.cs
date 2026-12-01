using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaResponsive : MonoBehaviour
{
    [SerializeField] private bool updateContinuously;

    private RectTransform targetRectTransform;
    private Canvas canvas;
    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
        canvas = GetComponent<Canvas>();
        ApplySafeArea();
    }

    private void OnEnable()
    {
        targetRectTransform = GetComponent<RectTransform>();
        canvas = GetComponent<Canvas>();
        ApplySafeArea();
    }

    private void Update()
    {
        if (updateContinuously || HasScreenChanged())
        {
            ApplySafeArea();
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled && HasScreenChanged())
        {
            ApplySafeArea();
        }
    }

    private bool HasScreenChanged()
    {
        return lastScreenSize.x != Screen.width ||
               lastScreenSize.y != Screen.height ||
               lastSafeArea != Screen.safeArea;
    }

    private void ApplySafeArea()
    {
        if (targetRectTransform == null || Screen.width <= 0 || Screen.height <= 0)
        {
            return;
        }

        Rect safeArea = Screen.safeArea;

        // Cache the current screen state before changing the RectTransform.
        // Changing anchors and offsets triggers OnRectTransformDimensionsChange.
        lastSafeArea = safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        if (canvas != null && targetRectTransform.parent == null)
        {
            ApplySafeAreaToRootCanvas(safeArea);
            return;
        }

        targetRectTransform.anchorMin = new Vector2(
            safeArea.xMin / Screen.width,
            safeArea.yMin / Screen.height);

        targetRectTransform.anchorMax = new Vector2(
            safeArea.xMax / Screen.width,
            safeArea.yMax / Screen.height);

        targetRectTransform.offsetMin = Vector2.zero;
        targetRectTransform.offsetMax = Vector2.zero;
    }

    private void ApplySafeAreaToRootCanvas(Rect safeArea)
    {
        float scaleFactor = Mathf.Max(canvas.scaleFactor, 0.0001f);
        float left = safeArea.xMin / scaleFactor;
        float bottom = safeArea.yMin / scaleFactor;
        float right = (Screen.width - safeArea.xMax) / scaleFactor;
        float top = (Screen.height - safeArea.yMax) / scaleFactor;

        targetRectTransform.anchorMin = Vector2.zero;
        targetRectTransform.anchorMax = Vector2.one;
        targetRectTransform.offsetMin = new Vector2(left, bottom);
        targetRectTransform.offsetMax = new Vector2(-right, -top);
    }
}
