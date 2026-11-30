namespace WorkingWithThread_Day_6
{
    internal class Program
    {
        //Foreground Thread
        static void Main1(string[] args)
        {
            //Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t1 = new Thread(Func1);
            Thread t2 = new Thread(Func2);

            t1.Start();
            t2.Start();
            for(int i=0;i<1000;i++)
            {
                Console.WriteLine("Main : "+i);
            }
            //foreground threads - Main thread WAITS for it to
            //finish executing and DOES NOT terminate the program
            //when the Main thread is over
        }
        //BackGround Thread
        static void Main2()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            t1.IsBackground = true;
            t2.IsBackground = true;
            t1.Start();
            t2.Start();
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("Main : "+i);
            }
            // background threads - Main thread does not wait for
            //it to finish executing and terminates the program
            //when the Main thread is over
        }
        //Join keyword
        static void Main3()
        {
            Thread t1 = new Thread(Func1);
            Thread t2 = new Thread(Func2);

            t1.Start();
            
            t2.Start();
            t1.Join();
            Console.WriteLine("This Line Execute after Thread t1 is Complete");
            for (int i = 0;i<1000;i++)
            {
                Console.WriteLine("Main : "+i);
            }
            t1.Join();  //Waithing call --Wait for thread t1 to complete
            
        }
        //----------->Painding form Day-6 of (Working With Thread) Main-4
        static void Func1()
        {
            for(int i = 0;i<1000;i++)
            {
                Console.WriteLine("First : "+i);
            }
        }
        static void Func2()
        {
            for(int i=0;i<1000;i++)
            {
                Console.WriteLine("Second : "+i);
            }
        }
    }

}
