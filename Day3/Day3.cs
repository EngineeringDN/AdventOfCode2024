using System.IO;
using System;
using System.Globalization;
using System.Text.RegularExpressions;


class Day3
{
    static void Main()
    {
        string input = "input.txt";
        string regPattern = "(mul\\(\\d+,\\d+\\))";
        string doAndDontPattern = "do\\(\\)|don't\\(\\)|mul\\(\\d+,\\d+\\)";
        
        
       Console.Write(findNumbers(findPattern(input, doAndDontPattern, regPattern)));
        


    }

    static string[] findPattern(string input, string pattern, string mulPattern)
    {
        bool allowAdding = true;
        string x = File.ReadAllText(input);
        List<string> values = new List<string>();
        foreach(Match result in Regex.Matches(x,pattern))
        {
            Console.WriteLine(result.Value);
            if (!result.Value.Contains("do()") && !Regex.IsMatch(result.Value, mulPattern))
            {
                allowAdding = false;
            } else if (result.Value.Contains("do()"))
            {
                allowAdding = true;
            }
            
            if (Regex.IsMatch(result.Value, mulPattern) && allowAdding)
            {
                values.Add(result.Value);
            }
            

        }
        // string[] realValues = values.ToArray();
        string[] realValues = values.ToArray();
        return realValues;
    }

    static int findNumbers(string[] values)
    {
        int sum = 0;
        foreach (string line in values)
        {
            string numbers = Regex.Match(line, @"(\d+),(\d+)").Value;
            // int numberOne = int.Parse();
            string[] output = numbers.Split(",");
            
            sum += int.Parse(output[0]) * int.Parse(output[1]);
            // int numberOne = int.Parse(Regex.Match(line, @"(\d+)(\d+)").Groups[0].Value);
            // Console.WriteLine(numberOne);
            // int numberTwo = int.Parse(Regex.Match(line, @"(\d+)(\d+)").Groups[0].Value);
            // Console.WriteLine(numberTwo);
            // sum += numberOne * numberTwo;
        }

        return sum;
    }
}