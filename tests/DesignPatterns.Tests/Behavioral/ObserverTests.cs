using DesignPatterns.Behavioral.Observer;

namespace DesignPatterns.Tests.Behavioral;

public class ObserverTests
{
    private static OrderPlaced CreateOrder() =>
        new(Guid.NewGuid(), "ana@email.com", new Dictionary<string, int> { ["LIVRO"] = 2 });

    [Fact]
    public void All_subscribers_are_notified()
    {
        var publisher = new OrderPublisher();
        var email = new EmailNotifier();
        var stock = new Dictionary<string, int> { ["LIVRO"] = 10 };

        publisher.Subscribe(email);
        publisher.Subscribe(new StockUpdater(stock));
        publisher.Publish(CreateOrder());

        Assert.Single(email.Sent);
        Assert.Equal(8, stock["LIVRO"]);
    }

    [Fact]
    public void Unsubscribed_observer_stops_receiving()
    {
        var publisher = new OrderPublisher();
        var email = new EmailNotifier();

        var subscription = publisher.Subscribe(email);
        publisher.Publish(CreateOrder());
        subscription.Dispose();
        publisher.Publish(CreateOrder());

        Assert.Single(email.Sent);
    }

    [Fact]
    public void Same_observer_is_not_registered_twice()
    {
        var publisher = new OrderPublisher();
        var email = new EmailNotifier();

        publisher.Subscribe(email);
        publisher.Subscribe(email);
        publisher.Publish(CreateOrder());

        Assert.Single(email.Sent);
    }
}
