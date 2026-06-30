using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharactersView : MonoBehaviour
{
    [SerializeField] private List<Character> _characters;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private float _updateInterval = 0.5f;

    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer < _updateInterval)
            return;

        _timer = 0f;

        UpdateView();
    }

    private void UpdateView()
    {
        int activeCharacters = 0;
        float totalValue = 0f;

        foreach (Character character in _characters)
        {
            if (character == null)
                continue;

            totalValue += character.Value;
            activeCharacters++;
        }

        float average = activeCharacters > 0
            ? totalValue / activeCharacters
            : 0f;

        string text = $"Characters: {activeCharacters} Avg value: {average:F2}";
        
        _text.text = text;
    }
}