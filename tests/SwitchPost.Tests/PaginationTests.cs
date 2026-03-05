using FluentAssertions;
using SwitchPost.Pagination;

namespace SwitchPost.Tests;

public class PaginationTests
{
	[Fact]
	public void OffsetPage_Holds_Items_And_Metadata()
	{
		var page = new OffsetPage<string>(["a", "b"], 0, 50, 2);
		page.Items.Should().HaveCount(2);
		page.Offset.Should().Be(0);
		page.Limit.Should().Be(50);
		page.Total.Should().Be(2);
	}

	[Fact]
	public void CursorPage_Holds_Items_And_Cursors()
	{
		var page = new CursorPage<string>(["x"], true, "next_abc", null);
		page.Items.Should().HaveCount(1);
		page.HasMore.Should().BeTrue();
		page.NextCursor.Should().Be("next_abc");
		page.PrevCursor.Should().BeNull();
	}
}
