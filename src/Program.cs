using System.Diagnostics.Tracing;
using System.Threading.Tasks;

namespace Asynchronous_Programming
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            do { 
            Console.WriteLine("Escribe una palabra que encontrar");
            string word = Console.ReadLine();
            searchForWord(word);
            } while (true);

            async void searchForWord(string word) 
            { 
            var timeBefore = DateTime.Now;
            int attempts = await RandomlyCreateAsync(word);
            var timeAfter = DateTime.Now;
            Console.WriteLine($"Numero de intentos para {word}: {attempts}\n Empezado: {timeBefore}\n Terminado: {timeAfter}");
            }

            Task<int> RandomlyCreateAsync(string word)
            {
                return Task.Run( () =>
                {
                    bool hasbeenFound = false;
                    Random random = new Random();
                    int numberOfAttempts = 0;

                    do
                    {
                        numberOfAttempts++;
                        int length = word.Length;
                        string buildingWord = string.Empty;

                        for (int i = 0; i < length; i++)
                        {
                            char randomCharacter = Convert.ToChar(random.Next(0,26) + 65);
                            buildingWord += randomCharacter;
                        }
                        string finalWord = buildingWord.ToLower();
                        
                        if (finalWord == word)
                        {
                            hasbeenFound = true;
                        }

                    } while (hasbeenFound == false);
                    return numberOfAttempts;
                });
            }

        }
    }
}
