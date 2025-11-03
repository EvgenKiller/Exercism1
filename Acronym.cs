using System;
using System.Linq;
using System.Text;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        if (string.IsNullOrEmpty(phrase))
            return string.Empty;

        var cleanedPhrase = new StringBuilder();
        foreach (char c in phrase)
        {
            if (c == '-')
                cleanedPhrase.Append(' ');
            else if (char.IsLetterOrDigit(c) || c == ' ')
                cleanedPhrase.Append(c);
        }

        var words = cleanedPhrase.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var acronym = new StringBuilder();
        foreach (var word in words)
        {
            if (!string.IsNullOrEmpty(word))
            {
                foreach (char c in word)
                {
                    if (char.IsLetter(c))
                    {
                        acronym.Append(char.ToUpper(c));
                        break;
                    }
                }
            }
        }

        return acronym.ToString();
    }
}