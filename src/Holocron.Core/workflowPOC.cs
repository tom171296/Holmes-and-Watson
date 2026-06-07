using System.Text.Json.Serialization;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace Holocron.Core;

public class AgentPOC
{   

    private static Func<object?, bool> GetCondition(string expectedResult) =>
        detectionResult => detectionResult is testClientResponse result && result.response == expectedResult;


    private static ChatClientAgent getTestChatClient(IChatClient chatClient) => 
        new (chatClient, new ChatClientAgentOptions
        {
            ChatOptions = new ChatOptions
            {
                Instructions = "You are a helpful assistant that helps to build and run workflows. You will be given a workflow definition and you need to execute it. You can ask for more information if needed.",
                ResponseFormat = ChatResponseFormat.ForJsonSchema<testClientResponse>()
            }
        });


    public async void Run()
    {
        var chatClient = new OllamaApiClient("http://localhost:11434");
        var testExec = new Test(getTestChatClient(chatClient));

        var workflow = new WorkflowBuilder(testExec);
        workflow.AddEdge(testExec, testExec, condition: GetCondition("test"));

        workflow.Build();
    }   
}

public class testClientResponse
{
    [JsonPropertyName("response")]
    public required string response { get; set; }
}

internal sealed partial class Test : Executor
{
    private readonly AIAgent _testAgent;

    public Test(AIAgent testAgent) : base("testAgentExecutor")
    {
        _testAgent = testAgent;
    }

    [MessageHandler]
    public async ValueTask<testClientResponse> HandleAsync(ChatMessage message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        await _testAgent.RunAsync();
        return new testClientResponse { response = "test" };
    }

    protected override ProtocolBuilder ConfigureProtocol(ProtocolBuilder protocolBuilder)
    {
        return protocolBuilder;
    }
}
