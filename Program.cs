using System.Threading;
using System;

namespace SinchronizationLessonC_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region ClassWork
            //Problem of Multi Threads
            /*
            Thread[] threads = new Thread[5];

            Mutex mutex = new Mutex();
            Semaphore semaphore = new Semaphore(2,2);
            CancellationToken token = new CancellationToken();
            ManualResetEvent mre = new ManualResetEvent(false);
            AutoResetEvent are = new AutoResetEvent(false);

            int id = Thread.CurrentThread.ManagedThreadId;
            */
            //Without Synchronization
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        Counter.counter++;
                    }
                });
                threads[i].Start();
            }
            */
            //Synchronization with Interlocked
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        Interlocked.Increment(ref Counter.counter);
                    }
                });
                threads[i].Start();
            }
            */
            //Syncronization with Monitor

            /*  
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        Monitor.Enter(Counter.locker);
                        Counter.counter++;

                        Monitor.Exit(Counter.locker); 
                    }
                });
                threads[i].Start();
            }
            */
            //Analog of Monitor using
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        lock (Counter.locker)
                        {
                            Counter.counter++;
                        }
                    }
                });
                threads[i].Start();
            }*/
            //Mutex Using
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        mutex.WaitOne();
                        
                        Counter.counter++;

                        mutex.ReleaseMutex();
                    }
                });
                threads[i].Start();
            }
            */
            //Semaphore Using
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                    threads[i] = new Thread((id) =>
                    {
                        Console.WriteLine($"Thread {id} is waiting"); // Where ID is from? I made my own ID
                        semaphore.WaitOne();

                        Console.WriteLine($"Thread {id} has entered in critical section");
                        Thread.Sleep(1000);
                        //Counter.counter++;

                        Console.WriteLine($"Thread {id} exited critical section");
                        semaphore.Release();
                    }); 
                        
                threads[i].Start();
            }
            */

            //ManualEventReset Class Using

            /*for (int i = 0; i < threads.Length; i++) {
                threads[i] = new Thread(Worker);
                threads[i].Start();
            }

            Console.WriteLine("Press Any Key to release all threads");
            Console.ReadKey();
            
            mre.Set();

            Console.WriteLine("Press any Key to block all threads");
            Console.ReadKey();

            mre.Reset();

            Console.WriteLine("Done");


            
            */

            //Auto Reset Event
            /*
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 10000; j++)
                    {
                        are.WaitOne();
                        Counter.counter++;
                        are.Set();
                    }
                });
                threads[i].Start();
            }

            for (int i = 0; i < threads.Length; i++) { threads[i].Join(); }

            Console.WriteLine($"Counter: {Counter.counter}");
            */

            #endregion


            // Practice
            //Task 1
            /*
            Random random = new Random();

            Thread[] threads = new Thread[5];
            for (int i = 0; i < threads.Length; i++)
            {
                for (int j = 0; j < 10 ; j++)
                {
                    Console.WriteLine($"Current balance {BankAccount.balance}");
                    lock (BankAccount.locker)
                    {
                        BankAccount.balance += random.Next(0, 9000) ;
                    }
                    Console.WriteLine($"Current balance {BankAccount.balance}");
                    lock (BankAccount.locker)
                    {
                        BankAccount.balance += random.Next(0, BankAccount.balance);
                    }
                    Console.WriteLine($"Current balance {BankAccount.balance}");
                }
            }
            */
            //Task 2

            Thread[] threads2 = new Thread[10];
            Semaphore semaphore = new Semaphore(3,3);
            ManualResetEvent mre = new ManualResetEvent(false);
            Random random2 = new Random();

            int completed = 0;

            for (int i = 0; i < threads2.Length; i++)
            {
                int threadNumber = i;
                threads2[i] = new Thread(() =>
                {
                    semaphore.WaitOne();

                    Console.WriteLine($"Thread Id: {Thread.CurrentThread.ManagedThreadId}, ThreadNum: {threadNumber}");
                    Console.WriteLine($"Numbers: {random2.Next(0, 10)}, {random2.Next(0, 10)}, {random2.Next(0, 10)}");
                    Thread.Sleep(1000); // имитация работы

                    Console.WriteLine($"[END] Thread Id: {Thread.CurrentThread.ManagedThreadId}, ThreadNum: {threadNumber}");
                    semaphore.Release();

                    if (Interlocked.Increment(ref completed) == threads2.Length)
                        mre.Set();
                });
                threads2[i].Start();
            }
            mre.WaitOne();
            Console.WriteLine("\n All Threads done!");



            Console.ReadKey();
        }

        static void Worker() // Took from telegram for another task
        {
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} waiting");
            //mre.WaitOne(); //Doesn' work
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} started work");
            Thread.Sleep(1000);
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} Finished work");
        }
    }

    
}
