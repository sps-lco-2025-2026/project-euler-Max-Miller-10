using System.Runtime.CompilerServices;

static class Problem20
{
    public static void Solve()
    {
        int den = 1;
        int num = 1;
        foreach (int numerator in Enumerable.Range(10, 90))
        {
            foreach (int denominator in Enumerable.Range(numerator, 100 - numerator))
            {
                if (numerator % 10 == 0 || denominator % 10 == 0 || (numerator % 11 == 0 && denominator % 11 == 0))
                {
                    continue;
                }
                if (numerator % 10 == denominator / 10 && (float)(numerator / 10) / (float)(denominator % 10) == (float)(numerator) / (float)(denominator))
                {
                    num *= numerator;
                    den *= denominator;
                }
            }
        }
        Console.WriteLine(den / GCD(num, den));
    }

    static int GCD(int x, int y)
    {
        if (y == 0) return x;
        return (GCD(y, x % y));
    }
}