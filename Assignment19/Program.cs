internal class Program
{
    private static void Main(string[] args)
    {
       Thread alphabetThread= new Thread(PrintAlphabets);
        alphabetThread.Start();
        Thread numberthread = new Thread(PrintNumber);
        numberthread.Start();
        numberthread.Join();
        alphabetThread.Join();
        Console.WriteLine("\n Both Thread have executed.");
    }
    static void PrintAlphabets()
    {
        for(char c = 'a'; c <='j'; c++)
        {
            Console.WriteLine("[Thread 1] Alphabet "+c);
            Thread.Sleep(500);
        }
    }
    static void PrintNumber()
    {
        for(int i = 0; i < 10; i++)
        {
            Console.WriteLine("[Thread 2] : Number " + i);
            Thread.Sleep(500);
        }    
    }
}