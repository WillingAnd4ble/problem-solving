// Random input generators for the Big-O check. Each returns an input of "size n".
static class Gen
{
    static readonly Random rng = new Random(12345);

    public static int Number(int n) => n;                                   // the number n itself
    public static int[] Array(int n, int max = 1_000_000_000)               // n random ints in [0, max)
    {
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = rng.Next(max);
        return a;
    }
    public static int[] Sorted(int n) { var a = Array(n); System.Array.Sort(a); return a; }
    public static long[] Longs(int n)
    {
        var a = new long[n];
        for (int i = 0; i < n; i++) a[i] = rng.NextInt64(1_000_000_000_000);
        return a;
    }
    public static string String(int n, string alphabet = "abcdefghijklmnopqrstuvwxyz")
    {
        var c = new char[n];
        for (int i = 0; i < n; i++) c[i] = alphabet[rng.Next(alphabet.Length)];
        return new string(c);
    }
}
