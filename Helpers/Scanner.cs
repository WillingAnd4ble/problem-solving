// Fast token-based input reader. Reads input.txt if it exists, otherwise stdin (judge).
class Scanner
{
    private readonly TextReader r;
    private string[] tok = Array.Empty<string>();
    private int i;

    public Scanner()
    {
        r = File.Exists("input.txt") ? new StreamReader("input.txt") : new StreamReader(Console.OpenStandardInput());
        // Buffered output: Console.WriteLine stays fast for big outputs. Call Console.Out.Flush() at the end.
        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = false });
    }

    public string Next()
    {
        while (i >= tok.Length)
        {
            var line = r.ReadLine();
            if (line == null) return null;
            tok = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            i = 0;
        }
        return tok[i++];
    }
    public string Line() { i = tok.Length; return r.ReadLine(); }
    public int Int() => int.Parse(Next());
    public long Long() => long.Parse(Next());
    public double Double() => double.Parse(Next());
    public int[] Ints(int n) { var a = new int[n]; for (int k = 0; k < n; k++) a[k] = Int(); return a; }
    public long[] Longs(int n) { var a = new long[n]; for (int k = 0; k < n; k++) a[k] = Long(); return a; }
    public string[] Strings(int n) { var a = new string[n]; for (int k = 0; k < n; k++) a[k] = Next(); return a; }
}
