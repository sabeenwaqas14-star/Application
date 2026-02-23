using System;
using System.IO;
using System.Net;

namespace ConsoleAuthApp
{
    class Program
    {
        static string filePath = "users.txt";
        
        // Arrays (Max 100 users
        static string[] usernames = new string[100];
        static string[] passwords = new string[100];
        static int UserCount = 0;

        static int userCount = 0;

        static void Main(string [] args)
        {
            LoadUsersFromFile();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Welcome to the Console Authentication App");
                Console.WriteLine("1. SignUp");
                Console.WriteLine("2. SignIn");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();
               if (choice == "1")
                {
                    SignUp();
                }
                else if (choice == "2")
                {
                    SignIn();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Exiting..." );
                    break;
                }
               else
                {
                    Console.WriteLine("Invalid option. Press Enter to try again.");
                    Pause();
                }
            }
        }
        static void LoadUsersFromFile()
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 2)
                    {
                        usernames[UserCount] = parts[0].Trim();
                        passwords[UserCount] = parts[1].Trim(); 
                        UserCount++;
                    }
                }
            }
        }
        static void SaveUserToFile(string username, string password)
        {
            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                sw.WriteLine($"{username},{password}");
            }
        }
        static void SignUp()
        {
            Console.Clear();
            Console.WriteLine("==== Sign Up ====");
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            // Check Duplicate
            for (int i = 0; i < UserCount; i++)
            {
                if (usernames[i] == username)
                {
                    Console.WriteLine("Username already exists. Press Enter to try again.");
                    Pause();
                    return;
                }
            }
            Console.Write("Enter password (four characters):");
            string password = Console.ReadLine();

            if (password.Length < 4)
            {
                Console.WriteLine("Password must be at least 4 characters. Press Enter to try again.");
                Pause();
                return;
            }
            usernames[userCount] = username;
            passwords[userCount] = password;
            userCount++;
            SaveUserToFile(username, password);
            Console.WriteLine("User registered successfully! Press Enter to continue.");
            Pause();
        }
        static void SignIn()
        {
            Console.Clear();
            Console.WriteLine("==== Sign In ====");
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            bool found = false;
            for (int i = 0; i < UserCount; i++)
            {
                if (usernames[i] == username && passwords[i] == password)
                {
                    found = true;
                    break;
                }
            }
            if (found)
            {
                Console.WriteLine("Login successful! Press Enter to continue.");
            }
            else
            {
                Console.WriteLine("Invalid username or password. Press Enter to try again.");
            }
            Pause();
        }
        public static void Pause()
        {
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        } 
    }
}