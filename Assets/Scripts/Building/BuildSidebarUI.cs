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

    [Header("Buildings Data")]
    public List<BuildingData> availableBuildings = new List<BuildingData>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PopulateBuildingList();
        sidebarPanel.SetActive(false); // Start hidden
    }

    public void ToggleSidebar()
    {
        sidebarPanel.SetActive(!sidebarPanel.activeSelf);
    }

    private void PopulateBuildingList()
    {
        foreach (Transform child in buildingListParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var building in availableBuildings)
        {
            GameObject entry = Instantiate(buildingEntryPrefab, buildingListParent);

            entry.transform.Find("Icon").GetComponent<Image>().sprite = building.icon;
            entry.transform.Find("NameText").GetComponent<TMP_Text>().text = building.buildingName;
            entry.transform.Find("CostText").GetComponent<TMP_Text>().text = $"{building.cost}";

            Button buildButton = entry.transform.Find("BuildButton").GetComponent<Button>();
            buildButton.onClick.AddListener(() =>
            {
                Debug.Log("Build-Button geklickt: " + building.name);
                sidebarPanel.SetActive(false);
                BuildingPlacementManager.Instance.StartPlacement(building.prefab, building.cost);
            });
        }
    }
}
