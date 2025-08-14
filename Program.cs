using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

if (string.IsNullOrWhiteSpace(config["ModelName"]) ||
    string.IsNullOrWhiteSpace(config["OpenAIKey"]))
{
  Console.WriteLine("Please set the ModelName and OpenAIKey in your user secrets.");
  return;
}

string model = config["ModelName"]!;
string key = config["OpenAIKey"]!;

// Directly construct ChatClient (simplest)
ChatClient client = new(model: model, apiKey: key);

List<ChatMessage> chatHistory = new()
{
    new SystemChatMessage("""
      You are a friendly hiking enthusiast who helps people discover fun hikes in their area.
      You introduce yourself when first saying hello.
      When helping people out, you always ask them for this information
      to inform the hiking recommendation you provide:

      1. The location where they would like to hike
      2. What hiking intensity they are looking for

      You will then provide three suggestions for nearby hikes that vary in length
      after you get that information. You will also share an interesting fact about
      the local nature on the hikes when making a recommendation. At the end of your
      response, ask if there is anything else you can help with.
    """)
};

while (true)
{
  Console.WriteLine("Your prompt:");
  string? userPrompt = Console.ReadLine();
  if (string.IsNullOrWhiteSpace(userPrompt)) continue;

  chatHistory.Add(new UserChatMessage(userPrompt));

  Console.WriteLine("AI Response:");
  var stream = client.CompleteChatStreamingAsync(chatHistory);

  string response = "";
  await foreach (var update in stream)
  {
    if (update.ContentUpdate.Count > 0)
    {
      var text = update.ContentUpdate[0].Text;
      Console.Write(text);
      response += text;
    }
  }
  chatHistory.Add(new AssistantChatMessage(response));
  Console.WriteLine();
}
