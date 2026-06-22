using Holocron.Core.Services;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI.Workflows;
using Holocron.Core.Models;

namespace Holocron.Infrastructure.Services;

internal sealed class OllamaAgentFactory : AIAgentFactory
{
    private readonly Uri _ollamaApiUri;

    internal OllamaAgentFactory(Uri ollamaApiUri) : base()
    {
        _ollamaApiUri = ollamaApiUri;
    }

    internal override AIAgent Create(string instructions, List<AITool> tools)
    {
        return new OllamaChatClient(_ollamaApiUri, "qwen3")
            .AsAIAgent(
                options : new ChatClientAgentOptions()
                {
                    Name = "OllamaAgent",
                    ChatOptions = new()
                    {
                        Instructions = instructions,
                        ResponseFormat = ChatResponseFormat.ForJsonSchema(AIJsonUtilities.CreateJsonSchema(typeof(ExploitabilityResult))),
                        Tools = tools,
                    },
                    AIContextProviders = [
                        
                    ]
                }
            )
            .AsBuilder()
            .UseOpenTelemetry()
            .Build();
    }
}