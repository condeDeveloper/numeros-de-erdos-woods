using System.Numerics;

namespace Conde.ErdosWoods;

/// <summary>Uma cobertura: os primos que dividem o comeco a, e os que dividem o fim a + k.</summary>
public sealed record Escolha(int K, int[] DividemA, int[] DividemFim)
{
    /// <summary>O menor a >= 1 com essa escolha, pelo teorema chines do resto.</summary>
    public BigInteger MenorA()
    {
        BigInteger a = 0, m = 1;
        foreach (int p in DividemA) (a, m) = Junta(a, m, 0, p);
        foreach (int p in DividemFim)
            if (!DividemA.Contains(p)) (a, m) = Junta(a, m, ((-K) % p + p) % p, p);
        return a == 0 ? m : a;
    }

    static (BigInteger, BigInteger) Junta(BigInteger a, BigInteger m, int r, int p)
    {
        // a + m t = r (mod p)
        var inv = BigInteger.ModPow(m % p, p - 2, p);
        var t = ((r - a % p) % p + p) % p * inv % p;
        return (a + m * t, m * p);
    }
}

/// <summary>
/// Um k e de Erdos-Woods quando existe a tal que todo numero de a + 1 ate a + k - 1 tem fator
/// em comum com a ou com a + k.
///
/// So os primos menores que k importam: um primo p >= k nao divide nenhum i de 1 a k - 1. Para
/// cada primo p < k a busca decide: p divide a (cobre os i multiplos de p), p divide a + k (cobre
/// os i com i = k mod p), ou nenhum dos dois. Os dois juntos so se p divide k, e ai cobrem o mesmo
/// conjunto. Escolhidos os primos, o a sai do teorema chines do resto.
///
/// A busca pega o i descoberto com MENOS opcoes e abre um ramo por opcao; no ramo da opcao j,
/// as opcoes anteriores ficam proibidas, para cada escolha aparecer num ramo so.
/// </summary>
public sealed class Cobertura
{
    readonly int k;
    readonly int[] primos;          // primos < k
    readonly List<int>[] fatI;      // indices dos primos que dividem i
    readonly List<int>[] fatResto;  // indices dos primos que dividem k - i (e nao dividem k)
    readonly bool[] divideK;
    readonly sbyte[] lado;          // 0 livre, 1 divide a, 2 divide a + k, -1 nenhum
    readonly bool[] proibeA, proibeFim;
    readonly int[] cobre;           // quantas escolhas cobrem cada i
    public long Nos { get; private set; }

    public Cobertura(int k)
    {
        this.k = k;
        var crivo = new bool[k + 1];
        var lista = new List<int>();
        for (int i = 2; i < k; i++)
        {
            if (crivo[i]) continue;
            lista.Add(i);
            for (int j = i * i; j <= k; j += i) crivo[j] = true;
        }
        primos = lista.ToArray();
        divideK = primos.Select(p => k % p == 0).ToArray();
        fatI = new List<int>[k];
        fatResto = new List<int>[k];
        for (int i = 1; i < k; i++)
        {
            fatI[i] = new List<int>();
            fatResto[i] = new List<int>();
            for (int t = 0; t < primos.Length; t++)
            {
                if (i % primos[t] == 0) fatI[i].Add(t);
                // se p divide k, p | k - i equivale a p | i: ja esta em fatI
                if (!divideK[t] && (k - i) % primos[t] == 0) fatResto[i].Add(t);
            }
        }
        lado = new sbyte[primos.Length];
        proibeA = new bool[primos.Length];
        proibeFim = new bool[primos.Length];
        cobre = new int[k];
    }

    /// <summary>A primeira escolha que cobre tudo, ou null se nao existe (k nao e de Erdos-Woods).</summary>
    public Escolha? Primeira()
    {
        Escolha? achou = null;
        Anda(e => { achou = e; return false; });
        return achou;
    }

    /// <summary>Todas as escolhas (folhas da busca); para cada uma, devolva false para parar.</summary>
    public void Todas(Func<Escolha, bool> recebe) => Anda(recebe);

    bool Anda(Func<Escolha, bool> recebe)
    {
        Nos++;
        // o i descoberto com menos opcoes
        int melhor = -1, menos = int.MaxValue;
        for (int i = 1; i < k; i++)
        {
            if (cobre[i] > 0) continue;
            int op = Opcoes(i).Count();
            if (op < menos) { menos = op; melhor = i; if (op == 0) break; }
        }
        if (melhor < 0) return recebe(Monta());
        if (menos == 0) return true;
        var opcoes = Opcoes(melhor).ToList();
        var proibidas = new List<(int t, bool fim)>();
        foreach (var (t, fim) in opcoes)
        {
            Poe(t, fim, +1);
            bool segue = Anda(recebe);
            Poe(t, fim, -1);
            if (!segue) { Desproibe(proibidas); return false; }
            if (fim) proibeFim[t] = true; else proibeA[t] = true;
            proibidas.Add((t, fim));
        }
        Desproibe(proibidas);
        return true;
    }

    void Desproibe(List<(int t, bool fim)> lista)
    {
        foreach (var (t, fim) in lista) { if (fim) proibeFim[t] = false; else proibeA[t] = false; }
    }

    IEnumerable<(int t, bool fim)> Opcoes(int i)
    {
        foreach (int t in fatI[i])
            if (lado[t] == 0 && !proibeA[t]) yield return (t, false);
        foreach (int t in fatResto[i])
            if (lado[t] == 0 && !proibeFim[t]) yield return (t, true);
    }

    void Poe(int t, bool fim, int sinal)
    {
        int p = primos[t];
        lado[t] = sinal > 0 ? (sbyte)(fim ? 2 : 1) : (sbyte)0;
        int r = fim ? k % p : 0; // cobre os i com i = r (mod p)
        for (int i = r == 0 ? p : r; i < k; i += p) cobre[i] += sinal;
    }

    Escolha Monta()
    {
        var a = new List<int>();
        var fim = new List<int>();
        for (int t = 0; t < primos.Length; t++)
        {
            if (lado[t] == 1) { a.Add(primos[t]); if (divideK[t]) fim.Add(primos[t]); }
            if (lado[t] == 2) fim.Add(primos[t]);
        }
        return new Escolha(k, a.ToArray(), fim.ToArray());
    }

    /// <summary>k e de Erdos-Woods?</summary>
    public static bool Eh(int k) => k >= 2 && new Cobertura(k).Primeira() is not null;
}
