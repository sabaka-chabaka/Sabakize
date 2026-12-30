using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace Sabakize.Loading;

internal sealed class SolutionLoader : IDisposable
{
    readonly MSBuildWorkspace _workspace = MSBuildWorkspace.Create();
    readonly List<string> _errors = [];

    public List<string> Errors => _errors;
    
    public void Dispose() =>  _workspace.Dispose();

    public async Task<Solution> LoadAsync(string path, CancellationToken ct = default)
    {
        using var registration = _workspace.RegisterWorkspaceFailedHandler(e =>
        {
            if (e.Diagnostic.Kind == WorkspaceDiagnosticKind.Failure)
                _errors.Add(e.Diagnostic.Message);
        });

        return await _workspace.OpenSolutionAsync(path, cancellationToken: ct);
    } 
}