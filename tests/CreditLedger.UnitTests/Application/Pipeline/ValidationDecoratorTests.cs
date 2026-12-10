using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Application.Pipeline;
using CreditLedger.Domain.Common;
using NSubstitute;
using Shouldly;

namespace CreditLedger.UnitTests.Application.Pipeline;

public sealed class ValidationDecoratorTests
{
    private const string Request = "request";

    private static readonly Error FirstError = Error.Validation("test.first", "First problem.");
    private static readonly Error SecondError = Error.Validation("test.second", "Second problem.");

    private readonly IRequestHandler<string, int> _inner = Substitute.For<IRequestHandler<string, int>>();

    [Fact]
    public async Task HandleAsync_WhenValidatorsPass_CallsTheHandler()
    {
        _inner.HandleAsync(Request, Arg.Any<CancellationToken>()).Returns(Result<int>.Success(42));
        var decorator = Decorate(ValidatorReturning());

        var result = await decorator.HandleAsync(Request, CancellationToken.None);

        result.Value.ShouldBe(42);
    }

    [Fact]
    public async Task HandleAsync_WhenAValidatorFails_ReturnsItsErrorsWithoutCallingTheHandler()
    {
        var decorator = Decorate(ValidatorReturning(FirstError));

        var result = await decorator.HandleAsync(Request, CancellationToken.None);

        result.Errors.ShouldBe([FirstError]);
        await _inner.DidNotReceive().HandleAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithSeveralValidators_ReportsEveryError()
    {
        var decorator = Decorate(ValidatorReturning(FirstError), ValidatorReturning(), ValidatorReturning(SecondError));

        var result = await decorator.HandleAsync(Request, CancellationToken.None);

        result.Errors.ShouldBe([FirstError, SecondError]);
    }

    private ValidationDecorator<string, int> Decorate(params IValidator<string>[] validators) =>
        new(_inner, validators);

    private static IValidator<string> ValidatorReturning(params Error[] errors)
    {
        var validator = Substitute.For<IValidator<string>>();
        validator.Validate(Request).Returns(errors);
        return validator;
    }
}
