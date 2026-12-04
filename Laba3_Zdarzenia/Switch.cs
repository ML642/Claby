int x = 2;

switch (x)
{
    case 1:
        Console.WriteLine("One");
        break;

    case 2:
        Console.WriteLine("Two");
        break;

    default:
        Console.WriteLine("Other");
        break;
}


int x = 2;

string result = x switch
{
    1 => "One",
    2 => "Two",
    3 => "Three",
    _ => "Other"
};

Console.WriteLine(result); // Two



int age = 20;

string category = age switch
{
    < 0 => "Invalid",
    < 18 => "Minor",
    >= 18 and < 65 => "Adult",
    >= 65 => "Senior"
};


int size = 150;
string extension = ".txt";

string result = extension switch
{
    ".txt" when size > 100 => "Large text file",
    ".txt" => "Small text file",
    ".pdf" => "PDF document",
    _ => "Other file"
};