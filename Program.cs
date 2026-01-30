using System;
using System.Threading;

namespace banca
{
    internal class Program
    {
        static float saldo = 500;
        static readonly object key = new object();
        static float prelievo;

        static void Main(string[] args)
        {
            Console.WriteLine("Benvenuto nella mia banca!");
            Console.WriteLine("Vuoi prelevare? (se si premere 1)");
            int scelta = int.Parse(Console.ReadLine());

            if (scelta == 1)
            {
                Console.WriteLine("Scegliere:");
                Console.WriteLine("1 = Prelievo SENZA lock");
                Console.WriteLine("2 = Prelievo CON lock");
                int scelta2 = int.Parse(Console.ReadLine());

                Console.WriteLine("Inserire la cifra da prelevare");
                prelievo = float.Parse(Console.ReadLine());

                Thread t1;
                Thread t2;

                if (scelta2 == 1)
                {
                    t1 = new Thread(PrelievoSenzaLock);
                    t2 = new Thread(PrelievoSenzaLock);
                }
                else
                {
                    t1 = new Thread(PrelievoConLock);
                    t2 = new Thread(PrelievoConLock);
                }

                t1.Start();
                t2.Start();

                t1.Join();
                t2.Join();

                Console.WriteLine("Saldo finale: " + saldo);
            }
            else
            {
                Console.WriteLine("Operazione terminata, arrivederci");
            }

            Console.ReadLine();
        }

        static void PrelievoSenzaLock()
        {
            

            if (prelievo <= saldo)
            {
                Thread.Sleep(100);
                saldo -= prelievo;
                Console.WriteLine($"Prelievo OK (senza lock). Saldo: {saldo}");
            }
            else
            {
                Console.WriteLine($"Saldo insufficiente");
            }
        }

        static void PrelievoConLock()
        {
            

            lock (key)
            {
                if (prelievo <= saldo)
                {
                    Thread.Sleep(100);
                    saldo -= prelievo;
                    Console.WriteLine($"Prelievo OK (con lock). Saldo: {saldo}");
                }
                else
                {
                    Console.WriteLine($"Saldo insufficiente");
                }
            }
        }
    }
}

