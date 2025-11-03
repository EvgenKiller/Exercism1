using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        List<uint> result = new List<uint>();

        foreach (uint number in numbers)
        {
            if (number == 0)
            {
                result.Add(0);
                continue;
            }

            List<uint> bytes = new List<uint>();
            uint value = number;

            while (value > 0)
            {
                uint currentByte = value & 0x7F;
                value >>= 7;

                if (bytes.Count > 0)
                {
                    currentByte |= 0x80;
                }

                bytes.Add(currentByte);
            }

            bytes.Reverse();
            result.AddRange(bytes);
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        List<uint> result = new List<uint>();
        uint currentNumber = 0;
        int byteCount = 0;

        foreach (uint b in bytes)
        {
            if (byteCount >= 5)
            {
                throw new InvalidOperationException("VLQ sequence too long for 32-bit integer");
            }

            currentNumber = (currentNumber << 7) | (b & 0x7F);
            byteCount++;

            if ((b & 0x80) == 0)
            {
                result.Add(currentNumber);
                currentNumber = 0;
                byteCount = 0;
            }
        }

        if (byteCount > 0)
        {
            throw new InvalidOperationException("Incomplete VLQ sequence");
        }

        return result.ToArray();
    }
}