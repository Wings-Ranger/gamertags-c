using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace ICTPRG302_Intro_to_Programming
{
    internal class Gamertags
    {
        private string[] gamerTagList = { };

        //Load a list of gamertags from file and store the  
        // resulting list in our gamertag list
        public void LoadGamertags()
        {
            gamerTagList = File.ReadAllLines("../Gamertags.txt");
        }
        public void PrintAllGamertags()
        {
            Console.Clear();
            Console.WriteLine("===================");
            Console.WriteLine("All Gamertags");
            Console.WriteLine("===================");

            //Loop over the list of gamertags and print each out on a new line
            int lineNumber = 1; //This local variable used as an "Bullet list" counter for each line
            foreach (string s in gamerTagList)
            {
                //format a line for each gamertag with a number in front
                //Note: There are alternative memory-efficient methods to concatenate strings
                Console.WriteLine(lineNumber.ToString() + ") " + s);
                lineNumber = lineNumber + 1;
            }
            Console.WriteLine("===================");
            Console.WriteLine("Press any key to continue");
            Console.WriteLine("===================");
            Console.ReadKey();
        }
        //Display gamertags ending with a number
        public void PrintGamertagsEndingWithNumber()
        {
            Console.Clear();
            Console.WriteLine("===================");
            Console.WriteLine("Gamertags ending with a number");
            Console.WriteLine("===================");

            //Loop over the list of gamertags and print each out on a new line
            int lineNumber = 1; // This local varible is used as a "bullet list" counter for each line
            foreach (string s in gamerTagList)
            {
                //Test each gamertag to ensure it has at least one character,
                //AND the last character is a number
                //If both tests pass, then the "if" statment's body will execute 
                if ((s.Length > 0) && Char.IsNumber(s, s.Length - 1))
                {
                    //Format a line for each gamertag with a number in front
                    //Note: There are alternative memory-effeicient methods to conctenate strings
                    Console.WriteLine(lineNumber.ToString() + " ) " + s);
                    lineNumber = lineNumber + 1; //Increment the linenumber for the next time around the loop
                }
            }

            //Display a message to the user & wait for a keypress 
            Console.WriteLine("===================");
            Console.WriteLine("Press any key to continue");
            Console.WriteLine("===================");
            Console.ReadKey();
        }

        //Display gamertags NOT starting with a letter or a number
        public void PrintGamertagsNotStartingWithNumberorLetter()
        {
            Console.Clear();
            Console.WriteLine("===================");
            Console.WriteLine("Gamertags not starting with a number or letter");
            Console.WriteLine("===================");

            int lineNumber = 1;
            foreach (string s in gamerTagList)
            {
                if ((s.Length > 0) && !Char.IsLetterOrDigit(s, 0))
                {
                 //Needs to be commented on
                    Console.WriteLine(lineNumber.ToString() + " ) " + s); 
                    lineNumber = lineNumber + 1;
                }   
            }
            Console.WriteLine("===================");
            Console.WriteLine("Press any key to continue");
            Console.WriteLine("===================");
            Console.ReadKey();

        }
        //Display a welcome message at the start of the program
        public void ShowWelcomeMessage()
        {
            {
                Console.Clear();

                Console.WriteLine("===================");
                Console.WriteLine("Welcome to the gamertag program");
              //  Console.WriteLine("L. Nash");
                Console.WriteLine("*** Program sequnce output - display gamertags etc ***");
                Console.WriteLine("===================");
            }
            Console.WriteLine("Press any key to continue");
            Console.WriteLine("===================");
            Console.ReadKey();
        }
        public void AddNewUserName()
        {
            Console.Clear();
            Console.WriteLine("===================");
            Console.WriteLine("Add new GamerTag");
            Console.WriteLine("===================");
            Console.WriteLine("Please add a new Gamertag. Don't enter anything to cancel");
            Console.WriteLine("===================");

            string newGamerTag = Console.ReadLine();
            if (newGamerTag.Length > 0)
            {
                File.AppendAllText("../Gamertags.txt", "\n" + newGamerTag);
                //Reload so the name is there if they continue
                LoadGamertags();
            }
        }


    }

}

