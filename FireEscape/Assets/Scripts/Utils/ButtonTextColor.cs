using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ButtonTextColor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Color _pressedColor;

    private Button _button;
    private Color _normalColor;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _normalColor = _text.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_button.interactable)
            _text.color = _pressedColor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_button.interactable)
            _text.color = _normalColor;
    }
}
