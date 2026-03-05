using FluentAssertions;
using SwitchPost.Errors;

namespace SwitchPost.Tests;

public class ErrorTests
{
	[Fact]
	public void SwitchPostException_Is_Base()
	{
		var ex = new SwitchPostException("test");
		ex.Should().BeAssignableTo<Exception>();
		ex.Message.Should().Be("test");
	}

	[Fact]
	public void ApiException_Carries_Rfc7807_Fields()
	{
		var ex = new ApiException(418, "about:blank", "I'm a teapot", "I'm a teapot", null, null);
		ex.Should().BeAssignableTo<SwitchPostException>();
		ex.StatusCode.Should().Be(418);
		ex.ErrorType.Should().Be("about:blank");
		ex.Title.Should().Be("I'm a teapot");
	}

	[Theory]
	[InlineData(400, typeof(BadRequestException))]
	[InlineData(401, typeof(AuthenticationException))]
	[InlineData(403, typeof(PermissionDeniedException))]
	[InlineData(404, typeof(NotFoundException))]
	[InlineData(409, typeof(ConflictException))]
	[InlineData(422, typeof(UnprocessableEntityException))]
	[InlineData(429, typeof(RateLimitException))]
	[InlineData(500, typeof(InternalServerException))]
	public void BuildApiError_Maps_Status_Codes(int status, Type expectedType)
	{
		var ex = ApiException.Build(status, "about:blank", "Title", "detail", null, null);
		ex.Should().BeOfType(expectedType);
		ex.StatusCode.Should().Be(status);
	}

	[Fact]
	public void BuildApiError_Falls_Back_For_Unknown_Status()
	{
		var ex = ApiException.Build(503, "about:blank", "Service Unavailable", "unavailable", null, null);
		ex.Should().BeOfType<ApiException>();
		ex.Should().NotBeOfType<InternalServerException>();
		ex.StatusCode.Should().Be(503);
	}

	[Fact]
	public void UnprocessableEntityException_Has_Error_Details()
	{
		var details = new List<ErrorDetail> { new("body.name", "Name is required", null) };
		var ex = new UnprocessableEntityException("about:blank", "Unprocessable", "invalid", null, details);
		ex.Errors.Should().HaveCount(1);
		ex.Errors![0].Location.Should().Be("body.name");
	}
}
