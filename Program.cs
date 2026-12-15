
string text = "Код 2026";

Console.WriteLine(text.Length);
Console.WriteLine(text[0]);
Console.WriteLine(text[text.Length - 1]);

Console.WriteLine(CountCharacter("мама", 'м'));
Console.WriteLine(CountCharacter("Код 2026", ' '));
Console.WriteLine(CountCharacter("", 'а'));
Console.WriteLine(CountDigits("Код 2026!"));
Console.WriteLine(CountLetters("Код 2026!"));

int CountCharacter(string text, char target)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (symbol == target)
        {
            count++;
        }
    }

    return count;
}

int CountDigits(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsDigit(symbol))
        {
            count++;
        }
    }

    return count;
}

int CountLetters(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsLetter(symbol))
        {
            count++;
        }
    }

    return count;
}
