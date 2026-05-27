using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Validation;

public interface IStartupValidator
{
    void Validate();
}

public static class StartupValidationExtensions
{
    public static void ValidateDependencies(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var validators = scope.ServiceProvider.GetServices<IStartupValidator>();
        foreach (var validator in validators)
        {
            validator.Validate();
        }
    }
}
