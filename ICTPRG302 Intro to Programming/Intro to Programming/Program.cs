using System;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Text;
using ICTPRG302_Intro_to_Programming;

namespace Intro_to_Programming
{
	class Program
	{
		/// <summary>
		/// This is the starting location for the program.
		/// </summary>
		/// <param name="args">
		/// A list of strings passed in to the program
		/// from the command-line when it was started
		/// </param>
		static void Main(string[] args)
		{
			bool isRunning = true;

			while (isRunning)
			{
				Gamertags gamertags = new Gamertags();
				gamertags.LoadGamertags();
				gamertags.ShowWelcomeMessage();
				gamertags.PrintAllGamertags();
				gamertags.PrintGamertagsEndingWithNumber();
				gamertags.PrintGamertagsNotStartingWithNumberorLetter();
				gamertags.AddNewUserName();



				//Initalise this variable to true so the first while-test will pass
				//and update it each time we re-ask the user if the program should continue 

				//Ask the user if we should re-run sequnce or exit program
				Console.WriteLine("Would you like to veiw the gamertags again (y/n)?");

				//Read the user input from the console compate it to the character 'y'
				//keep running this loop only if user slecets 'y' key
				if (Console.ReadKey().Key == ConsoleKey.Y)
				{
					isRunning = true;
				}
				else
				{
					isRunning = false;
				}
			}
		}
	}
}
