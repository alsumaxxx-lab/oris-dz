using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public sealed class UserSessionServiceTests
{
    [TestMethod]
    public void CreateSession_ReturnsUniqueSessionAndUserId()
    {
        var service = new UserSessionService();
        string sessionId = service.CreateSession(42);

        Assert.IsFalse(string.IsNullOrWhiteSpace(sessionId));
        Assert.AreEqual(42, service.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_WhenSessionIdIsNullOrEmpty_ReturnsNull()
    {
        var service = new UserSessionService();

        Assert.IsNull(service.GetUserId(null));
        Assert.IsNull(service.GetUserId(string.Empty));
        Assert.IsNull(service.GetUserId("   "));
    }

    [TestMethod]
    public void GetUserId_WhenSessionDoesNotExist_ReturnsNull()
    {
        var service = new UserSessionService();

        Assert.IsNull(service.GetUserId("unknown-session"));
    }

    [TestMethod]
    public async Task GetUserId_WhenSessionExpired_ReturnsNull()
    {
        var service = new UserSessionService(TimeSpan.FromMilliseconds(20));
        string sessionId = service.CreateSession(7);

        await Task.Delay(60);

        Assert.IsNull(service.GetUserId(sessionId));
    }

    [TestMethod]
    public void RemoveSession_DeletesExistingSession()
    {
        var service = new UserSessionService();
        string sessionId = service.CreateSession(15);

        service.RemoveSession(sessionId);

        Assert.IsNull(service.GetUserId(sessionId));
    }

    [TestMethod]
    public void CreateSession_CreatesUniqueIdentifiers()
    {
        var service = new UserSessionService();
        var sessionIds = Enumerable.Range(0, 100)
            .Select(service.CreateSession)
            .ToArray();

        Assert.AreEqual(100, sessionIds.Distinct(StringComparer.Ordinal).Count());
    }

    [TestMethod]
    public void RemoveSession_WhenSessionIdIsNull_DoesNotThrow()
    {
        var service = new UserSessionService();

        service.RemoveSession(null);
        Assert.IsTrue(true);
    }
}
