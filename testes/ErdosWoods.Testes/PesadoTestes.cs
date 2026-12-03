using Conde.ErdosWoods;

namespace Conde.ErdosWoods.Testes;

/// <summary>Os casos de minuto: rodam so no job 'pesado' do CI.</summary>
[Trait("Category", "Pesado")]
public class PesadoTestes
{
    [Fact]
    public void Ate_tres_mil_sao_655_e_so_dois_impares()
    {
        var sim = Medidas.Ate(3000).sim;
        Assert.Equal(655, sim.Count);
        Assert.True(Medidas.BateComAOeis(3000));
        Assert.Equal(new[] { 903, 2545 }, sim.Where(x => x.K % 2 == 1).Select(x => x.K));
        Assert.Equal(655, Medidas.AprovadosPeloJuiz(3000));
    }

    [Fact]
    public void No_periodo_do_24_nenhum_comeco_serve()
    {
        Assert.Equal(223_092_870, Juiz.Periodo(24));
        Assert.Equal(0, Juiz.QuantosNoPeriodo(24));
        Assert.False(Cobertura.Eh(24));
    }

    [Fact]
    public void A_forca_bruta_acha_o_menor_do_22()
    {
        Assert.Equal(3_521_210, Juiz.MenorPorForcaBruta(22, 10_000_000));
        Assert.Equal(2, Juiz.QuantosNoPeriodo(22));
    }
}
