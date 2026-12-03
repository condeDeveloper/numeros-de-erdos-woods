using Conde.ErdosWoods;

namespace Conde.ErdosWoods.Testes;

public class CoberturaTestes
{
    [Fact]
    public void Os_de_ate_cem()
    {
        var lista = Enumerable.Range(2, 99).Where(Cobertura.Eh).ToArray();
        Assert.Equal(new[] { 16, 22, 34, 36, 46, 56, 64, 66, 70, 76, 78, 86, 88, 92, 94, 96, 100 }, lista);
    }

    [Fact]
    public void A_escolha_do_16_da_um_a_que_o_juiz_aprova()
    {
        var e = new Cobertura(16).Primeira()!;
        Assert.True(Juiz.Intervalo(e.MenorA(), 16));
    }

    [Fact]
    public void Primo_que_divide_k_vai_para_os_dois_lados()
    {
        // em k = 16, o 2 divide a se e so se divide a + 16
        var e = new Cobertura(16).Primeira()!;
        Assert.Equal(e.DividemA.Contains(2), e.DividemFim.Contains(2));
    }

    [Fact]
    public void O_menor_a_do_16_e_2184()
    {
        Assert.Equal(2184, Medidas.Menor(16).menor);
    }

    [Fact]
    public void Ninguem_abaixo_de_16()
    {
        Assert.DoesNotContain(Enumerable.Range(2, 14), Cobertura.Eh);
    }
}
