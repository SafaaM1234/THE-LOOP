using UnityEngine;
using UnityEngine.EventSystems;

public class RightClickStart : MonoBehaviour, IPointerClickHandler
{
    public RoomIntroManager introManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            introManager.StartGame();
        }
    }
}