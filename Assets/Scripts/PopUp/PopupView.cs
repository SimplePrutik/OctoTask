using TMPro;
using UnityEngine;

public class PopupView : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    [SerializeField] private PopupButtonView buttonPrefab;
    [SerializeField] private Transform buttonsRoot;

    public void Initialize(PopupData data)
    {
        titleText.text = data.Title;
        bodyText.text = data.Body;

        foreach (Transform child in buttonsRoot)
            Destroy(child.gameObject);

        foreach (PopupButtonData buttonData in data.Buttons)
        {
            PopupButtonView button = Instantiate(buttonPrefab, buttonsRoot);
            button.Initialize(buttonData, Close);
        }
    }

    public void Close()
    {
        Destroy(gameObject);
    }
}