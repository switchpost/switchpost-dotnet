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

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class BindingSteps(E2EContext ctx)
{
    // --- Create ---

    [When(@"I create a binding for the principal with the following properties:")]
    public async System.Threading.Tasks.Task WhenICreateABinding(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreateBindingParams
        {
            Role = props["role"],
            ResourceType = props["resource_type"],
            ResourceId = Helpers.SubstitutePlaceholders(props["resource_id"], ctx),
        };

        var binding = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Bindings.CreateAsync(ctx.PrincipalId!, createParams), 201);
        if (binding != null)
        {
            ctx.Binding = binding;
            ctx.BindingId = binding.Id;
            ctx.CreatedBindingIds.Add(binding.Id);
        }
    }

    // --- List ---

    [When(@"I list bindings for the principal$")]
    public async System.Threading.Tasks.Task WhenIListBindingsForThePrincipal()
    {
        var bindings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Bindings.ListAsync(ctx.PrincipalId!));
        if (bindings != null) ctx.BindingList = bindings;
    }

    [When(@"I list bindings for the new principal")]
    public async System.Threading.Tasks.Task WhenIListBindingsForTheNewPrincipal()
    {
        ctx.SecondPrincipalId.Should().NotBeNull();
        var bindings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Bindings.ListAsync(ctx.SecondPrincipalId!));
        if (bindings != null) ctx.BindingList = bindings;
    }

    // --- Delete ---

    [When(@"I delete the binding by its ID")]
    public async System.Threading.Tasks.Task WhenIDeleteTheBinding()
    {
        ctx.BindingId.Should().NotBeNull();
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Bindings.DeleteAsync(ctx.BindingId!), 204);
        ctx.CreatedBindingIds.Remove(ctx.BindingId!);
    }

    [When(@"I delete a binding with ID ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteABindingWithId(string bindingId)
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Bindings.DeleteAsync(bindingId), 204);
        ctx.CreatedBindingIds.Remove(bindingId);
    }

    [When(@"I delete all bindings for the principal")]
    public async System.Threading.Tasks.Task WhenIDeleteAllBindingsForThePrincipal()
    {
        var bindings = await ctx.Client.Bindings.ListAsync(ctx.PrincipalId!);
        foreach (var binding in bindings)
        {
            try
            {
                await ctx.Client.Bindings.DeleteAsync(binding.Id);
                ctx.CreatedBindingIds.Remove(binding.Id);
            }
            catch { }
        }
        ctx.LastStatusCode = 200;
    }

    // --- Binding assertions ---

    [Then(@"the binding should have a ""([^""]*)"" prefixed ID")]
    public void ThenTheBindingShouldHavePrefixedId(string prefix)
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.Id.Should().StartWith(prefix);
    }

    [Then(@"the binding role should be ""([^""]*)""")]
    public void ThenTheBindingRoleShouldBe(string expected)
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.Role.Should().Be(expected);
    }

    [Then(@"the binding resource_type should be ""([^""]*)""")]
    public void ThenTheBindingResourceTypeShouldBe(string expected)
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.ResourceType.Should().Be(expected);
    }

    [Then(@"the binding resource_id should be ""([^""]*)""")]
    public void ThenTheBindingResourceIdShouldBe(string expected)
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.ResourceId.Should().Be(expected);
    }

    [Then(@"the binding resource_id should match the task ID")]
    public void ThenTheBindingResourceIdShouldMatchTaskId()
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.ResourceId.Should().Be(ctx.TaskId);
    }

    [Then(@"the binding principal_id should match the principal ID")]
    public void ThenTheBindingPrincipalIdShouldMatch()
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.PrincipalId.Should().Be(ctx.PrincipalId);
    }

    [Then(@"the binding should have created info with created_at and created_by")]
    public void ThenTheBindingShouldHaveCreatedInfo()
    {
        ctx.Binding.Should().NotBeNull();
        ctx.Binding!.Created.Should().NotBeNull();
        ctx.Binding.Created.CreatedAt.Should().NotBeNullOrEmpty();
        ctx.Binding.Created.CreatedBy.Should().NotBeNullOrEmpty();
    }

    // --- Binding list assertions ---

    [Then(@"the binding list should have an ""items"" array")]
    public void ThenTheBindingListShouldHaveItemsArray()
    {
        ctx.BindingList.Should().NotBeNull();
    }

    [Then(@"the binding list ""items"" should contain at least (\d+) binding")]
    public void ThenTheBindingListItemsAtLeast(int min)
    {
        ctx.BindingList.Should().NotBeNull();
        ctx.BindingList!.Count.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the binding list ""items"" should contain at least (\d+) bindings")]
    public void ThenTheBindingListItemsAtLeastPlural(int min)
    {
        ctx.BindingList.Should().NotBeNull();
        ctx.BindingList!.Count.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the binding list should contain the created binding")]
    public void ThenTheBindingListShouldContainCreatedBinding()
    {
        ctx.BindingList.Should().NotBeNull();
        ctx.BindingId.Should().NotBeNull();
        ctx.BindingList!.Any(b => b.Id == ctx.BindingId).Should().BeTrue();
    }

    [Then(@"the binding list ""items"" should not contain the deleted binding")]
    public void ThenTheBindingListShouldNotContainDeletedBinding()
    {
        ctx.BindingList.Should().NotBeNull();
        ctx.BindingId.Should().NotBeNull();
        ctx.BindingList!.Any(b => b.Id == ctx.BindingId).Should().BeFalse();
    }

    [Then(@"the binding list ""items"" should be empty")]
    public void ThenTheBindingListShouldBeEmpty()
    {
        ctx.BindingList.Should().NotBeNull();
        ctx.BindingList!.Count.Should().Be(0);
    }
}
