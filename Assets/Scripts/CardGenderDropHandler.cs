using UnityEngine;
using UnityEngine.EventSystems;

public class CardGenderDropHandler : MonoBehaviour, IDropHandler
{
    public Gender allowedGender; 
    public GameObject currentCard;

    public SZoneManager sZoneManager;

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
        droppedCard.transform.localScale = Vector3.one;
        currentCard = droppedCard; // Speichert die Karte als die aktuelle Karte in der Zone
        cardHandler.SetDroppedOnZone(true);

        sZoneManager.UpdatePregnancyChance();

        Debug.Log($"{cardHandler.GetCharacter().name} wurde in die {allowedGender}-Zone gelegt.");
    }
}
