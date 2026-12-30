using Sabakize.Loading;

namespace Sabakize.Tests;

public class SolutionLoaderTests
{
    [Fact]
    public async Task LayerViolation_LoadsProjectsAndReferences()
    {
        using var loader = new SolutionLoader();

        var solution = await loader.LoadAsync(
            Fixture.Solution("LayerViolation"),
            TestContext.Current.CancellationToken);

        Assert.Empty(loader.Errors);
        Assert.Equal(2, solution.Projects.Count());

        var domain = Assert.Single(solution.Projects, p => p.Name == "LayerViolation.Domain");
        var reference = Assert.Single(domain.ProjectReferences);

        Assert.Equal(
            "LayerViolation.Infrastructure",
            solution.GetProject(reference.ProjectId)!.Name);
    }
}