using FluentAssertions;

namespace SwitchPost.Tests;

public class ClientTests
{
	[Fact]
	public void Throws_If_No_Auth()
	{
		var act = () => new SwitchPostClient(new SwitchPostClientOptions { BaseUrl = "https://example.com" });
		act.Should().Throw<ArgumentException>().WithMessage("*authentication*");
	}

	[Fact]
	public void Throws_If_No_BaseUrl()
	{
		var act = () => new SwitchPostClient(new SwitchPostClientOptions { ApiKey = "sp_test_123" });
		act.Should().Throw<ArgumentException>().WithMessage("*base URL*");
	}

	[Fact]
	public void Accepts_ApiKey_Auth()
	{
		var client = new SwitchPostClient(new SwitchPostClientOptions
		{
			BaseUrl = "https://example.com", ApiKey = "sp_test_123",
		});
		client.Should().NotBeNull();
	}

	[Fact]
	public void Accepts_AccessToken_Auth()
	{
		var client = new SwitchPostClient(new SwitchPostClientOptions
		{
			BaseUrl = "https://example.com", AccessToken = "jwt_token",
		});
		client.Should().NotBeNull();
	}

	[Fact]
	public void Strips_Trailing_Slashes_From_BaseUrl()
	{
		var options = SwitchPostClientOptions.Resolve(new SwitchPostClientOptions
		{
			BaseUrl = "https://example.com///", ApiKey = "sp_test_123",
		});
		options.BaseUrl.Should().Be("https://example.com");
	}

	[Fact]
	public void Exposes_All_Resources()
	{
		var client = new SwitchPostClient(new SwitchPostClientOptions
		{
			BaseUrl = "https://example.com", ApiKey = "sp_test_123",
		});
		client.Tasks.Should().NotBeNull();
		client.Triggers.Should().NotBeNull();
		client.Runs.Should().NotBeNull();
		client.Attempts.Should().NotBeNull();
		client.Results.Should().NotBeNull();
		client.Webhooks.Should().NotBeNull();
		client.Principals.Should().NotBeNull();
		client.Bindings.Should().NotBeNull();
		client.Settings.Should().NotBeNull();
		client.Admin.Should().NotBeNull();
	}

	[Fact]
	public void Convenience_Constructor_From_ApiKey()
	{
		Environment.SetEnvironmentVariable("SWITCHPOST_API_URL", "https://example.com");
		try
		{
			var client = new SwitchPostClient("sp_test_key");
			client.Should().NotBeNull();
		}
		finally { Environment.SetEnvironmentVariable("SWITCHPOST_API_URL", null); }
	}
}
