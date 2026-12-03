using System.Numerics;

namespace Conde.ErdosWoods;

/// <summary>
/// O juiz nao escolhe primo nenhum. Ele pega um a e confere o intervalo inteiro por mdc,
/// numero por numero. Para decidir um k sem a busca, ele usa o fato de que a resposta so
/// depende de a modulo P, o produto dos primos menores que k: testa todo a de 1 a P.
/// </summary>
public static class Juiz
{
    /// <summary>Todo numero de a + 1 ate a + k - 1 tem mdc maior que 1 com a ou com a + k?</summary>
    public static bool Intervalo(BigInteger a, int k)
    {
        for (int i = 1; i < k; i++)
        {
            var x = a + i;
            if (BigInteger.GreatestCommonDivisor(x, a) == 1 && BigInteger.GreatestCommonDivisor(x, a + k) == 1)
                return false;
        }
        return true;
    }

    static long Mdc(long x, long y) { while (y != 0) (x, y) = (y, x % y); return x; }

    /// <summary>O menor a de 1 ate o limite que funciona, testando um por um, ou 0.</summary>
    public static long MenorPorForcaBruta(int k, long limite)
    {
        for (long a = 1; a <= limite; a++)
        {
            bool ok = true;
            for (int i = 1; i < k && ok; i++)
                if (Mdc(a + i, a) == 1 && Mdc(a + i, a + k) == 1) ok = false;
            if (ok) return a;
        }
        return 0;
    }

    /// <summary>O produto dos primos menores que k.</summary>
    public static long Periodo(int k)
    {
        long p = 1;
        for (int q = 2; q < k; q++)
            if (Enumerable.Range(2, q - 2).All(d => q % d != 0)) p *= q;
        return p;
    }

    /// <summary>
    /// Decide k testando todo a de 1 ate o periodo. Para cada a, marca quais primos menores que k
    /// dividem a e quais dividem a + k, e confere cada i do intervalo. Devolve quantos a servem.
    /// </summary>
    public static long QuantosNoPeriodo(int k)
    {
        var primos = Enumerable.Range(2, Math.Max(0, k - 2)).Where(q => Enumerable.Range(2, q - 2).All(d => q % d != 0)).ToArray();
        long periodo = Periodo(k);
        var deI = new int[k];
        var deResto = new int[k];
        for (int i = 1; i < k; i++)
            for (int t = 0; t < primos.Length; t++)
            {
                if (i % primos[t] == 0) deI[i] |= 1 << t;
                if ((k - i) % primos[t] == 0) deResto[i] |= 1 << t;
            }
        long servem = 0;
        for (long a = 1; a <= periodo; a++)
        {
            int ma = 0, mf = 0;
            for (int t = 0; t < primos.Length; t++)
            {
                if (a % primos[t] == 0) ma |= 1 << t;
                if ((a + k) % primos[t] == 0) mf |= 1 << t;
            }
            bool ok = true;
            for (int i = 1; i < k && ok; i++)
                if ((deI[i] & ma) == 0 && (deResto[i] & mf) == 0) ok = false;
            if (ok) servem++;
        }
        return servem;
    }

    /// <summary>Impressao digital (quantidade, soma, hash base 1000003 mod 2^61 - 1) de uma lista.</summary>
    public static (int termos, long soma, long hash) Impressao(IEnumerable<int> lista)
    {
        const ulong m = (1UL << 61) - 1;
        ulong h = 0; long s = 0; int c = 0;
        foreach (int x in lista) { h = (ulong)(((UInt128)h * 1_000_003 + (ulong)x) % m); s += x; c++; }
        return (c, s, (long)h);
    }

    /// <summary>A059756 do b-file da OEIS: impressao dos termos ate 400, 1000, 2000 e 3000.</summary>
    public static readonly (int ate, int termos, long soma, long hash)[] OeisImpressoes =
    {
        (400, 78, 16_696, 1_192_262_187_822_776_443),
        (1000, 215, 112_873, 1_023_411_655_345_933_696),
        (2000, 431, 438_039, 25_634_357_632_636_936),
        (3000, 655, 993_464, 2_198_402_715_308_205_227),
    };

    /// <summary>A059756, os primeiros 12 termos, e A059757, o menor a de cada um, da OEIS.</summary>
    public static readonly int[] OeisPrimeiros = { 16, 22, 34, 36, 46, 56, 64, 66, 70, 76, 78, 86 };
    public static readonly BigInteger[] OeisMenores =
    {
        2184, 3521210, 47563752566, 12913165320, 21653939146794, 172481165966593120,
        BigInteger.Parse("808852298577787631376"), BigInteger.Parse("91307018384081053554"),
        BigInteger.Parse("1172783000213391981960"), BigInteger.Parse("26214699169906862478864"),
        BigInteger.Parse("27070317575988954996883440"), BigInteger.Parse("92274830076590427944007586984"),
    };
}
