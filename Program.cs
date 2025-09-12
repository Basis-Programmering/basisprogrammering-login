namespace basisprogrammering_login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Grøn: Falsk login (if / else)
            const string DefaultUsername = "student";
            const string DefaultPassword = "secret";

            Console.Write("Please enter your age ");
            int age = int.Parse(Console.ReadLine()!);

            if (age < 18)
            {
                Console.WriteLine("You are not old enough. Terminating program");
                return;
            }

            Console.Write("Enter Username: ");
            string username = Console.ReadLine()!.Trim();

            Console.Write("Enter Password: ");
            string password = Console.ReadLine()!.Trim();

            if (username == DefaultUsername && password == DefaultPassword)
            {
                Console.WriteLine($"Velcome, {username}!");
            }
            else
            {
                Console.WriteLine("Wrong username or password");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
