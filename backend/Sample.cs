internal static class Sample
{
    public static string[] Run()
    {
        var source = new long[] { 1, 3, 5 };
        long[] target = [2, 3, 5];
        return source.Except(target).Select(id => $"Missing target key {id}").ToArray();
    }
}
