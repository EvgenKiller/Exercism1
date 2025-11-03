public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase <= 1)
            throw new ArgumentException("Input base must be >= 2", nameof(inputBase));

        if (outputBase <= 1)
            throw new ArgumentException("Output base must be >= 2", nameof(outputBase));

        if (inputDigits == null)
            throw new ArgumentNullException(nameof(inputDigits));

        if (inputDigits.Length == 0)
            return new int[] { 0 };

        foreach (var digit in inputDigits)
        {
            if (digit < 0 || digit >= inputBase)
                throw new ArgumentException($"Invalid digit {digit} for base {inputBase}", nameof(inputDigits));
        }

        int decimalValue = 0;
        for (int i = 0; i < inputDigits.Length; i++)
        {
            int power = inputDigits.Length - 1 - i;
            decimalValue += inputDigits[i] * (int)Math.Pow(inputBase, power);
        }

        if (decimalValue == 0)
            return new int[] { 0 };

        var outputDigits = new List<int>();
        int quotient = decimalValue;

        while (quotient > 0)
        {
            int remainder = quotient % outputBase;
            outputDigits.Insert(0, remainder);
            quotient /= outputBase;
        }

        return outputDigits.ToArray();
    }
}