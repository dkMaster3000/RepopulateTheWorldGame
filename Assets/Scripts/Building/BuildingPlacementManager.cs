using UnityEngine;

public class BuildingPlacementManager : MonoBehaviour
{
    public static BuildingPlacementManager Instance;

    [Header("UI References")]
    public RectTransform fieldContent; // Zieh dein FieldContent hier rein!

    private GameObject buildingPreview;
    private GameObject buildingPrefab;
    private int buildingCost;
    private bool isPlacing;

    void Awake()
    {
        Instance = this;
    }

    public void StartPlacement(GameObject prefab, int cost)
    {
        buildingPrefab = prefab;
        buildingCost = cost;
        isPlacing = true;

        //Erzeuge Ghost (als UI-Objekt)
        buildingPreview = Instantiate(prefab, fieldContent);
        buildingPreview.transform.SetAsLastSibling();

        //Halbtransparentes Preview
        CanvasGroup cg = buildingPreview.GetComponent<CanvasGroup>();
        if (cg == null) cg = buildingPreview.AddComponent<CanvasGroup>();
        cg.alpha = 0.5f;

        Debug.Log("Preview erstellt.");
    }

    void Update()
    {
        if (!isPlacing || buildingPreview == null)
            return;

        //Korrekte Umrechnung: Screen → FieldContent (Pivot oben links!)
        Vector2 localMousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            fieldContent,
            Input.mousePosition,
            null,
            out localMousePos
        );

        //Da dein FieldContent Pivot = (0,1) hat, müssen wir Y umkehren
        //localMousePos.y = -localMousePos.y;

        buildingPreview.GetComponent<RectTransform>().anchoredPosition = localMousePos;

        // Linksklick = Platzieren
        if (Input.GetMouseButtonDown(0))
        {
            PlaceBuilding(localMousePos);
        }

        // Rechtsklick = Abbrechen
        if (Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
        }
    }

    void PlaceBuilding(Vector2 position)
    {
        if (PointsManager.Instance == null || !PointsManager.Instance.UseConstructionPoints(buildingCost))
        {
            Debug.Log("Nicht genug Construction Points!");
            CancelPlacement();
            return;
        }

        GameObject newBuilding = Instantiate(buildingPrefab, fieldContent);
        RectTransform rt = newBuilding.GetComponent<RectTransform>();
        rt.anchoredPosition = position;

        // Alpha wieder normal
        if (newBuilding.GetComponent<CanvasGroup>() != null)
            Destroy(newBuilding.GetComponent<CanvasGroup>());

        Debug.Log($"Gebäude platziert bei {position}");

        Destroy(buildingPreview);
        buildingPreview = null;
        isPlacing = false;
    }

    void CancelPlacement()
    {
        if (buildingPreview != null)
            Destroy(buildingPreview);

        isPlacing = false;
        buildingPreview = null;
        Debug.Log("Platzierung abgebrochen.");
    }
}
