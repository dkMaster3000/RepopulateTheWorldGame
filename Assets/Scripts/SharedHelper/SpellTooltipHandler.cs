using UnityEngine;
using UnityEngine.EventSystems;

public class SpellTooltipHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string tooltipMessage;

    public void OnPointerEnter(PointerEventData eventData)
    {
        TooltipManager.Instance.ShowTooltip(tooltipMessage);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance.HideTooltip();
    }
}
