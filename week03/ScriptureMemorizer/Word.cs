using System;
using System.Text;

class Word
{
    private readonly string _text;
    private bool _isHidden;

    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public string GetDisplayText()
    {
        if (!_isHidden)
        {
            return _text;
        }

        StringBuilder hiddenText = new StringBuilder(_text.Length);
        foreach (char character in _text)
        {
            hiddenText.Append(char.IsLetterOrDigit(character) ? '_' : character);
        }

        return hiddenText.ToString();
    }
}
