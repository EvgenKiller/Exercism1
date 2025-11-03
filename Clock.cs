using System;

public class Clock : IEquatable<Clock>
{
    private int _totalMinutes;

    public Clock(int hours, int minutes)
    {
        _totalMinutes = NormalizeTime(hours * 60 + minutes);
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, _totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, _totalMinutes - minutesToSubtract);
    }

    public override string ToString()
    {
        int hours = _totalMinutes / 60;
        int minutes = _totalMinutes % 60;
        return $"{hours:D2}:{minutes:D2}";
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Clock);
    }

    public bool Equals(Clock other)
    {
        if (other is null) return false;
        return _totalMinutes == other._totalMinutes;
    }

    public override int GetHashCode()
    {
        return _totalMinutes.GetHashCode();
    }

    public static bool operator ==(Clock left, Clock right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(Clock left, Clock right)
    {
        return !(left == right);
    }

    private int NormalizeTime(int totalMinutes)
    {
        int normalized = totalMinutes % (24 * 60);
        if (normalized < 0)
        {
            normalized += 24 * 60;
        }
        return normalized;
    }
}