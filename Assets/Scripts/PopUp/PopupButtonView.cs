using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupButtonView : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private Button button;

    public void Initialize(PopupButtonData popupButtonData, Action onClick)
    {
        text.text = popupButtonData.Text;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            popupButtonData.Callback?.Invoke();
            onClick?.Invoke();
        });
    }
}