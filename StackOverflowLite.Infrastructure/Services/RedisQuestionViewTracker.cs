using StackExchange.Redis;
using StackOverflowLite.Application.Interfaces;

namespace StackOverflowLite.Infrastructure.Services;

public class RedisQuestionViewTracker : IQuestionViewTracker
{
    private readonly IConnectionMultiplexer _redis;
    private const string ViewKeyPrefix = "question:views:";

    public RedisQuestionViewTracker(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task IncrementViewCountAsync(Guid questionId)
    {
        var db = _redis.GetDatabase();
        await db.StringIncrementAsync($"{ViewKeyPrefix}{questionId}");
    }

    public async Task<int> GetViewCountAsync(Guid questionId)
    {
        var db = _redis.GetDatabase();
        var val = await db.StringGetAsync($"{ViewKeyPrefix}{questionId}");
        return val.HasValue ? (int)val : 0;
    }
}
