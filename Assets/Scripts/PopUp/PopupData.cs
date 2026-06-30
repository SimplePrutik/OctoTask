using System.Collections.Generic;

public class PopupData
{
    public string Title;
    public string Body;
    public List<PopupButtonData> Buttons;

    public PopupData(string title, string body, List<PopupButtonData> buttons)
    {
        Title = title;
        Body = body;
        Buttons = buttons;
    }
}