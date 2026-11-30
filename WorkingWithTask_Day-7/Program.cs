
namespace WorkingWithTask_Day_7
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            //Task is a Background By Default --->Main do not wait until the Task is completed or not
            Task t1 = new Task(Func1);
            t1.Start();
            t1.Wait();
            Console.WriteLine("Main Executed");

            //Call Using Run()              ---->Using Run method we need not start task saperately
                                                //it can create the Task and Start it at a time 
            Task t2 = Task.Run(Func1);
            t2.Wait();

            Task t3 = Task.Factory.StartNew(Func2);
            t3.Wait();    //Wait() block current thread until the task is finishes
                          //Wait() is Blocking, In asynchronus application 'await' is usually preferred. 

        }
        static void Func1()
        {
            for(int i=0; i<10;i++)
            {
                Console.WriteLine("First :"+i);
            }
        }
        static void Func2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("second Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
        //Calling method with void return type and parameter
        static void Main()
        {
            //Task.Factory.StartNew() ------>Take One Parameter
                                      //-------> to give multiple parameter we can use
                                      //-----> 1.Array/Collection
                                      //-----> 2.Anonymous Class/Struct
                                      //-----> 3.Amonymous Function/Delegate

            //Task t1 = new Task(new Action<object>(Func3), "Passed Value");
            Task t1 = new Task(Func3, "Passed Value");
            t1.Start();
            Console.ReadLine();

            //Task t2 = Task.Factory.StartNew(new Action<object>(Func4),"This is Factory Method");
            Task t2 = Task.Factory.StartNew(Func4, "this is Factory Method");
            t2.Wait();

            //Task.Run();        ---->it dont take parameter  

            //Task.Run - cannot be used with parameters. 
            //use anonymous methods instead to access variables declared in calling code
        }
        static void Func3(object o)
        {
            Console.WriteLine(o);
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("first Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
        static void Func4(object o)
        {
            Console.WriteLine(o);
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Second Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
    }
}
