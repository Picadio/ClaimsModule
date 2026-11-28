using ClaimsModule.Application;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ClaimsModule.IntegrationTests.Application;

public sealed class HandlerRegistrationTests
{
    [Fact]
    public void EachRequestHasItsOwnHandler()
    {
        var handlers = new ServiceCollection().AddClaimsApplication()
            .Where(service => service.ServiceType.IsGenericType &&
                service.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
            .ToArray();

        Assert.NotEmpty(handlers);
        Assert.All(handlers.GroupBy(handler => handler.ServiceType), group => Assert.Single(group));
        Assert.All(handlers.GroupBy(handler => handler.ImplementationType), group => Assert.Single(group));
    }
}
