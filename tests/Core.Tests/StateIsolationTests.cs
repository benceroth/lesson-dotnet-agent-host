using Northstar.Agent.Core;

namespace Core.Tests;

public class StateIsolationTests
{
    [Fact]
    public void Conversation_memory_is_scoped_to_customer_channel_and_tenant()
    {
        var original = new ConversationRequest("same-conversation", "alice", "hello", "web", "tenant-a");
        Assert.NotEqual(original.StateKey, (original with { CustomerId = "bob" }).StateKey);
        Assert.NotEqual(original.StateKey, (original with { ChannelId = "teams" }).StateKey);
        Assert.NotEqual(original.StateKey, (original with { TenantId = "tenant-b" }).StateKey);
        Assert.NotEqual(new ConversationRequest("c", "b:c", "", "a").StateKey,
            new ConversationRequest("b:c", "c", "", "a").StateKey);
    }
}
