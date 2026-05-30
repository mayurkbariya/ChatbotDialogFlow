public class KnowledgeService
{
    private Dictionary<string, string> _data;

    public KnowledgeService()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "knowledge.txt");
        var lines = File.ReadAllLines(path);

        _data = lines
            .Select(l => l.Split('='))
            .Where(a => a.Length == 2)
            .ToDictionary(a => a[0].Trim().ToLower(), a => a[1].Trim());
    }

    public string GetAnswer(string question)
    {
        var userInput = question.ToLower();

        foreach (var item in _data)
        {
            if (userInput == item.Key)
                return item.Value;

            if (userInput.Contains(item.Key))
                return item.Value;

            if (item.Key.Contains(userInput))
                return item.Value;
        }

        return null;
    }

}