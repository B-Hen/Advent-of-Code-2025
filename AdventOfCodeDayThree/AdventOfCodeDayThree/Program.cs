using System.Diagnostics;

string input = File.ReadAllText("text.txt");
//Console.WriteLine("Here is the input from the text file: \n" + input);

List<string> batteries = input.Split("\r\n").ToList();

Int64 totalJoltage = 0;

foreach(string battery in batteries)
{
    Int64 highestJoltage = int.MinValue;

    for(int i = 0; i < battery.Length; i++)
    {
        for(int j = 0; j < battery.Length; j++)
        {
            if (i == j || i > j) continue;

            string number = $"{battery[i]}{battery[j]}";

            Int64 joltage = 0;

            Int64.TryParse(number, out joltage);

            if (joltage > highestJoltage) highestJoltage = joltage;
        }
    }

    //Find the first highest number 
    string newNumber = "";
    Int64 compareNumber = Int64.MinValue;
    Int64 highestNumber = Int64.MinValue;
    int startIndex = 0;
    
    for(int i = 0; i < battery.Length - 12; i++)
    {
        Int64.TryParse(battery[i].ToString(), out compareNumber);
    
        if (compareNumber > highestNumber)
        {
            highestNumber = compareNumber;
            newNumber = highestNumber.ToString();
            startIndex = i + 1;
        }
    }

    highestNumber = Int64.MinValue;
    compareNumber = Int64.MinValue;

    Console.WriteLine(battery);
    Console.WriteLine(battery.Substring(startIndex, battery.Length - 10));
    totalJoltage += highestJoltage;
}

//Console.WriteLine("The Total Joltage: " + totalJoltage);