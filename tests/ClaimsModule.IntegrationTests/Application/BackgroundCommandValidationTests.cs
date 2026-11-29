using ClaimsModule.Application;
using ClaimsModule.Application.Claims.Commands.DetectClaimSlaBreach;
using ClaimsModule.Application.Reserves;
using ClaimsModule.Application.Reserves.Commands.DispatchReservePosting;
using ClaimsModule.Application.Reserves.Commands.FinishReservePosting;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ClaimsModule.IntegrationTests.Application;

public sealed class BackgroundCommandValidationTests
{
    private static readonly ReservePostingTarget ValidTarget =
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), $"Reserve:{Guid.NewGuid()}:Change:1");

    [Fact]
    public async Task SlaDetectionRequiresClaimTimestampAndCorrelation()
    {
        await AssertRejected(new DetectClaimSlaBreachCommand(Guid.Empty, default, Guid.Empty),
            "ClaimId", "Now", "CorrelationId");

        await AssertAccepted(new DetectClaimSlaBreachCommand(Guid.NewGuid(), DateTimeOffset.UtcNow, Guid.NewGuid()));
    }

    [Fact]
    public async Task PostingDispatchRequiresACompleteTarget()
    {
        await AssertRejected(new DispatchReservePostingCommand(null!), "Target");
        await AssertRejected(new DispatchReservePostingCommand(new ReservePostingTarget(Guid.Empty, Guid.Empty, Guid.Empty, " ")),
            "Target.OrganizationId", "Target.ClaimId", "Target.TransactionId", "Target.PostingKey");

        await AssertAccepted(new DispatchReservePostingCommand(ValidTarget));
    }

    [Fact]
    public async Task PostingCompletionRequiresATargetAndJobId()
    {
        await AssertRejected(new FinishReservePostingCommand(null!, " "), "Target", "JobId");
        await AssertRejected(new FinishReservePostingCommand(ValidTarget with { PostingKey = "" }, "1"),
            "Target.PostingKey");

        await AssertAccepted(new FinishReservePostingCommand(ValidTarget, "1"));
        await AssertAccepted(new FinishReservePostingCommand(ValidTarget, "1", "Terminal failure."));
    }

    private static async Task AssertRejected<TCommand>(TCommand command, params string[] expectedProperties)
        where TCommand : IRequest<bool>
    {
        using var provider = new ServiceCollection().AddClaimsApplication().BuildServiceProvider();
        using var scope = provider.CreateScope();
        var pipeline = Assert.Single(scope.ServiceProvider.GetServices<IPipelineBehavior<TCommand, bool>>());
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            pipeline.Handle(command, _ => throw new InvalidOperationException("Invalid command reached the handler."),
                CancellationToken.None));

        Assert.Equal(expectedProperties.Order(), exception.Errors.Select(error => error.PropertyName).Order());
    }

    private static async Task AssertAccepted<TCommand>(TCommand command) where TCommand : IRequest<bool>
    {
        using var provider = new ServiceCollection().AddClaimsApplication().BuildServiceProvider();
        using var scope = provider.CreateScope();
        var pipeline = Assert.Single(scope.ServiceProvider.GetServices<IPipelineBehavior<TCommand, bool>>());

        Assert.True(await pipeline.Handle(command, _ => Task.FromResult(true), CancellationToken.None));
    }
}
