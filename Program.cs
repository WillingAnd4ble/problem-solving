// ./run.sh        -> run Solve on input.txt
// ./run.sh watch  -> re-run on every save
// ./run.sh bigo   -> estimate Big-O of Solve

using System.Data;
using System.Diagnostics.Metrics;
using System.Formats.Asn1;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography.X509Certificates;

// var map = new MyHashMap<int, double>();



if (args.Length > 0 && args[0] == "bigo")
{
    //Precompute(262144,10);
    // Gen.Number = Solve gets n itself. For arrays use Gen.Array, for strings Gen.String.
    //BigO.Analyze(Gen.Number, n => map.Retrieve(n), maxN: 1 << 14);
    BigO.Analyze(Gen.Number, n => Solve(10, n));
    return;
}

var sc = new Scanner();

int t = 1;
// t = sc.Int();  // uncomment for multi-testcase problems (Codeforces style)
while (t-- > 0)
{
    
    //Precompute(10000, sc.Double());
   // double answer = map.Retrieve(sc.Int());
   double answer = Solve(sc.Double(),sc.Int());
    Console.WriteLine(answer);
}

Console.Out.Flush();

// =================== SOLUTION ===================


/*
void Precompute(int indexes, double numbase)
{
    for (int i = 0; i<indexes; i++)
    {
        map.Add(i, Solve(numbase, i));
    }
}
*/


/* double Power(double x, int power)
{
    double answer = 1;

    for (int i = 0; i < power; i++)
    {
        answer *= x;
        BigO.Ops++;
    }

    return answer;
}

*/


double SolveRecursively(double x, int power)
{
    int helper = power;
    double answer = 1 ;

    if ( helper < 1) return 1;

    if (helper % 2 == 0)
    {
        helper /= 2;

        answer *= SolveRecursively(x, helper);
        
        bool odd = false;
        BigO.Ops += odd ? 2 : 1;

        return answer*answer;
    }
    else
    {
        if (helper != 1) helper = (helper - 1) / 2; else return x;

        answer *= SolveRecursively(x, helper);

        bool odd = true;
        BigO.Ops += odd ? 2 : 1;

        return answer*answer*x;
    }

}

double Solve(double x, int power)
{
    // log(x^n) = n * ln(x)  ->  x^n = e^(n * ln(x))
    double LogOfResult= power * Math.Log(x);
    BigO.Ops += 3;
    return Math.Exp( LogOfResult);
}


// =================== SOLUTION ===================