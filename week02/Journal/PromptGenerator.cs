class PromptGenerator
{
    private readonly string[] _prompts =
    {
        "What was the most meaningful moment of your day?",
        "Who made you smile today, and what did they do?",
        "What is one thing you learned about yourself today?",
        "What challenge did you handle better than you expected?",
        "What small detail from today do you want to remember?",
        "What is something you are grateful for right now?",
        "If you could revisit one moment from today, which would it be?"
    };

    private readonly Random _random = new Random();
    private int _lastPromptIndex = -1;

    public string GetRandomPrompt()
    {
        int promptIndex;
        do
        {
            promptIndex = _random.Next(_prompts.Length);
        } while (_prompts.Length > 1 && promptIndex == _lastPromptIndex);

        _lastPromptIndex = promptIndex;
        return _prompts[promptIndex];
    }
}
