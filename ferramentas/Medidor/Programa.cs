using System.Diagnostics;
using Conde.ErdosWoods;

if (args.Length == 0)
{
    Console.WriteLine("medidor <lista K|menores K|juiz K|tudo>");
    return 1;
}

int N(int i, int padrao) => args.Length > i ? int.Parse(args[i]) : padrao;
int falhas = 0;

switch (args[0])
{
    case "lista": Lista(N(1, 400)); break;
    case "menores": Menores(N(1, 46)); break;
    case "juiz": JuizNoPeriodo(N(1, 22)); break;
    case "tudo": Lista(3000); Menores(86); JuizNoPeriodo(24); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
return falhas == 0 ? 0 : 1;

void Lista(int k)
{
    var t = Stopwatch.StartNew();
    var (sim, nosNao) = Medidas.Ate(k);
    Console.WriteLine($"numeros de Erdos-Woods de 2 ate {k}: {sim.Count} ({t.Elapsed.TotalSeconds:F1} s)");
    Console.WriteLine(string.Join(", ", sim.Select(x => x.K)));
    Console.WriteLine($"impares: {string.Join(", ", sim.Where(x => x.K % 2 == 1).Select(x => x.K))}");
    Console.WriteLine($"nos da busca: {sim.Sum(x => x.Nos):N0} nos que sao, {nosNao:N0} nos que nao sao (provar que nao tem e o caro)");
    var maisCaro = sim.MaxBy(x => x.Nos)!;
    Console.WriteLine($"o sim mais caro: k = {maisCaro.K}, {maisCaro.Nos:N0} nos");
    Console.WriteLine($"primos usados na primeira escolha: de {sim.Min(x => x.Escolha.DividemA.Union(x.Escolha.DividemFim).Count())} a {sim.Max(x => x.Escolha.DividemA.Union(x.Escolha.DividemFim).Count())}");
    int aprovados = Medidas.AprovadosPeloJuiz(k);
    Console.WriteLine($"o a de cada escolha conferido por mdc no intervalo inteiro: {aprovados} de {sim.Count}");
    if (aprovados != sim.Count) falhas++;
    if (Juiz.OeisImpressoes.Any(x => x.ate == k))
    {
        bool bate = Medidas.BateComAOeis(k);
        if (!bate) falhas++;
        Console.WriteLine($"contra o b-file da A059756 ate {k}: {(bate ? "bate" : "NAO BATE")}");
    }
}

void Menores(int k)
{
    Console.WriteLine($"o menor comeco a de cada intervalo, k ate {k} (todas as folhas da busca)");
    var lista = Medidas.Ate(k).sim;
    for (int i = 0; i < lista.Count; i++)
    {
        var t = Stopwatch.StartNew();
        var (menor, folhas) = Medidas.Menor(lista[i].K);
        bool bate = i < Juiz.OeisMenores.Length && Juiz.OeisMenores[i] == menor && Juiz.OeisPrimeiros[i] == lista[i].K;
        if (!bate) falhas++;
        bool juiz = Juiz.Intervalo(menor, lista[i].K);
        if (!juiz) falhas++;
        Console.WriteLine($"   k = {lista[i].K,3}: a = {menor,32:N0}   {folhas,10:N0} folhas   A059757: {(bate ? "bate" : "NAO BATE")}   mdc: {(juiz ? "ok" : "NAO")}   {t.Elapsed.TotalSeconds:F1} s");
    }
}

void JuizNoPeriodo(int k)
{
    var t = Stopwatch.StartNew();
    Console.WriteLine($"juiz: todo a no periodo (produto dos primos menores que k), k de 2 ate {k}");
    for (int x = 2; x <= k; x++)
    {
        long servem = Juiz.QuantosNoPeriodo(x);
        bool busca = Cobertura.Eh(x);
        if ((servem > 0) != busca) falhas++;
        if (servem > 0 || x == k)
            Console.WriteLine($"   k = {x}: periodo {Juiz.Periodo(x):N0}, {servem:N0} comecos servem; a busca diz {(busca ? "sim" : "nao")}");
    }
    foreach (int x in new[] { 16, 22 })
    {
        long menor = Juiz.MenorPorForcaBruta(x, 10_000_000);
        Console.WriteLine($"   menor a por forca bruta (mdc um por um), k = {x}: {menor:N0}");
    }
    Console.WriteLine($"({t.Elapsed.TotalSeconds:F1} s)");
}
