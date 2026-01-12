using System.ComponentModel;
using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

var client = new OllamaApiClient("http://localhost:11434", "qwen3:8b");

var chatClient = new ChatClientAgent(
    chatClient: client,
    instructions:"Sei un assistente utile e conciso che parla in italiano",
    tools: [AIFunctionFactory.Create(RandomNumber), AIFunctionFactory.Create(WeatherTool.GetWeather)],
    name: "OllamaAgent"
    );

var agent = chatClient.AsBuilder().Use(FunctionCallMiddleware).Build();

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

// Middleware
async ValueTask<object?> FunctionCallMiddleware(AIAgent callingAgent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
{
    StringBuilder functionCallDetails = new();
    functionCallDetails.Append($"- Tool Call: '{context.Function.Name}'");
    if (context.Arguments.Count > 0)
    {
        functionCallDetails.Append($" (Args: {string.Join(",", context.Arguments.Select(x => $"[{x.Key} = {x.Value}]"))}");
    }
    Console.WriteLine(functionCallDetails.ToString());
    return await next(context, cancellationToken);
}

// Tools
static int RandomNumber() {return 12;}

[Description("Get the weather for a given location")]
static class WeatherTool
{
    public static string GetWeather(string location)
    {
        return $"Il meteo a {location} è soleggiato con temperatura di 25°C";
    }
}