using FluentAssertions;
using Reqnroll;
using SwitchPost.Errors;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class ErrorSteps(E2EContext ctx)
{
    [Then(@"the error response should have a ""([^""]*)"" of (\d+)")]
    public void ThenTheErrorResponseShouldHaveFieldOfInt(string field, int value)
    {
        ctx.ErrorResponse.Should().ContainKey(field);
        Convert.ToInt32(ctx.ErrorResponse[field]).Should().Be(value);
    }

    [Then(@"the error response should have a ""([^""]*)"" string")]
    public void ThenTheErrorResponseShouldHaveFieldString(string field)
    {
        ctx.ErrorResponse.Should().ContainKey(field);
        ctx.ErrorResponse[field].Should().NotBeNull();
        ctx.ErrorResponse[field].Should().BeOfType<string>();
    }

    [Then(@"the error response should have a ""([^""]*)"" integer")]
    public void ThenTheErrorResponseShouldHaveFieldInteger(string field)
    {
        ctx.ErrorResponse.Should().ContainKey(field);
        ctx.ErrorResponse[field].Should().NotBeNull();
    }

    [Then(@"the error response should have an ""([^""]*)"" array")]
    public void ThenTheErrorResponseShouldHaveFieldArray(string field)
    {
        ctx.ErrorResponse.Should().ContainKey(field);
    }

    [Then(@"the errors array should reference the ""([^""]*)"" field")]
    public void ThenTheErrorsArrayShouldReferenceField(string fieldName)
    {
        ctx.ErrorResponse.Should().ContainKey("errors");
        var errors = ctx.ErrorResponse["errors"] as IReadOnlyList<ErrorDetail>;
        errors.Should().NotBeNull();
        errors!.Any(e =>
            (e.Location?.Contains(fieldName, StringComparison.OrdinalIgnoreCase) ?? false) ||
            e.Message.Contains(fieldName, StringComparison.OrdinalIgnoreCase)
        ).Should().BeTrue($"Expected errors array to reference '{fieldName}'");
    }
}
