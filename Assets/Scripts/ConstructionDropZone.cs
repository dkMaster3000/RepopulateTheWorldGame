using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConstructionDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image zoneImage;
    private Color originalColor;
    public Color highlightColor = new Color(0.5f, 1f, 0.5f); // Leicht helleres Grün
    public Color borderColor = Color.blue;  // Randfarbe für die Zone
    private bool isHovered = false; // Zeigt an, ob eine Karte über der Zone schwebt

    private GameManager gameManagerInstance;

    private void Start()
    {
        // Hole dir das Image der Zone
        zoneImage = GetComponent<Image>();

        // Speichere die Originalfarbe der Zone
        if (zoneImage != null)
        {
            originalColor = zoneImage.color;
        }

        gameManagerInstance = GameManager.Instance;
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedCard = eventData.pointerDrag;
        if (droppedCard == null) return;

        CardDragHandler dragHandler = droppedCard.GetComponent<CardDragHandler>();
        if (dragHandler == null) return;

        Character character = dragHandler.character;
        if (character == null) return;

        // Zähle relevante Gene
        int count = 0;
  

        foreach (string gene in character.dna.genes)
        {
            if (gene != "A" && gene != "B" && gene != "D") count++;
        }


        // Punkte weitergeben an den GameManager (wird später implementiert)
        if (gameManagerInstance != null)
        {
            if (gameManagerInstance.allCards.Contains(droppedCard))
            {
                gameManagerInstance.allCards.Remove(droppedCard);

                gameManagerInstance.AddConstructionPoints(count);

                Debug.Log($"Karte analysiert – C-Gene: {count}");

                // Karte zerstören
                Destroy(droppedCard);
            }
        }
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
