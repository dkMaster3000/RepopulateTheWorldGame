using UnityEngine;
using UnityEngine.UI;

public class SpellbookManager : MonoBehaviour
{
    public GameObject spellPanel;         
    public Button spellbookButton;        
    public Button garantyPregnancyButton;
    public Button garantyBirthButton;
    public Button garantyMutationButton;

    private GameManager gameManagerInstance;
    private PointsManager pointsManagerInstance;

    void Start()
    {
        spellPanel.SetActive(false); 

        spellbookButton.onClick.AddListener(ToggleSpellPanel);
        garantyPregnancyButton.onClick.AddListener(CastPregnancySpell);
        garantyBirthButton.onClick.AddListener(CastBirthSpell);
        garantyMutationButton.onClick.AddListener(CastMutationSpell);

        gameManagerInstance = GameManager.Instance;
        pointsManagerInstance = PointsManager.Instance;
    }

    void ToggleSpellPanel()
    {
        spellPanel.SetActive(!spellPanel.activeSelf);
    }

    void CastPregnancySpell()
    {
        int cost = 75;
        if (pointsManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Schwangerschaft gewirkt!");
            
            gameManagerInstance.MakeGarantyPregnancy();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte fuer garantierte Schwangerschaft!");
        }
    }

    void CastBirthSpell()
    {
        int cost = 25;
        if (pointsManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Geburt gewirkt!");

            gameManagerInstance.MakeGarantyBirth();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte fuer garantierte Geburt!");
        }
    }

    void CastMutationSpell()
    {
        int cost = 105;
        if (pointsManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Mutation gewirkt!");
            
            gameManagerInstance.MakeGarantyMutation();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte fuer garantierte Mutation!");
        }
    }
}
