using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

var client = new OllamaApiClient("http://localhost:11434", "qwen3:8b");

var agent = new ChatClientAgent(
    chatClient: client,
    instructions:"Sei un assistente utile e conciso che parla in italiano",
    tools: [AIFunctionFactory.Create(RandomNumber), AIFunctionFactory.Create(WeatherTool.GetWeather)],
    name: "OllamaAgent"
    );

Console.WriteLine("Parla con Ollama (scrivi 'exit' per uscire)");
while (true)
{
    Console.WriteLine("> ");
    var input = Console.ReadLine();
    if (input == "exit") break;

    await foreach(var message in agent.RunStreamingAsync(input))
    {
        if (!string.IsNullOrEmpty(message.Text))
            Console.WriteLine(message.Text);
    }
    Console.WriteLine();
}

static int RandomNumber() {return 12;}

static class WeatherTool
{
    public static string GetWeather(string location)
    {
        return $"Il meteo a {location} è soleggiato con temperatura di 25°C";
    }
}