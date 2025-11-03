public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        shiftKey = shiftKey % 26;
        if (shiftKey < 0) shiftKey += 26;

        char[] result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char currentChar = text[i];

            if (char.IsLetter(currentChar))
            {
                char baseChar = char.IsLower(currentChar) ? 'a' : 'A';
                char encryptedChar = (char)(((currentChar - baseChar + shiftKey) % 26) + baseChar);
                result[i] = encryptedChar;
            }
            else
            {
                result[i] = currentChar;
            }
        }

        return new string(result);
    }
}