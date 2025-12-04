using System.Diagnostics;
using System.Numerics;

Console.WriteLine("Please enter your input: ");
string input = Console.ReadLine();

List<string> ranges = input.Split(',').ToList();

Console.WriteLine();

Int64 total = 0;

foreach(string range in ranges)
{
    List<string> numbers = range.Split('-').ToList();

    Int64 start = -1;
    Int64 end = -1;

    Int64.TryParse(numbers[0], out start);
    Int64.TryParse(numbers[1], out end);

    //Console.WriteLine("Range: " + range);

    for(Int64 i = start; i <= end;  i++)
    {
        string number = i.ToString();

        int halfway = number.Length / 2;

        if (number.Length <= 1) continue;

        int lengthIndex = 0;
        char firstLetter = ' ';
        bool sameLetters = false;

        while (lengthIndex < number.Length)
        {
            if (lengthIndex == 0)
            {
                firstLetter = number[lengthIndex];
            }

            if (number[lengthIndex] != firstLetter) break;

            if ((number[lengthIndex] == firstLetter) && (lengthIndex == number.Length - 1))
            {
                Console.WriteLine(number);
                sameLetters = true;

                checked
                {
                    total += i;
                }
            }

            lengthIndex++;
        }

        if (sameLetters) continue;

        if ((number.Length % 2 == 0) && (number.Substring(0, number.Length / 2) == number.Substring(halfway, number.Length / 2)))
        {
            Console.WriteLine(number);
            checked
            {
                total += i;
                continue;
            }
        }

        //get the first part of pattern
        char firstCharacterInPattern = number[0];
        string pattern = firstCharacterInPattern.ToString();

        int patternIndex = 0;

        for(int j = 0; j < number.Length; j++)
        {
            if (j == 0) continue;

            if (number[j] == firstCharacterInPattern) break;

            pattern = $"{pattern}{number[j]}";
        }

        if (pattern.Length == number.Length) continue;

        patternIndex = 0;

        bool patternDetected = false;

        if(number.Length % pattern.Length == 0)
        {
            for(int x = 0; x < number.Length; x+=pattern.Length)
            {
                if(pattern != number.Substring(x, pattern.Length))
                {
                    patternDetected = false;
                    break;
                }
                else
                {
                    patternDetected = true;
                }
            }

            if(patternDetected)
            {
                Console.WriteLine(i);
                checked
                {
                    total += i;
                }
            }
        }
    }
}

Console.WriteLine($"Total from invalidIDS: {total}");
