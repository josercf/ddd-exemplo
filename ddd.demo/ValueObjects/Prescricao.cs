using System;

namespace ddd.demo.ValueObjects;

public class Prescricao
{
    public string Medicamento { get; }
    public string Dosagem { get; }
    public string Frequencia { get; }
    public int DuracaoDias { get; }
    public string Observacoes { get; }

    public Prescricao(string medicamento, string dosagem, string frequencia, int duracaoDias, string observacoes = "")
    {
        if (string.IsNullOrWhiteSpace(medicamento))
            throw new ArgumentException("Medicamento não pode ser vazio");

        Medicamento = medicamento;
        Dosagem = dosagem;
        Frequencia = frequencia;
        DuracaoDias = duracaoDias;
        Observacoes = observacoes;
    }

    public override string ToString() => 
        $"{Medicamento} - {Dosagem} - {Frequencia} por {DuracaoDias} dias";
}
