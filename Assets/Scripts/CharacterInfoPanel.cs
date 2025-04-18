using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInfoPanel : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text ageText;
    public TMP_Text dnaText;


    public Image genderIcon;
    public Sprite maleIcon;
    public Sprite femaleIcon;

    public Image statusIcon;
    public Sprite pregnanceSprite;
    public Sprite babySprite;
    public Sprite oldPersonSprite;

    public static CharacterInfoPanel Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ShowCharacterInfo(Character character)
    {
    
        nameText.text = "Name: " + character.name;
        ageText.text = "Alter: " + character.age;
        dnaText.text = character.dna.FormatDNA();

        if (genderIcon != null)
        {
            genderIcon.sprite = (character.gender == Gender.Male) ? maleIcon : femaleIcon;
        }

        if (statusIcon != null)
        {
            statusIcon.sprite = character.incomingChild != null
                ? pregnanceSprite
                : character.age < 18
                    ? babySprite
                    : character.age > 40
                        ? oldPersonSprite
                        : null;
        }

    }

    public void HideCharacterInfo()
    {
        nameText.text = "";
        ageText.text = "";
        dnaText.text = "";

        if (genderIcon != null)
        {
            genderIcon.sprite = null;
        }

        if (statusIcon != null)
        {
            statusIcon.sprite = null;
        }

    }
}
