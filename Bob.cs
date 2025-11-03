using System;
using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        // Видаляємо початкові та кінцеві пробіли
        string trimmedStatement = statement.Trim();

        // Перевірка на порожній рядок або пробіли
        if (string.IsNullOrWhiteSpace(trimmedStatement))
        {
            return "Fine. Be that way!";
        }

        // Перевіряємо чи це крик (усі літери великі)
        bool isYelling = IsYelling(trimmedStatement);

        // Перевіряємо чи це питання (закінчується на '?')
        bool isQuestion = trimmedStatement.EndsWith("?");

        // Визначаємо відповідь на основі комбінації умов
        if (isYelling && isQuestion)
        {
            return "Calm down, I know what I'm doing!";
        }
        else if (isYelling)
        {
            return "Whoa, chill out!";
        }
        else if (isQuestion)
        {
            return "Sure.";
        }
        else
        {
            return "Whatever.";
        }
    }

    private static bool IsYelling(string statement)
    {
        // Перевіряємо чи є в рядку літери
        bool hasLetters = statement.Any(char.IsLetter);

        // Якщо літер немає, то це не може бути криком
        if (!hasLetters)
        {
            return false;
        }

        // Перевіряємо чи всі літери великі
        return statement.Where(char.IsLetter).All(char.IsUpper);
    }
}