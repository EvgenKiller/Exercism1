using System;
using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var dominoList = dominoes.ToList();

        if (dominoList.Count == 0)
            return true;

        if (dominoList.Count == 1)
            return dominoList[0].Item1 == dominoList[0].Item2;

        for (int i = 0; i < dominoList.Count; i++)
        {
            var firstDomino = dominoList[i];
            var remaining = dominoList.Where((_, index) => index != i).ToList();

            if (FindChain(firstDomino.Item1, firstDomino.Item2, remaining) ||
                FindChain(firstDomino.Item2, firstDomino.Item1, remaining))
            {
                return true;
            }
        }

        return false;
    }

    private static bool FindChain(int start, int currentEnd, List<(int, int)> remaining)
    {
        if (remaining.Count == 0)
            return start == currentEnd;

        for (int i = 0; i < remaining.Count; i++)
        {
            var domino = remaining[i];
            var newRemaining = remaining.Where((_, index) => index != i).ToList();

            if (domino.Item1 == currentEnd)
            {
                if (FindChain(start, domino.Item2, newRemaining))
                    return true;
            }

            if (domino.Item2 == currentEnd)
            {
                if (FindChain(start, domino.Item1, newRemaining))
                    return true;
            }
        }

        return false;
    }
}