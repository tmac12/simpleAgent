# SimpleAgent

A .NET 10.0 console application that demonstrates AI agent capabilities using Microsoft Agents AI framework with Ollama integration.

## Overview

SimpleAgent is a conversational AI agent that runs locally using Ollama. The agent communicates in Italian and has access to custom tools/functions, demonstrating function calling capabilities in an AI-powered chat interface.

## Features

- **Local AI Integration**: Uses Ollama for running AI models locally
- **Function Calling**: Demonstrates AI function/tool calling with custom tools
- **Streaming Responses**: Real-time streaming of agent responses
- **Italian Language Support**: Agent is configured to communicate in Italian
- **Extensible Architecture**: Easy to add new tools and capabilities

## Prerequisites

Before running this project, ensure you have:

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [Ollama](https://ollama.ai/) installed and running locally
- The `qwen3:8b` model pulled in Ollama

### Installing Ollama and Model

```bash
# Install Ollama (visit https://ollama.ai/ for installation instructions)

# Pull the required model
ollama pull qwen3:8b

# Start Ollama (it should run on http://localhost:11434)
ollama serve
```

## Installation

1. Clone the repository:
```bash
git clone <your-repo-url>
cd simpleAgent
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

## Usage

1. Ensure Ollama is running locally on port 11434
2. Run the application:
```bash
dotnet run
```

3. Start chatting with the agent in Italian
4. Type `exit` to quit the application

### Example Conversation

```
Parla con Ollama (scrivi 'exit' per uscire)
> Che tempo fa a Roma?
Il meteo a Roma è soleggiato con temperatura di 25°C

> Dammi un numero casuale
12
```

## Project Structure

- `Program.cs` - Main application entry point and agent configuration
- `simpleAgent.csproj` - Project configuration and dependencies

## Built-in Tools

The agent comes with two example tools:

### RandomNumber
Returns a random number (currently hardcoded to 12 for demonstration).

### GetWeather
Returns weather information for a specified location (mock data for demonstration).

## Configuration

You can customize the agent by modifying `Program.cs`:

- **Ollama Model**: Change the model in the `OllamaApiClient` initialization (line 5)
- **Instructions**: Modify the agent's behavior by changing the `instructions` parameter (line 9)
- **Tools**: Add or remove tools in the `tools` array (line 10)
- **Ollama URL**: Update the Ollama server URL if running on a different host/port

## Dependencies

- **Microsoft.Agents.AI** (1.0.0-preview.260108.1) - Microsoft's AI agents framework
- **OllamaSharp** (5.4.12) - .NET client for Ollama

## Technology Stack

- .NET 10.0
- Microsoft Agents AI Framework
- Ollama (qwen3:8b model)
- OllamaSharp

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

[MIT License](LICENSE) - Add your preferred license

## Acknowledgments

- Built with [Microsoft Agents AI](https://github.com/microsoft/agents)
- Powered by [Ollama](https://ollama.ai/)
- Uses [OllamaSharp](https://github.com/awaescher/OllamaSharp)
