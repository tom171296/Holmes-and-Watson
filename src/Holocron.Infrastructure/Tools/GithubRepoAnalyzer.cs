using System.ComponentModel;
using Holocron.Core.Features.VulnerabilityAssessment.Tools;

namespace Holocron.Infrastructure.Tools;

internal sealed class GithubRepoAnalyzerFactory : RepoAnalyzerFactory
{
    internal override RepoAnalyzer Create()
    {
        return new GithubRepoAnalyzer();
    }
}

internal sealed class GithubRepoAnalyzer : RepoAnalyzer
{
    [Description("Analyzes a GitHub repository for exploitable code patterns.")]
    public Task<RepoAnalyzerResult> AnalyzeRepositoryAsync()
    {
        // TODO implement github graphql api to analyze repository for exploitable code patterns
        return Task.FromResult(new RepoAnalyzerResult());
    }
}
