using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Holocron.Core.Services;

internal abstract class AIAgentFactory
{
    internal abstract AIAgent Create(
        string instructions,
        List<AITool> tools
    );
}