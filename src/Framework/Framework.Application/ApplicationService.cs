using Framework.Application.Contracts;

namespace Framework.Application;

/// <summary>
/// Base type for application services. Module services should keep use-case logic here,
/// not in Razor Pages or persistence classes.
/// </summary>
public abstract class ApplicationService : IApplicationService
{
}
