using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonsSound : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonClick);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonHover);
    }

}
