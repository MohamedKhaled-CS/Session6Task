using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;

namespace Session6Task;

public class WordProcessor
{
    public void wordsProcessing()
    {
        //1.1
        Console.Write("Input: ");
        string WordString = Console.ReadLine();
                
        /*string[] WordArray =  WordString.Split(" ");
        
                Console.WriteLine(WordArray[0]);

        List<string> words = WordArray.ToList();
        */
        List<string> WordList =  WordString.Split(' ').ToList();
        Console.WriteLine($"Total Words: {WordList.Count}"); 
        //------------------------------

        //1.2
        //HashSet<string> WordHash = WordList.ToHashSet(StringComparer.OrdinalIgnoreCase);  //1-Option 
        HashSet<string> WordHash = new HashSet<string> (WordList,StringComparer.OrdinalIgnoreCase); //2-Option
        Console.Write("Unique Words : ");
        foreach (string word in WordHash)
        {
            Console.Write($"{word} , ");
        }
        Console.WriteLine("");
        //-------------------------------


        //1.3

        Dictionary<string, int> WordCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (string word in WordList)
        {
            
            //Fall The Dictionary
            //is word exist in WordCount? No it's new word -> [word]= 1, Yes => [word] = 1+1
            if(WordCount.TryGetValue(word,out int currentCount)) 
            {
                WordCount[word] = currentCount+1;
            }
            else
            {
                WordCount.Add(word, 1);
            }
        }
        //----------------------

        //1.4
       var sortedWords = WordCount.OrderByDescending(KeyValuePair => KeyValuePair.Value);
        foreach(var word in sortedWords){
             Console.WriteLine($"{word.Key} -> {word.Value}");
        }
       //----------------------

     
        


        

    }
}