using UnityEngine;
using UnityEngine.EventSystems;

public class ConstructionDropZone : MonoBehaviour, IDropHandler
{
    private GameManager gameManagerInstance;
    private PointsManager pointsManagerInstance;

    private string geneToCount = "C";

    private void Start()
    {
        gameManagerInstance = GameManager.Instance;
        pointsManagerInstance = PointsManager.Instance;
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedCard = eventData.pointerDrag;
        if (droppedCard == null) return;

        CardDragHandler dragHandler = droppedCard.GetComponent<CardDragHandler>();
        if (dragHandler == null) return;

        Character character = dragHandler.character;
        if (character == null) return;

        int count = 0;
  

        foreach (string gene in character.dna.genes)
        {
            if (gene == geneToCount || gene.StartsWith("G")) count++;
        }


        if (gameManagerInstance != null)
        {
            if (gameManagerInstance.allCards.Contains(droppedCard))
            {
                gameManagerInstance.allCards.Remove(droppedCard);

                pointsManagerInstance.AddConstructionPoints(count);

                Debug.Log($"Karte analysiert – C-Gene: {count}");

                Destroy(droppedCard);
            }
        }
    }
}
