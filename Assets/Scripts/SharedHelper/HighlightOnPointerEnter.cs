using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HighlightOnPointerEnter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    private Image zoneImage;
    private Color originalColor;
    public Color highlightColor = new Color(0.5f, 1f, 0.5f); // Leicht helleres Grün
    public Color borderColor = Color.green;  // Randfarbe für die Zone
    private bool isHovered = false; // Zeigt an, ob eine Karte über der Zone schwebt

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
                // Zurueck zur Originalfarbe und ohne Rand
                zoneImage.color = originalColor;
                zoneImage.GetComponent<Outline>().enabled = false; // Rand deaktivieren
            }
        }
    }
}
