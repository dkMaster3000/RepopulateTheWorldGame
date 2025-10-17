using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class ScrollAndZoomUI : MonoBehaviour
{
    [Header("References")]
    public RectTransform content;    // FieldContent (groﬂ)
    public RectTransform viewport;   // FieldViewport (sichtbar)
    public Camera uiCamera = null;   // NULL for Screen Space - Overlay

    [Header("Zoom")]
    public float zoomSpeed = 0.25f;
    public float minZoom = 0.5f;
    public float maxZoom = 2.0f;

    [Header("Pan / Edge scroll")]
    public float panSpeed = 1.0f;            // Multiplier for drag panning
    public float edgeScrollSpeed = 1200f;    // pixels/sec
    public float edgeSize = 20f;             // pixels from edge to begin edge scrolling

    public bool panWithMiddleMouse = true;

    public Texture2D grabCursor;

    // runtime
    private bool isPanning = false;
    private Vector2 lastPointerLocal;
    private float currentZoom = 1f;

    void Start()
    {
        if (content == null) Debug.LogError("ScrollAndZoomUI: content not assigned.");
        if (viewport == null) viewport = GetComponent<RectTransform>();
        currentZoom = content.localScale.x;
        // IMPORTANT: leave uiCamera null for Screen Space - Overlay canvases
    }

    void Update()
    {
        HandleZoom();
        HandlePanInput();
        HandleEdgeScroll();
        ClampContentPosition();
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) < 1e-6f) return;

        float newZoom = Mathf.Clamp(currentZoom + scroll * zoomSpeed, minZoom, maxZoom);

        // convert screen mouse pos to local viewport point
        RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, Input.mousePosition, uiCamera, out Vector2 localMouseInViewport);

        // compute position relative to content before zoom
        Vector2 contentPosBefore = (localMouseInViewport - content.anchoredPosition) / currentZoom;

        // apply zoom
        currentZoom = newZoom;
        content.localScale = Vector3.one * currentZoom;

        // recompute anchoredPosition so that mouse points to same content point
        Vector2 contentPosAfter = contentPosBefore * currentZoom;
        content.anchoredPosition = localMouseInViewport - contentPosAfter;
    }

    void HandlePanInput()
    {
        // start pan with middle mouse
        if (panWithMiddleMouse && Input.GetMouseButtonDown(2))
        {
            isPanning = true;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, Input.mousePosition, uiCamera, out lastPointerLocal);
            Cursor.SetCursor(grabCursor, Vector2.zero, CursorMode.Auto);
        }
        // stop pan middle mouse
        if (panWithMiddleMouse && Input.GetMouseButtonUp(2))
        {
            isPanning = false;
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        // while panning: update anchoredPosition
        if (isPanning)
        {
            bool panStill = panWithMiddleMouse && Input.GetMouseButton(2);
            if (!panStill)
            {
                isPanning = false;
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, Input.mousePosition, uiCamera, out Vector2 curLocal);
            Vector2 delta = curLocal - lastPointerLocal;
            // we add delta because anchoredPosition moves content relative to viewport
            content.anchoredPosition += delta * panSpeed;
            lastPointerLocal = curLocal;
        }
    }

    void HandleEdgeScroll()
    {
        Vector2 mp = Input.mousePosition;
        Vector2 move = Vector2.zero;

        if (mp.x <= edgeSize) move.x += edgeScrollSpeed * Time.deltaTime;
        else if (mp.x >= Screen.width - edgeSize) move.x -= edgeScrollSpeed * Time.deltaTime;

        if (mp.y <= edgeSize) move.y += edgeScrollSpeed * Time.deltaTime;
        else if (mp.y >= Screen.height - edgeSize) move.y -= edgeScrollSpeed * Time.deltaTime;

        // block edge-scroll if pointer over non-field UI (menus)
        if (move != Vector2.zero && !PointerOverUIBlockingField())
        {
            content.anchoredPosition += move;
        }
    }

    // clamp content so viewport is always covered (no empty space visible)
    // works by comparing world corners of viewport and content and moving content
    void ClampContentPosition()
    {
        if (content == null || viewport == null) return;

        // get world corners (4 elements) for viewport and content
        Vector3[] vCorners = new Vector3[4];
        Vector3[] cCorners = new Vector3[4];
        viewport.GetWorldCorners(vCorners); // vCorners[0]=bottom-left, [1]=top-left, [2]=top-right, [3]=bottom-right
        content.GetWorldCorners(cCorners);

        // compute required world-space adjustment to ensure content covers viewport
        Vector2 worldDelta = Vector2.zero;

        // ---- X (horizontal) ----
        float contentLeft = cCorners[0].x;
        float contentRight = cCorners[2].x;
        float viewLeft = vCorners[0].x;
        float viewRight = vCorners[2].x;

        // if content is too far right (left edge inside viewport left) -> shift left
        if (contentLeft > viewLeft)
        {
            worldDelta.x = viewLeft - contentLeft;
        }
        // if content is too far left (right edge inside viewport right) -> shift right
        else if (contentRight < viewRight)
        {
            worldDelta.x = viewRight - contentRight;
        }

        // ---- Y (vertical) ----
        float contentTop = cCorners[1].y;
        float contentBottom = cCorners[0].y;
        float viewTop = vCorners[1].y;
        float viewBottom = vCorners[0].y;

        // Note: world Y increases upwards. If contentTop < viewTop => content too low (we need to move up)
        if (contentTop < viewTop)
        {
            worldDelta.y = viewTop - contentTop;
        }
        // if contentBottom > viewBottom => content too high (we need to move down)
        else if (contentBottom > viewBottom)
        {
            worldDelta.y = viewBottom - contentBottom;
        }

        // if no adjustment needed, we're done
        if (Mathf.Approximately(worldDelta.x, 0f) && Mathf.Approximately(worldDelta.y, 0f))
            return;

        // convert worldDelta into viewport-local delta
        // We pick an arbitrary world point and transform a delta to local viewport space.
        // viewport.InverseTransformVector converts a world-space direction to local direction in viewport-space.
        Vector3 localDelta = viewport.InverseTransformVector(new Vector3(worldDelta.x, worldDelta.y, 0f));

        // anchoredPosition lives in viewport local space (pixels). We add the local delta.
        // Sometimes depending on anchor/pivot signs you might need to negate; test and invert if motion is opposite.
        content.anchoredPosition += new Vector2(localDelta.x, localDelta.y);
    }



    bool PointerOverDraggable()
    {
        if (!EventSystem.current.IsPointerOverGameObject()) return false;

        PointerEventData ped = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(ped, results);

        foreach (var r in results)
        {
            if (r.gameObject.GetComponentInParent<CardDragHandler>() != null)
                return true;
        }
        return false;
    }

    bool PointerOverUIBlockingField()
    {
        if (!EventSystem.current.IsPointerOverGameObject()) return false;

        PointerEventData ped = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(ped, results);

        foreach (var r in results)
        {
            // if pointer is over something that's NOT a child of viewport -> block
            if (!r.gameObject.transform.IsChildOf(viewport))
                return true;
        }
        return false;
    }
}
