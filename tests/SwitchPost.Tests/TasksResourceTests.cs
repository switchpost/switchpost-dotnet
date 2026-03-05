using System.Net;
using FluentAssertions;
using SwitchPost.Errors;
using SwitchPost.Tests.Helpers;

namespace SwitchPost.Tests;

public class TasksResourceTests
{
	[Fact]
	public async System.Threading.Tasks.Task List_Returns_Page_Of_Tasks()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.OK, Fixtures.WireOffsetList([Fixtures.WireTask()]));
		var client = Fixtures.CreateClient(handler);

		var result = await client.Tasks.ListAsync();
		result.Items.Should().HaveCount(1);
		result.Items[0].Id.Should().Be("tsk_4K7fR9pLm2nQwXvY8cJH3");
		result.Items[0].Name.Should().Be("send-email");
		result.Items[0].EndpointUrl.Should().Be("https://example.com/api/send-email");
		result.Items[0].TimeoutMs.Should().Be(30000);
		result.Items[0].RetryPolicy.MaxAttempts.Should().Be(3);
	}

	[Fact]
	public async System.Threading.Tasks.Task Get_Returns_Single_Task()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.OK, Fixtures.WireTask());
		var client = Fixtures.CreateClient(handler);

		var task = await client.Tasks.GetAsync("tsk_4K7fR9pLm2nQwXvY8cJH3");
		task.Id.Should().Be("tsk_4K7fR9pLm2nQwXvY8cJH3");
		handler.Calls.Should().HaveCount(1);
		handler.Calls[0].Method.Should().Be(HttpMethod.Get);
		handler.Calls[0].Uri!.PathAndQuery.Should().Contain("/tasks/tsk_4K7fR9pLm2nQwXvY8cJH3");
	}

	[Fact]
	public async System.Threading.Tasks.Task Get_Throws_NotFoundException_On_404()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.NotFound, Fixtures.WireError(404, "Not Found", "Task not found"));
		var client = Fixtures.CreateClient(handler);

		var act = () => client.Tasks.GetAsync("tsk_nonexistent");
		await act.Should().ThrowAsync<NotFoundException>();
	}

	[Fact]
	public async System.Threading.Tasks.Task Create_Sends_POST_With_Body()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.Created, Fixtures.WireTask(new() { ["name"] = "new-task" }));
		var client = Fixtures.CreateClient(handler);

		var task = await client.Tasks.CreateAsync(new Models.CreateTaskParams
		{
			Name = "new-task", EndpointUrl = "https://example.com/api/new",
		});
		task.Name.Should().Be("new-task");
		handler.Calls[0].Method.Should().Be(HttpMethod.Post);
		handler.Calls[0].Body.Should().Contain("\"name\":\"new-task\"");
		handler.Calls[0].Body.Should().Contain("\"endpoint_url\":\"https://example.com/api/new\"");
	}

	[Fact]
	public async System.Threading.Tasks.Task Delete_Sends_DELETE_And_Returns_Void()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.NoContent);
		var client = Fixtures.CreateClient(handler);

		await client.Tasks.DeleteAsync("tsk_4K7fR9pLm2nQwXvY8cJH3");
		handler.Calls[0].Method.Should().Be(HttpMethod.Delete);
	}

	[Fact]
	public async System.Threading.Tasks.Task SubmitRun_Sends_POST_To_Runs()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.Accepted, Fixtures.WireTaskRun());
		var client = Fixtures.CreateClient(handler);

		var run = await client.Tasks.SubmitRunAsync("tsk_4K7fR9pLm2nQwXvY8cJH3");
		run.Id.Should().Be("run_9xL5wKnY8cJH2fX3rQ4s");
		run.Status.Should().Be("PENDING");
		handler.Calls[0].Uri!.PathAndQuery.Should().Contain("/tasks/tsk_4K7fR9pLm2nQwXvY8cJH3/runs");
	}

	[Fact]
	public async System.Threading.Tasks.Task AutoPaging_Iterates_All_Pages()
	{
		var handler = new MockHttpHandler()
			.Respond(HttpStatusCode.OK, Fixtures.WireOffsetList(
				[Fixtures.WireTask(new() { ["name"] = "task-1" }), Fixtures.WireTask(new() { ["name"] = "task-2" })],
				limit: 2, total: 3))
			.Respond(HttpStatusCode.OK, Fixtures.WireOffsetList(
				[Fixtures.WireTask(new() { ["name"] = "task-3" })],
				offset: 2, limit: 2, total: 3));
		var client = Fixtures.CreateClient(handler);

		var names = new List<string>();
		await foreach (var task in client.Tasks.ListAutoPagingAsync(new() { Limit = 2 }))
			names.Add(task.Name);

		names.Should().Equal("task-1", "task-2", "task-3");
	}
}
