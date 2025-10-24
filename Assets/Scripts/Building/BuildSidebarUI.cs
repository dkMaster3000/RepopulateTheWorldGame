using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildSidebarUI : MonoBehaviour
{
    public static BuildSidebarUI Instance;

    [Header("References")]
    public GameObject sidebarPanel;
    public GameObject buildingEntryPrefab;
    public Transform buildingListParent;
    public TMP_Text currentConstructionPointsText;

    [Header("Buildings Data (ScriptableObjects)")]
    public List<BuildingData> availableBuildings = new List<BuildingData>();

    // interne Listen für Buttons / Daten
    private List<Button> buildButtons = new List<Button>();
    private List<BuildingData> buildDataForButtons = new List<BuildingData>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PopulateBuildingList();
        UpdateConstructionPointsDisplay();
        sidebarPanel.SetActive(false); // Start hidden
    }

    public void ToggleSidebar()
    {
        UpdateConstructionPointsDisplay();
        UpdateBuildButtonStates();
        sidebarPanel.SetActive(!sidebarPanel.activeSelf);
    }

    private void Update()
    {
        // Leichtgewichtige Polling-Lösung: UI aktualisieren, falls sich Punkte geändert haben.
        // Falls du später ein Event-System im PointsManager einbaust, kann das Update entfernt werden.
        UpdateConstructionPointsDisplay();
        UpdateBuildButtonStates();
    }

    private void UpdateConstructionPointsDisplay()
    {
        if (currentConstructionPointsText == null) return;
        if (PointsManager.Instance == null)
        {
            currentConstructionPointsText.text = "Construction Points: ?";
            return;
        }

        currentConstructionPointsText.text = PointsManager.Instance.GetConstructionPoints().ToString();
    }

    private void PopulateBuildingList()
    {
        // Alte Einträge entfernen
        foreach (Transform child in buildingListParent)
        {
            Destroy(child.gameObject);
        }

        buildButtons.Clear();
        buildDataForButtons.Clear();

        // Neu befüllen aus deinen ScriptableObjects
        foreach (var building in availableBuildings)
        {
            if (building == null)
            {
                Debug.LogWarning("BuildSidebarUI: Ein Eintrag in availableBuildings ist null.");
                continue;
            }

            GameObject entry = Instantiate(buildingEntryPrefab, buildingListParent);

            // Finde Felder und setze Inhalte (robust mit Find)
            var iconImage = entry.transform.Find("Icon")?.GetComponent<Image>();
            var nameText = entry.transform.Find("NameText")?.GetComponent<TMP_Text>();
            var costText = entry.transform.Find("CostText")?.GetComponent<TMP_Text>();
            var buildButtonObj = entry.transform.Find("BuildButton")?.GetComponent<Button>();

            if (iconImage != null) iconImage.sprite = building.icon;
            if (nameText != null) nameText.text = building.buildingName;
            if (costText != null) costText.text = $"{building.cost}";

            if (buildButtonObj == null)
            {
                Debug.LogWarning($"BuildSidebarUI: BuildButton nicht gefunden im Prefab für {building.buildingName}.");
                continue;
            }

            // wichtig: lokale Kopie, damit die Listener das richtige BuildingData referenzieren
            BuildingData bd = building;

            buildButtonObj.onClick.RemoveAllListeners();
            buildButtonObj.onClick.AddListener(() =>
            {
                // Safety checks
                if (bd.prefab == null)
                {
                    Debug.LogError($"BuildSidebarUI: Prefab fehlt für {bd.buildingName}.");
                    return;
                }
                if (BuildingPlacementManager.Instance == null)
                {
                    Debug.LogError("BuildSidebarUI: BuildingPlacementManager.Instance ist null.");
                    return;
                }
                // Start Placement (Points werden im PlacementManager / PointsManager behandelt)
                BuildingPlacementManager.Instance.StartPlacement(bd.prefab, bd.cost);

                // Sidebar schließen
                sidebarPanel.SetActive(false);
            });

            // Merken für spätere Aktualisierung
            buildButtons.Add(buildButtonObj);
            buildDataForButtons.Add(bd);
        }

        // initiale Zustandsaktualisierung
        UpdateBuildButtonStates();
    }

    private void UpdateBuildButtonStates()
    {
        if (PointsManager.Instance == null)
        {
            // Falls PointsManager fehlt: alle Buttons deaktivieren
            foreach (var b in buildButtons) if (b != null) b.interactable = false;
            return;
        }

        int currentPoints = PointsManager.Instance.GetConstructionPoints();

        for (int i = 0; i < buildButtons.Count; i++)
        {
            var btn = buildButtons[i];
            var data = buildDataForButtons[i];

            if (btn == null || data == null)
                continue;

            bool canAfford = currentPoints >= data.cost;
            btn.interactable = canAfford;
        }
    }
}
