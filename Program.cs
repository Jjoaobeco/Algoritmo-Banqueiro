using System;
using System.Threading;

class BankerAlgorithm
{
    const int NUMBER_OF_CUSTOMERS = 5;
    const int NUMBER_OF_RESOURCES = 3;

    static int[] available = new int[NUMBER_OF_RESOURCES];
    static int[,] maximum = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];
    static int[,] allocation = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];
    static int[,] need = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];
    
    static readonly object bankLock = new object();
    static Random rand = new Random();

    static void Main(string[] args)
    {
        if (args.Length < NUMBER_OF_RESOURCES)
        {
            Console.WriteLine("Uso: ./program <res_1> <res_2> <res_3>");
            return;
        }

        for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            available[i] = int.Parse(args[i]);

        for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
        {
            for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
            {
                maximum[i, j] = rand.Next(1, available[j] + 1);
                need[i, j] = maximum[i, j];
                allocation[i, j] = 0;
            }
        }

        Thread[] threads = new Thread[NUMBER_OF_CUSTOMERS];
        for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
        {
            int id = i;
            threads[i] = new Thread(() => Customer(id));
            threads[i].Start();
        }

        foreach (var t in threads) t.Join();
    }

    static int RequestResources(int customerNum, int[] request)
    {
        lock (bankLock)
        {
            Console.Write($"Cliente {customerNum} solicitando: ");
            for (int i = 0; i < NUMBER_OF_RESOURCES; i++) Console.Write(request[i] + " ");
            Console.WriteLine();

            for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            {
                if (request[i] > need[customerNum, i] || request[i] > available[i])
                {
                    Console.WriteLine($"Solicitacao negada: Excede necessidade ou disponibilidade.");
                    return -1;
                }
            }

            if (IsSafe(customerNum, request))
            {
                for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
                {
                    available[i] -= request[i];
                    allocation[customerNum, i] += request[i];
                    need[customerNum, i] -= request[i];
                }
                Console.WriteLine("Solicitacao ACEITA.");
                return 0;
            }
            
            Console.WriteLine("Solicitacao negada: Estado inseguro.");
            return -1;
        }
    }

    static int ReleaseResources(int customerNum, int[] release)
    {
        lock (bankLock)
        {
            Console.Write($"Cliente {customerNum} liberando: ");
            for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            {
                available[i] += release[i];
                allocation[customerNum, i] -= release[i];
                need[customerNum, i] += release[i];
                Console.Write(release[i] + " ");
            }
            Console.WriteLine();
            return 0;
        }
    }

    static bool IsSafe(int customerNum, int[] request)
    {
        int[] work = (int[])available.Clone();
        int[,] tempAlloc = (int[,])allocation.Clone();
        int[,] tempNeed = (int[,])need.Clone();
        bool[] finish = new bool[NUMBER_OF_CUSTOMERS];

        for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
        {
            work[i] -= request[i];
            tempAlloc[customerNum, i] += request[i];
            tempNeed[customerNum, i] -= request[i];
        }

        for (int count = 0; count < NUMBER_OF_CUSTOMERS; count++)
        {
            bool found = false;
            for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
            {
                if (!finish[i])
                {
                    bool possible = true;
                    for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
                    {
                        if (tempNeed[i, j] > work[j])
                        {
                            possible = false;
                            break;
                        }
                    }

                    if (possible)
                    {
                        for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
                            work[j] += tempAlloc[i, j];
                        finish[i] = true;
                        found = true;
                    }
                }
            }
            if (!found) break;
        }

        foreach (bool f in finish) if (!f) return false;
        return true;
    }

    static void Customer(int id)
    {
        for (int loop = 0; loop < 5; loop++)
        {
            int[] request = new int[NUMBER_OF_RESOURCES];
            lock (bankLock)
            {
                for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
                    request[i] = rand.Next(0, need[id, i] + 1);
            }

            if (RequestResources(id, request) == 0)
            {
                Thread.Sleep(rand.Next(500, 2000));
                ReleaseResources(id, request);
            }
            Thread.Sleep(rand.Next(500, 2000));
        }
    }
}