// Copyright 2026 SwitchPost Authors
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using FluentAssertions;
using Reqnroll;
using SwitchPost.Models;
using SwitchPost.Pagination;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class PrincipalSteps(E2EContext ctx)
{
    private string? _originalApiKey;

    // --- Create ---

    [When(@"I create a principal with the following properties:")]
    public async System.Threading.Tasks.Task WhenICreateAPrincipal(DataTable table)
    {
        var props = Helpers.ParseTable(table);

        // Save first principal ID before creating another
        if (ctx.Principal != null && ctx.SecondPrincipal == null)
        {
            // Track for "another principal" pattern
        }

        var createParams = new CreatePrincipalParams
        {
            Type = props.GetValueOrDefault("type", "api_key"),
            Name = props.GetValueOrDefault("name", "e2e-principal-" + Guid.NewGuid().ToString("N")[..8]),
            Email = props.GetValueOrDefault("email", null!),
            ExpiresAt = props.GetValueOrDefault("expires_at", null!),
            OauthProvider = props.GetValueOrDefault("oauth_provider", null!),
            OauthSubject = props.GetValueOrDefault("oauth_subject", null!),
        };

        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.CreateAsync(createParams), 201);
        if (resp != null)
        {
            ctx.PrincipalResponse = resp;
            ctx.Principal = resp.Principal;
            ctx.PrincipalId = resp.Principal.Id;
            ctx.ReturnedApiKey = resp.ApiKey;
            ctx.CreatedPrincipalIds.Add(resp.Principal.Id);
        }
    }

    // --- Read ---

    [When(@"I get the principal by its ID")]
    public async System.Threading.Tasks.Task WhenIGetThePrincipalById()
    {
        var principal = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.GetAsync(ctx.PrincipalId!));
        if (principal != null) ctx.Principal = principal;
    }

    [When(@"I get a principal with ID ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIGetAPrincipalWithId(string principalId)
    {
        var principal = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.GetAsync(principalId));
        if (principal != null) ctx.Principal = principal;
    }

    // --- Delete ---

    [When(@"I delete the principal$")]
    public async System.Threading.Tasks.Task WhenIDeleteThePrincipal()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.DeleteAsync(ctx.PrincipalId!), 204);
        ctx.CreatedPrincipalIds.Remove(ctx.PrincipalId!);
    }

    [When(@"I delete a principal with ID ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteAPrincipalWithId(string principalId)
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.DeleteAsync(principalId), 204);
        ctx.CreatedPrincipalIds.Remove(principalId);
    }

    [When(@"I delete the principal using the original client")]
    public async System.Threading.Tasks.Task WhenIDeleteThePrincipalUsingOriginalClient()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.DeleteAsync(ctx.PrincipalId!), 204);
        ctx.CreatedPrincipalIds.Remove(ctx.PrincipalId!);
    }

    [When(@"I delete the new principal")]
    public async System.Threading.Tasks.Task WhenIDeleteTheNewPrincipal()
    {
        ctx.SecondPrincipalId.Should().NotBeNull();
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.DeleteAsync(ctx.SecondPrincipalId!), 204);
        ctx.CreatedPrincipalIds.Remove(ctx.SecondPrincipalId!);
    }

    [When(@"I delete all principals with name prefix ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteAllPrincipalsWithPrefix(string prefix)
    {
        var page = await ctx.Client.Principals.ListAsync(new ListParams { Limit = 200 });
        foreach (var principal in page.Items)
        {
            if (principal.Name.StartsWith(prefix))
            {
                try
                {
                    await ctx.Client.Principals.DeleteAsync(principal.Id);
                    ctx.CreatedPrincipalIds.Remove(principal.Id);
                }
                catch { }
            }
        }
        ctx.LastStatusCode = 200;
    }

    // --- Rotate ---

    [When(@"I save the original API key")]
    public void WhenISaveTheOriginalApiKey()
    {
        ctx.ReturnedApiKey.Should().NotBeNull();
        _originalApiKey = ctx.ReturnedApiKey;
    }

    [When(@"I rotate the API key for the principal")]
    public async System.Threading.Tasks.Task WhenIRotateTheApiKey()
    {
        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.RotateKeyAsync(ctx.PrincipalId!));
        if (resp != null)
        {
            ctx.PrincipalResponse = resp;
            ctx.ReturnedApiKey = resp.ApiKey;
        }
    }

    // --- Alternate client ---

    [When(@"I create a new client using the returned API key")]
    public void WhenICreateNewClientUsingReturnedKey()
    {
        ctx.ReturnedApiKey.Should().NotBeNull();
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        ctx.AlternateClient = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = ctx.ReturnedApiKey,
        });
    }

    [When(@"I create a new client using the original API key")]
    public void WhenICreateNewClientUsingOriginalKey()
    {
        _originalApiKey.Should().NotBeNull();
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        ctx.AlternateClient = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = _originalApiKey,
        });
    }

    // --- List ---

    [When(@"I list principals with limit (\d+) and offset (\d+)")]
    public async System.Threading.Tasks.Task WhenIListPrincipalsWithLimitAndOffset(int limit, int offset)
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.ListAsync(new ListParams { Limit = limit, Offset = offset }));
        if (page != null) ctx.PrincipalList = page;
    }

    [When(@"I list principals")]
    public async System.Threading.Tasks.Task WhenIListPrincipals()
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.ListAsync());
        if (page != null) ctx.PrincipalList = page;
    }

    // --- Principal assertions ---

    [Then(@"the response should include a ""principal"" object")]
    public void ThenResponseShouldIncludePrincipalObject()
    {
        ctx.PrincipalResponse.Should().NotBeNull();
        ctx.PrincipalResponse!.Principal.Should().NotBeNull();
    }

    [Then(@"the principal should have a ""([^""]*)"" prefixed ID")]
    public void ThenThePrincipalShouldHavePrefixedId(string prefix)
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.Id.Should().StartWith(prefix);
    }

    [Then(@"the principal name should be ""([^""]*)""")]
    public void ThenThePrincipalNameShouldBe(string expected)
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.Name.Should().Be(expected);
    }

    [Then(@"the principal type should be ""([^""]*)""")]
    public void ThenThePrincipalTypeShouldBe(string expected)
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.Type.Should().Be(expected);
    }

    [Then(@"the principal email should be ""([^""]*)""")]
    public void ThenThePrincipalEmailShouldBe(string expected)
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.Email.Should().Be(expected);
    }

    [Then(@"the principal should have audit timestamps")]
    public void ThenThePrincipalShouldHaveAuditTimestamps()
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.Audit.Should().NotBeNull();
        ctx.Principal.Audit.CreatedAt.Should().NotBeNullOrEmpty();
        ctx.Principal.Audit.CreatedBy.Should().NotBeNullOrEmpty();
    }

    [Then(@"the response should include an ""api_key"" string")]
    public void ThenResponseShouldIncludeApiKeyString()
    {
        ctx.PrincipalResponse.Should().NotBeNull();
        ctx.PrincipalResponse!.ApiKey.Should().NotBeNullOrEmpty();
    }

    [Then(@"the principal should have a key_prefix")]
    public void ThenThePrincipalShouldHaveKeyPrefix()
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.KeyPrefix.Should().NotBeNullOrEmpty();
    }

    [Then(@"the principal expires_at should be present")]
    public void ThenThePrincipalExpiresAtShouldBePresent()
    {
        ctx.Principal.Should().NotBeNull();
        ctx.Principal!.ExpiresAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the new API key should differ from the original API key")]
    public void ThenTheNewApiKeyShouldDiffer()
    {
        ctx.ReturnedApiKey.Should().NotBeNull();
        _originalApiKey.Should().NotBeNull();
        ctx.ReturnedApiKey.Should().NotBe(_originalApiKey);
    }

    // --- Principal list assertions ---

    [Then(@"the principal list should have an ""items"" array")]
    public void ThenThePrincipalListShouldHaveItemsArray()
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Items.Should().NotBeNull();
    }

    [Then(@"the principal list should have a ""total"" count of at least (\d+)")]
    public void ThenThePrincipalListTotalAtLeast(int min)
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Total.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the principal list should have a ""total"" count")]
    public void ThenThePrincipalListShouldHaveTotalCount()
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Total.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the principal list should have an ""offset"" value")]
    public void ThenThePrincipalListShouldHaveOffsetValue()
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Offset.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the principal list should have a ""limit"" value")]
    public void ThenThePrincipalListShouldHaveLimitValue()
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Limit.Should().BeGreaterThan(0);
    }

    [Then(@"the principal list ""limit"" should be (\d+)")]
    public void ThenThePrincipalListLimitShouldBe(int expected)
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Limit.Should().Be(expected);
    }

    [Then(@"the principal list ""offset"" should be (\d+)")]
    public void ThenThePrincipalListOffsetShouldBe(int expected)
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Offset.Should().Be(expected);
    }

    [Then(@"the principal list ""items"" should contain at most (\d+) principals")]
    public void ThenThePrincipalListItemsAtMost(int max)
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Items.Count.Should().BeLessThanOrEqualTo(max);
    }

    [Then(@"the principal list ""items"" should contain at least (\d+) principal")]
    public void ThenThePrincipalListItemsAtLeast(int min)
    {
        ctx.PrincipalList.Should().NotBeNull();
        ctx.PrincipalList!.Items.Count.Should().BeGreaterThanOrEqualTo(min);
    }
}
