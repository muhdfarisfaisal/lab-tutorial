public class PerformanceService
{
    public int CountMatches(
        List<int> source,
        List<int> lookup)
    {
        var lookupSet = new HashSet<int>(lookup);
        int matches = 0;

        foreach (int number in source)
        {
            if (lookupSet.Contains(number))
            {
                matches++;
            }
        }

        return matches;
    }
}