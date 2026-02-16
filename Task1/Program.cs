using System;
using System.Collections.Generic;

namespace FactoryMethodExample
{
    public abstract class Subscription
    {
        public decimal MonthlyFee { get; set; }
        public int MinPeriod { get; set; }
        public List<string> Channels { get; set; }

        public Subscription(decimal fee, int period, List<string> channels)
        {
            MonthlyFee = fee;
            MinPeriod = period;
            Channels = channels;
        }

        public override string ToString()
        {
            return $"Type: {this.GetType().Name}, Price: {MonthlyFee}$, Period: {MinPeriod} months, Channels: {string.Join(", ", Channels)}";
        }
    }
    
    public class DomesticSubscription : Subscription
    {
        public DomesticSubscription() : base(10.0m, 1, new List<string> { "News", "Cartoons" }) { }
    }

    public class EducationalSubscription : Subscription
    {
        public EducationalSubscription() : base(5.0m, 6, new List<string> { "Discovery", "National Geographic", "History" }) { }
    }

    public class PremiumSubscription : Subscription
    {
        public PremiumSubscription() : base(25.0m, 12, new List<string> { "News", "Cartoons", "Movies", "Sport", "Premium Content" }) { }
    }
    
    public abstract class SubscriptionFactory
    {
        public abstract Subscription CreateSubscription();
        
        public void PurchaseSubscription()
        {
            var subscription = CreateSubscription();
            Console.WriteLine($"You have successfully purchased: {subscription}");
        }
    }
    
    public class WebSite : SubscriptionFactory
    {
        public override Subscription CreateSubscription()
        {
            Console.WriteLine("Purchasing via WebSite...");
            return new DomesticSubscription();
        }
    }
    
    public class MobileApp : SubscriptionFactory
    {
        public override Subscription CreateSubscription()
        {
            Console.WriteLine("Purchasing via Mobile App..");
            return new EducationalSubscription();
        }
    }
    
    public class ManagerCall : SubscriptionFactory
    {
        public override Subscription CreateSubscription()
        {
            Console.WriteLine("Purchasing via Manager Call..");
            return new PremiumSubscription();
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Factory Method\n");
            
            SubscriptionFactory website = new WebSite();
            website.PurchaseSubscription();
            Console.WriteLine();
            
            SubscriptionFactory app = new MobileApp();
            app.PurchaseSubscription();
            Console.WriteLine();
            
            SubscriptionFactory manager = new ManagerCall();
            manager.PurchaseSubscription();

            Console.ReadKey();
        }
    }
}