using TMPro;
using UnityEngine;

public class PointsManager : MonoBehaviour
{

    public static PointsManager Instance;

    public TMP_Text currentFoodText;
    public TMP_Text foodConsumtionText;
    public int agilityPoints = 100;

    public TMP_Text currentBrainPointsText;
    private int brainPoints = 0;

    public TMP_Text currentConstructionPointsText;
    private int constructionPoints = 0;

    public TMP_Text currentDevotionPointsText;
    private int devotionPoints = 0;


    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateFoodUI();
        UpdateBrainUI();
        UpdateConstructionUI();
        UpdateDevotionnUI();
    }

    public void AddAgilityPoints(int amount)
    {
        agilityPoints += amount;
        UpdateFoodUI();
    }

    public void UpdateFoodUI()
    {
        currentFoodText.text = "Food: " + agilityPoints.ToString();
        foodConsumtionText.text = "-" + GameManager.Instance.allCards.Count.ToString();
    }

    public void AddBrainPoints(int amount)
    {
        brainPoints += amount;
        UpdateBrainUI();
    }

    private void UpdateBrainUI()
    {
        currentBrainPointsText.text = brainPoints.ToString();
    }

    public int GetConstructionPoints()
    {
        return constructionPoints;
    }

    public void AddConstructionPoints(int amount)
    {
        constructionPoints += amount;
        UpdateConstructionUI();
    }

    public bool UseConstructionPoints(int cost)
    {
        if (constructionPoints >= cost)
        {
            constructionPoints -= cost;
            UpdateConstructionUI();
            return true;
        }
        Debug.Log("Nicht genug Construction Points!");
        return false;
    }

    private void UpdateConstructionUI()
    {
        currentConstructionPointsText.text = constructionPoints.ToString();
    }

    public void AddDevotionPoints(int amount)
    {
        devotionPoints += amount;
        UpdateDevotionnUI();
    }

    public bool UseDevotionPoints(int cost)
    {
        if (devotionPoints >= cost)
        {
            devotionPoints -= cost;
            UpdateDevotionnUI();
            return true;
        }
        return false;
    }

    private void UpdateDevotionnUI()
    {
        currentDevotionPointsText.text = devotionPoints.ToString();
    }

}
