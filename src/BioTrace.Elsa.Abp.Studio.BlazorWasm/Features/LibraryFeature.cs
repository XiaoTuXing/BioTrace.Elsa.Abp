using Elsa.Studio.Contracts;

namespace BioTrace.Elsa.Abp.Studio.Features;

/// <summary>
/// Registering an <see cref="IFeature"/> makes the Elsa Studio shell add this assembly to the router's
/// additional assemblies, which is what exposes the /library/* pages.
/// </summary>
public class LibraryFeature : IFeature
{
    public ValueTask InitializeAsync(CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
}
