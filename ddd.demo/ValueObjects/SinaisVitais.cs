namespace ddd.demo.ValueObjects;

public class SinaisVitais
{
    public decimal PressaoArterialSistolica { get; }
    public decimal PressaoArterialDiastolica { get; }
    public decimal Temperatura { get; }
    public int FrequenciaCardiaca { get; }
    public int FrequenciaRespiratoria { get; }
    public decimal Saturacao { get; }

    public SinaisVitais(decimal pasSistolica, decimal pasDiastolica, decimal temperatura, 
                       int freqCardiaca, int freqRespiratoria, decimal saturacao)
    {
        PressaoArterialSistolica = pasSistolica;
        PressaoArterialDiastolica = pasDiastolica;
        Temperatura = temperatura;
        FrequenciaCardiaca = freqCardiaca;
        FrequenciaRespiratoria = freqRespiratoria;
        Saturacao = saturacao;
    }

    public bool EstaEstavel() => 
        PressaoArterialSistolica >= 90 && PressaoArterialSistolica <= 140 &&
        PressaoArterialDiastolica >= 60 && PressaoArterialDiastolica <= 90 &&
        Temperatura >= 36 && Temperatura <= 37.5m &&
        FrequenciaCardiaca >= 60 && FrequenciaCardiaca <= 100 &&
        Saturacao >= 95;

    public override string ToString() => 
        $"PA: {PressaoArterialSistolica}/{PressaoArterialDiastolica} | " +
        $"T: {Temperatura}°C | FC: {FrequenciaCardiaca} bpm | " +
        $"Sat: {Saturacao}%";
}
