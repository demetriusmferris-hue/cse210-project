using System;
using System.Collections.Generic;
using System.Linq;

class Scripture
{
    private readonly Reference _reference;
    private readonly List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference ?? throw new ArgumentNullException(nameof(reference));

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Scripture text is required.", nameof(text));
        }

        _words = text
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new Word(word))
            .ToList();
    }

    public string GetDisplayText()
    {
        string scriptureText = string.Join(" ", _words.Select(word => word.GetDisplayText()));
        return $"{_reference.GetDisplayText()} {scriptureText}";
    }

    public bool IsCompletelyHidden()
    {
        return _words.All(word => word.IsHidden());
    }

    public void HideRandomWords(int numberToHide)
    {
        List<Word> visibleWords = _words.Where(word => !word.IsHidden()).ToList();
        int wordsToHide = Math.Min(Math.Max(numberToHide, 0), visibleWords.Count);

        for (int i = 0; i < wordsToHide; i++)
        {
            int wordIndex = Random.Shared.Next(visibleWords.Count);
            visibleWords[wordIndex].Hide();
            visibleWords.RemoveAt(wordIndex);
        }
    }
}
