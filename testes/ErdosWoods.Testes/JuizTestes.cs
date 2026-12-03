using Conde.ErdosWoods;

namespace Conde.ErdosWoods.Testes;

public class JuizTestes
{
    [Fact]
    public void O_intervalo_do_2184()
    {
        Assert.True(Juiz.Intervalo(2184, 16));
        Assert.False(Juiz.Intervalo(2183, 16));
    }

    [Fact]
    public void A_forca_bruta_acha_2184_um_por_um()
    {
        Assert.Equal(2184, Juiz.MenorPorForcaBruta(16, 100_000));
        Assert.Equal(0, Juiz.MenorPorForcaBruta(15, 30_030));
    }

    [Fact]
    public void No_periodo_do_16_so_dois_comecos_servem()
    {
        Assert.Equal(30_030, Juiz.Periodo(16));
        Assert.Equal(2, Juiz.QuantosNoPeriodo(16));
        Assert.Equal(0, Juiz.QuantosNoPeriodo(15));
    }

    [Fact]
    public void O_juiz_do_periodo_e_a_busca_concordam_ate_22()
    {
        for (int k = 2; k <= 22; k++)
            Assert.Equal(Juiz.QuantosNoPeriodo(k) > 0, Cobertura.Eh(k));
    }

    [Fact]
    public void Os_dois_comecos_do_16_sao_espelho_um_do_outro()
    {
        // se a serve, -a - 16 (mod 30030) tambem serve: o intervalo lido de tras para a frente
        Assert.True(Juiz.Intervalo(30_030 - 2184 - 16, 16));
    }
}
