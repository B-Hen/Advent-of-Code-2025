//Read text from file
string input = File.ReadAllText("input.txt");

//create list of string
List<string> instructions = input.Split('\n').ToList();

//initialize the starting dial position and zero count
int dialPosition = 50;
int everyTimeZero = 0;

//Loop through all the instructions
foreach (string instruction in instructions)
{
    //Get the direction and the number
    char direction = instruction[0];
    string numberString = instruction.Remove(0, 1).Trim();

    //Parse the number into an int rather than string
    int number = -1;
    int.TryParse(numberString, out number);

    if (direction == 'L') // Minus
    {
        dialPosition -= number;

        int rotation = 0;

        while (dialPosition < 0)
        {
            dialPosition = dialPosition + 100;

            //Check if the dial original position is 0 if so don't add to rotation
            if ((dialPosition - 100) + number == 0) continue;
            rotation++;
        }

        everyTimeZero += rotation;
    }
    else if(direction == 'R')//Addition
    {
        dialPosition += number;

        int rotation = 0;

        while (dialPosition >=  100)
        {
            dialPosition = dialPosition - 100;

            //Check if the dial position starts at 0 or 100 if so don't add to rotatiion
            if ((dialPosition + 100) + number == 100 || dialPosition == 0) continue;
            rotation++;
        }

        everyTimeZero += rotation;
    }

    //if dial positioon is 0 add to zero count
    if(dialPosition == 0)
    {
        everyTimeZero++;
    }
}

Console.WriteLine($"How many times it hits 0: {everyTimeZero}");
