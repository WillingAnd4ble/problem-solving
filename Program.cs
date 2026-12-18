// ./run.sh        -> run Solve on input.txt
// ./run.sh watch  -> re-run on every save
// ./run.sh bigo   -> estimate Big-O of Solve

using System.Data;
using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates;

var map = new MyHashMap<int, double>();



if (args.Length > 0 && args[0] == "bigo")
{
    Precompute(262144,10);
    // Gen.Number = Solve gets n itself. For arrays use Gen.Array, for strings Gen.String.
    BigO.Analyze(Gen.Number, n => map.Retrieve(n), maxN: 1 << 14);
    return;
}

var sc = new Scanner();

int t = 1;
// t = sc.Int();  // uncomment for multi-testcase problems (Codeforces style)
while (t-- > 0)
{
    
    Precompute(10000, sc.Double());
    double answer = map.Retrieve(sc.Int());
    Console.WriteLine(answer);
}

Console.Out.Flush();

// =================== SOLUTION ===================



void Precompute(int indexes, double numbase)
{
    for (int i = 0; i<indexes; i++)
    {
        map.Add(i, Solve(numbase, i));
    }
}


double Power(double x, int power)
{
    double answer = 1;

    for (int i = 0; i < power; i++)
    {
        answer *= x;
    }

    return answer;
}

double Solve(double x, int power)
{
    int helper = power;
    
    bool odd = false;
    if (power % 2 == 0)
    {
        helper = power / 2;
    }
    else
    {
        helper = ( power - 1 ) / 2;
        odd = true;
    }
    double half = Power(x, helper);
    double answer = odd ? half*half * x : half*half;
    
    return answer;
}




// =================== SOLUTION ===================