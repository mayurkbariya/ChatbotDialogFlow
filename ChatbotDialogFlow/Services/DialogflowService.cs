using Google.Cloud.Dialogflow.V2;

public class DialogflowService
{
    private readonly string projectId = "chatpro-yoda";
    public async Task<string> DetectIntent(string message, string sessionId)
    {
        var sessionClient = await SessionsClient.CreateAsync();
        var sessionName = SessionName.FromProjectSession(projectId, sessionId);

        var queryInput = new QueryInput
        {
            Text = new TextInput
            {
                Text = message,
                LanguageCode = "en"
            }
        };

        var response = await sessionClient.DetectIntentAsync(sessionName, queryInput);

        return response.QueryResult.FulfillmentText;
    }
}