using System;


public class NewsArtical
{
    public string Title { get; }
    public string Content { get; }
    public NewsArtical(string Title , string Content)
    {
        this.Title = Title;
        this.Content = Content;
    }
}

public class NewsPublisher
{
    public event EventHandler<NewsArtical> NewNewsPublisher;
    public void PublishNews(string Title , string Content)
    {
        var articl = new NewsArtical(Title , Content);
        OnNewNewsPublished(articl);
    }

    protected virtual void OnNewNewsPublished(NewsArtical articl)
    {
        NewNewsPublisher?.Invoke(this, articl);
    }
}

public class NewsSubscriber
{
    public string Name { get; }
    public NewsSubscriber(string Name)
    {
        this.Name = Name;   
    }
    public void Subscribe(NewsPublisher Publisher)
    {
        Publisher.NewNewsPublisher += HandleNewNews;
    }
    public void UnSubscribe(NewsPublisher Publisher)
    {
        Publisher.NewNewsPublisher -= HandleNewNews;
    }


    public void HandleNewNews(object sender,NewsArtical Artical)
    {
        Console.WriteLine($"{Name} received a new news artical");
        Console.WriteLine($"Title : {Artical.Title} ");
        Console.WriteLine($"Content {Artical.Content} ");
       
    }
}

public class Program
{
    static void Main(string[] args)
    {
        NewsPublisher publisher = new NewsPublisher();
        NewsSubscriber Subscriber1 = new NewsSubscriber("Subscriber1");
        Subscriber1.Subscribe(publisher);

        NewsSubscriber Subscriber2 = new NewsSubscriber("Subscriber2");
        Subscriber2.Subscribe(publisher);

        publisher.PublishNews("IT Job", "We lool to progarmmer .net");
        publisher.PublishNews("Cs support", "We lool to support .net");

        Subscriber1.UnSubscribe(publisher);
        publisher.PublishNews("SALES", "We lool to Sales MAN ");
        Subscriber2.UnSubscribe(publisher);
        publisher.PublishNews("Palyer", "We lool to football palyer ");

        Console.ReadLine();
    }
}
