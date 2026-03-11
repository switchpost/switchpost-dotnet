using FluentAssertions;
using Reqnroll;
using SwitchPost.Errors;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class CommonSteps(E2EContext ctx)
{
    [Then(@"the response status should be (\d+)")]
    public void ThenTheResponseStatusShouldBe(int status)
    {
        ctx.LastStatusCode.Should().Be(status);
    }
}
