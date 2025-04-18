using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;  // Für den Umgang mit UI-Komponenten wie Image

public class CardGenderDropHandler : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image zoneImage;
    private Color originalColor;
    public Color highlightColor = new Color(0.5f, 1f, 0.5f); // Leicht helleres Grün
    public Color borderColor = Color.green;  // Randfarbe für die Zone
    private bool isHovered = false; // Zeigt an, ob eine Karte über der Zone schwebt

    public Gender allowedGender; 
    public GameObject currentCard;

    public SZoneManager sZoneManager;

    private void Start()
    {
        // Hole dir das Image der Zone
        zoneImage = GetComponent<Image>();

        // Speichere die Originalfarbe der Zone
        if (zoneImage != null)
        {
            originalColor = zoneImage.color;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedCard = eventData.pointerDrag;
        if (droppedCard == null) return;

        CardDragHandler cardHandler = droppedCard.GetComponent<CardDragHandler>();
        if (cardHandler == null) return;

        // Prüfen, ob bereits eine Karte in der Dropzone liegt
        if (currentCard != null)
        {
            Debug.Log("Drop-Zone ist bereits belegt!");
            return;
        }

        // Prüfen, ob das Geschlecht erlaubt ist
        if (cardHandler.GetCharacter().gender != allowedGender)
        {
            Debug.Log($"Diese Zone erlaubt nur {allowedGender} Charaktere!");
            return;
        }

        // Karte in die Drop-Zone setzen
        droppedCard.transform.SetParent(transform, false);  // Setzt die Karte als Kind der Drop-Zone
        droppedCard.transform.position = transform.position; // Zentriert die Karte in der Zone
        currentCard = droppedCard; // Speichert die Karte als die aktuelle Karte in der Zone
        cardHandler.SetDroppedOnZone(true);

        sZoneManager.UpdatePregnancyChance();

        Debug.Log($"{cardHandler.GetCharacter().name} wurde in die {allowedGender}-Zone gelegt.");
    }

    // Wenn der Mauszeiger die Zone betritt, hebe sie visuell hervor
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null) // Nur wenn eine Karte über der Zone ist
        {
            isHovered = true;
            UpdateHighlight();
        }
    }

    // Wenn der Mauszeiger die Zone verlässt, stelle die Originalfarbe wieder her
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        UpdateHighlight();
    }

    private void UpdateHighlight()
    {
        if (zoneImage != null)
        {
            if (isHovered)
            {
                // Zone wird heller und erhält einen Rand
                zoneImage.color = Color.Lerp(originalColor, highlightColor, 0.5f); // Leicht aufgehellt
                // Füge einen Rand hinzu (falls nötig)
                zoneImage.GetComponent<Outline>().effectColor = borderColor; // Randfarbe
                zoneImage.GetComponent<Outline>().enabled = true; // Rand aktivieren
            }
            else
            {
                // Zurück zur Originalfarbe und ohne Rand
                zoneImage.color = originalColor;
                zoneImage.GetComponent<Outline>().enabled = false; // Rand deaktivieren
            }
        }
    }
}
