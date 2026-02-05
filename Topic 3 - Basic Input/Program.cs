namespace Topic_3___Basic_Input
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string response;
            Console.WriteLine("Say Hello!");
            response = Console.ReadLine();
            Console.WriteLine($"You said: {response}");
            Console.WriteLine("You said " + response);
        }
    }
}
