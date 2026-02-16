using System;
using System.Threading;

namespace Task3_Singleton
{
    public sealed class Authenticator
    {
        private static Authenticator _instance;

        private static readonly object _lock = new object();

        private Authenticator()
        {
            Console.WriteLine("Authenticator initialized.");
        }

        public static Authenticator GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Authenticator();
                    }
                }
            }
            return _instance;
        }

        public void Authenticate(string user)
        {
            Console.WriteLine($"User '{user}' authenticated by Singleton instance {this.GetHashCode()}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Singleton\n");

            Thread t1 = new Thread(() =>
            {
                Authenticator auth1 = Authenticator.GetInstance();
                auth1.Authenticate("Alice");
            });

            Thread t2 = new Thread(() =>
            {
                Authenticator auth2 = Authenticator.GetInstance();
                auth2.Authenticate("Bob");
            });

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();
            
            Console.ReadKey();
        }
    }
}