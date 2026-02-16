using System;

namespace AbstractFactoryExample
{
    public interface ILaptop { void OpenBrowser(); }
    public interface ISmartphone { void MakeCall(); }

    public class IProneLaptop : ILaptop
    {
        public void OpenBrowser() => Console.WriteLine("IProne Laptop: Opening Safari...");
    }
    public class IProneSmartphone : ISmartphone
    {
        public void MakeCall() => Console.WriteLine("IProne Smartphone: Calling via FaceTime...");
    }

    public class KiaomiLaptop : ILaptop
    {
        public void OpenBrowser() => Console.WriteLine("Kiaomi Laptop: Opening Chrome...");
    }
    public class KiaomiSmartphone : ISmartphone
    {
        public void MakeCall() => Console.WriteLine("Kiaomi Smartphone: Calling via Android dialer...");
    }
    
    public interface IDeviceFactory
    {
        ILaptop CreateLaptop();
        ISmartphone CreateSmartphone();
    }
    
    public class IProneFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new IProneLaptop();
        public ISmartphone CreateSmartphone() => new IProneSmartphone();
    }

    public class KiaomiFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new KiaomiLaptop();
        public ISmartphone CreateSmartphone() => new KiaomiSmartphone();
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nAbstract Factory");
            
            IDeviceFactory factory = new IProneFactory(); 
            
            ILaptop myLaptop = factory.CreateLaptop();
            ISmartphone myPhone = factory.CreateSmartphone();

            myLaptop.OpenBrowser();
            myPhone.MakeCall();
        }
    }
}