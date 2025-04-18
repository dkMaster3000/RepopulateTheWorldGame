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

    void Start()
    {
        spellPanel.SetActive(false); 

        spellbookButton.onClick.AddListener(ToggleSpellPanel);
        garantyPregnancyButton.onClick.AddListener(CastPregnancySpell);
        garantyBirthButton.onClick.AddListener(CastBirthSpell);
        garantyMutationButton.onClick.AddListener(CastMutationSpell);

        gameManagerInstance = GameManager.Instance;
    }

    void ToggleSpellPanel()
    {
        spellPanel.SetActive(!spellPanel.activeSelf);
    }

    void CastPregnancySpell()
    {
        int cost = 75;
        if (gameManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Schwangerschaft gewirkt!");
            
            gameManagerInstance.MakeGarantyPregnancy();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte für garantierte Schwangerschaft!");
        }
    }

    void CastBirthSpell()
    {
        int cost = 25;
        if (gameManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Geburt gewirkt!");

            gameManagerInstance.MakeGarantyBirth();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte für garantierte Geburt!");
        }
    }

    void CastMutationSpell()
    {
        int cost = 105;
        if (gameManagerInstance.UseDevotionPoints(cost))
        {
            Debug.Log("Zauber: Mutation gewirkt!");
            
            gameManagerInstance.MakeGarantyMutation();

            spellPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Nicht genug Devotion-Punkte für garantierte Mutation!");
        }
    }
}
