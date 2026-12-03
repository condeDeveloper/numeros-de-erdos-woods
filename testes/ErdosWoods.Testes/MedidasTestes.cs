using Conde.ErdosWoods;

namespace Conde.ErdosWoods.Testes;

/// <summary>Os numeros do README presos.</summary>
public class MedidasTestes
{
    [Fact]
    public void Ate_mil_sao_215_e_batem_com_a_OEIS()
    {
        Assert.Equal(78, Medidas.Ate(400).sim.Count);
        Assert.True(Medidas.BateComAOeis(400));
        Assert.Equal(215, Medidas.Ate(1000).sim.Count);
        Assert.True(Medidas.BateComAOeis(1000));
    }

    [Fact]
    public void Ate_mil_o_unico_impar_e_903()
    {
        Assert.Equal(new[] { 903 }, Medidas.Ate(1000).sim.Where(x => x.K % 2 == 1).Select(x => x.K));
    }

    [Fact]
    public void Todo_a_achado_ate_mil_passa_no_juiz()
    {
        Assert.Equal(215, Medidas.AprovadosPeloJuiz(1000));
    }

    [Fact]
    public void Os_doze_menores_comecos_sao_os_da_A059757()
    {
        var ks = Medidas.Ate(100).sim.Take(12).Select(x => x.K).ToArray();
        Assert.Equal(Juiz.OeisPrimeiros, ks);
        var menores = ks.Select(k => Medidas.Menor(k)).ToList();
        Assert.Equal(Juiz.OeisMenores, menores.Select(m => m.menor));
        Assert.Equal(new long[] { 2, 2, 2, 8, 4, 4, 4, 32, 32, 8, 64, 8 }, menores.Select(m => m.folhas));
    }
}
