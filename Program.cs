using System.Diagnostics.Metrics;
using System.Numerics;

namespace basisprogrammering_login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Red
            string createdUsername = "student";
            string createdPassword = "secret";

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
                string createUserNameText = "";
                string createPasswordText = "";
                string userCreatedText ="";
                if (selectedLanguage == "da")
                {
                    ageText = "skriv din alder: ";
                    notOldEnoughText = "Du er ikke gammel nok. Lukker program";
                    userNametext = "skriv brugernavn: ";
                    passwordText = "skriv password: ";
                    welcomeText = $"Velkommen, ";
                    wrongPassOrUsernameText ="forkert brugernavn eller password";
                    exitText = "tryk på en knap for at terminere programmet";
                    createPasswordText = "Skriv dit ønskede password: ";
                    createUserNameText = "skriv dit ønskede brugernavn: ";
                    userCreatedText = "bruger oprettet!";
                }
                else if (selectedLanguage == "en")
                {
                    ageText = "Please enter your age: ";
                    notOldEnoughText = "You are not old enough. Terminating program";
                    userNametext = "Enter Username: ";
                    passwordText = "Enter Password: ";
                    welcomeText = $"Welcome, ";
                    wrongPassOrUsernameText = "Wrong username or password";
                    createPasswordText = "Enter your desired password: ";
                    createUserNameText = "Enter your desired username: ";
                    userCreatedText = "User created!";
                }               
                Console.Write(ageText);
                int age = int.Parse(Console.ReadLine()!);

                if (age < 18)
                {
                    Console.WriteLine(notOldEnoughText);
                }
                else
                {

                    Console.Write(createUserNameText);
                    createdUsername = Console.ReadLine();

                    Console.Write(createPasswordText);
                    //hiding password!
                    Console.ForegroundColor = ConsoleColor.Black;

                    createdPassword = Console.ReadLine();
                    
                    Console.ResetColor();
                    
                    Console.WriteLine(userCreatedText);

                    Console.Write(userNametext);
                    username = Console.ReadLine();
                    
                    Console.Write(passwordText);
                    //hiding password!
                    Console.ForegroundColor = ConsoleColor.Black;
                    password = Console.ReadLine();
                    Console.ResetColor();
                    if (username == createdUsername && password == createdPassword)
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
