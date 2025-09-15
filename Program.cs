using System.Diagnostics.Metrics;
using System.Numerics;

namespace basisprogrammering_login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Grøn: Falsk login (if / else)
            const string DefaultUsername = "student";
            const string DefaultPassword = "secret";

            string selectedLanguage;

            Console.Write("Vælg sprog (da/en): ");
            selectedLanguage = Console.ReadLine();
            Console.WriteLine(selectedLanguage);
            string exitText = "Press any key to exit...";
            if (selectedLanguage != "en" && selectedLanguage != "da")
            {
                Console.WriteLine("Wrong input format for language selection. Terminating");
            }
            else
            {

                string ageText="";
                string notOldEnoughText="";
                string userNametext="";
                string passwordText="";
                string welcomeText="";
                string wrongPassOrUsernameText="";
                string username="";
                string password="";
                if (selectedLanguage == "da")
                {
                    ageText = "skriv din alder: ";
                    notOldEnoughText = "Du er ikke gammel nok. Lukker program";
                    userNametext = "skriv brugernavn: ";
                    passwordText = "skriv password: ";
                    welcomeText = $"Velkommen, ";
                    wrongPassOrUsernameText ="forkert brugernavn eller password";
                    exitText = "tryk på en knap for at terminere programmet";
                }
                else if (selectedLanguage == "en")
                {
                    ageText = "Please enter your age: ";
                    notOldEnoughText = "You are not old enough. Terminating program";
                    userNametext = "Enter Username: ";
                    passwordText = "Enter Password: ";
                    welcomeText = $"Welcome, ";
                    wrongPassOrUsernameText = "Wrong username or password";
                }               
                Console.Write(ageText);
                int age = int.Parse(Console.ReadLine()!);

                if (age < 18)
                {
                    Console.WriteLine(notOldEnoughText);
                }
                else
                {
                    Console.Write(userNametext);
                    username = Console.ReadLine();

                    Console.Write(passwordText);
                    password = Console.ReadLine();

                    if (username == DefaultUsername && password == DefaultPassword)
                    {
                        Console.WriteLine(welcomeText + username);
                    }
                    else
                    {
                        Console.WriteLine(wrongPassOrUsernameText);
                    }
                }

                 
            }


            Console.WriteLine(exitText);
            Console.ReadKey();
        }
    }
}
