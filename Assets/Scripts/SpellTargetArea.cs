using UnityEngine;
using UnityEngine.EventSystems;

public class SpellTargetArea : MonoBehaviour, IPointerClickHandler
{
    public PlayerController Player;

    public void OnPointerClick(PointerEventData eventData)
    {
        Camera cam = Camera.main;
        if (cam == null || Player == null) return;

        Vector3 world = cam.ScreenToWorldPoint(
            new Vector3(eventData.position.x, eventData.position.y, -cam.transform.position.z));
        Player.CastSpellAt(world);
    }
}