using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class CardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;
    private Vector2 originalPosition;
    private Transform originalParent;
    private bool isDroppedOnZone = false;

    public Character character;  // Referenz zu den Charakterdaten

    // Referenzen zu den Textfeldern in der Karte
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

    public Texture2D handCursor;   // Hand-Cursor (Hover)
    public Texture2D grabCursor;   // Griff-Cursor (Drag)

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();

        if (parentCanvas == null)
        {
            Debug.LogError("Kein Canvas gefunden! Stelle sicher, dass die Karte ein Kind eines Canvas ist.");
        }

        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
    }

    void Start()
    {
        SetCharacter(character);  // Setze den Charakter, der im Inspector zugewiesen wurde
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;

        if (parentCanvas == null) return;

        isDroppedOnZone = false;  // Jedes Mal zurücksetzen, wenn das Ziehen beginnt

        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        // Falls die Karte in einer Drop-Zone liegt, dann von dort entfernen
        CardGenderDropHandler parentZone = transform.parent.GetComponent<CardGenderDropHandler>();
        if (parentZone != null && parentZone.currentCard == gameObject)
        {
            parentZone.currentCard = null; // Zone ist jetzt wieder frei
        }

        transform.SetParent(parentCanvas.transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Cursor.SetCursor(grabCursor, Vector2.zero, CursorMode.Auto);

        if (parentCanvas == null) return;

         rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        if (parentCanvas == null) return;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        if (!isDroppedOnZone)  // Nur zurücksetzen, wenn nicht auf einer Zone abgelegt wurde
        {
            rectTransform.anchoredPosition = originalPosition;
            transform.SetParent(originalParent);
        } 
    }

    public void SetDroppedOnZone(bool value)
    {
        isDroppedOnZone = value;  // Wird aufgerufen, wenn die Karte erfolgreich abgelegt wird
    }

    public void SetCharacter(Character newCharacter)
    {
        character = newCharacter;  // Weise die neuen Charakterdaten zu

        // Setze die UI-Textfelder mit den Werten des Charakters
        if (nameText != null)
        {
            nameText.text = character.name;
        }

        if (dnaText != null)
        {
            dnaText.text = character.dna.FormatDNA();
        }

        if (ageText != null)
        {
            ageText.text = character.age.ToString();
        }

        if (genderIcon != null)
        {
            genderIcon.sprite = (character.gender == Gender.Male) ? maleIcon : femaleIcon;
        }

        setStatusIcon();

    }

    public Character GetCharacter()
    {
        return character;  // Hol die Charakterdaten zurück
    }

    public void UpdateUI()
    {
        if (ageText != null)
        {
            ageText.text = character.age.ToString();
        }

        setStatusIcon();
    }

    private void setStatusIcon()
    {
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        Cursor.SetCursor(handCursor, Vector2.zero, CursorMode.Auto);

        CharacterInfoPanel.Instance.ShowCharacterInfo(character);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        CharacterInfoPanel.Instance.HideCharacterInfo();
    }
}
