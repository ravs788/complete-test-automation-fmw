using Core.Composition;

namespace Tests.Unit.Composition;

public class RunInitializationTests
{
    [Fact]
    public void Initialize_Should_RejectReplacement_WithoutCallingTheSecondFactory()
    {
        // Arrange
        var initialization = new RunInitialization();
        var calls = 0;
        Assert.Equal(1, initialization.Initialize(() => ++calls));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => initialization.Initialize(() => ++calls));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Initialize_Should_AllowRetry_AfterSetupFails()
    {
        // Arrange
        var initialization = new RunInitialization();
        Assert.Throws<IOException>(() => initialization.Initialize<int>(() => throw new IOException("setup failed")));

        // Act & Assert
        Assert.Equal(7, initialization.Initialize(() => 7));
    }

    [Fact]
    public void Initialize_Should_AllowOnlyOneConcurrentConfiguration()
    {
        // Arrange
        var initialization = new RunInitialization();
        var successes = 0;
        var rejected = 0;

        // Act
        Parallel.For(0, 20, _ =>
        {
            try { initialization.Initialize(() => Interlocked.Increment(ref successes)); }
            catch (InvalidOperationException) { Interlocked.Increment(ref rejected); }
        });

        // Assert
        Assert.Equal(1, successes);
        Assert.Equal(19, rejected);
    }
}
