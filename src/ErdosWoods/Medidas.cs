using System.Numerics;

namespace Conde.ErdosWoods;

/// <summary>Um numero de Erdos-Woods achado: a escolha, o a dela, e os nos que a busca gastou.</summary>
public sealed record Achado(int K, Escolha Escolha, BigInteger A, long Nos);

/// <summary>Os numeros do README.</summary>
public static class Medidas
{
    static readonly Dictionary<int, (List<Achado> sim, long nosNao)> cache = new();

    /// <summary>Todo k de 2 ate K: os de Erdos-Woods (com uma escolha cada) e os nos gastos nos que nao sao.</summary>
    public static (List<Achado> sim, long nosNao) Ate(int limite)
    {
        lock (cache)
        {
            if (cache.TryGetValue(limite, out var r)) return r;
            var partes = new (Achado? a, long nos)[limite + 1];
            Parallel.For(2, limite + 1, k =>
            {
                var c = new Cobertura(k);
                var e = c.Primeira();
                partes[k] = (e is null ? null : new Achado(k, e, e.MenorA(), c.Nos), c.Nos);
            });
            var sim = new List<Achado>();
            long nosNao = 0;
            for (int k = 2; k <= limite; k++)
            {
                if (partes[k].a is { } a) sim.Add(a); else nosNao += partes[k].nos;
            }
            cache[limite] = r = (sim, nosNao);
            return r;
        }
    }

    /// <summary>Quantos dos a achados o juiz aprova, conferindo o intervalo por mdc.</summary>
    public static int AprovadosPeloJuiz(int limite) => Ate(limite).sim.Count(x => Juiz.Intervalo(x.A, x.K));

    /// <summary>O menor a de k: o menor a entre todas as folhas da busca.</summary>
    public static (BigInteger menor, long folhas) Menor(int k)
    {
        BigInteger? m = null;
        long folhas = 0;
        new Cobertura(k).Todas(e =>
        {
            folhas++;
            var a = e.MenorA();
            if (m is null || a < m) m = a;
            return true;
        });
        return (m ?? 0, folhas);
    }

    /// <summary>A lista ate K bate com a impressao do b-file da A059756?</summary>
    public static bool BateComAOeis(int limite)
    {
        var imp = Juiz.OeisImpressoes.Single(x => x.ate == limite);
        var (t, s, h) = Juiz.Impressao(Ate(limite).sim.Select(x => x.K));
        return (t, s, h) == (imp.termos, imp.soma, imp.hash);
    }
}
