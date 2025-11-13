using System;
using ddd.demo.Enums;

namespace ddd.demo.Entities;

public class ExameSolicitado
{
    public Guid Id { get; }
    public string TipoExame { get; }
    public string Justificativa { get; }
    public DateTime DataSolicitacao { get; }
    public StatusExame Status { get; private set; }
    public string? Resultado { get; private set; }

    public ExameSolicitado(string tipoExame, string justificativa)
    {
        Id = Guid.NewGuid();
        TipoExame = tipoExame;
        Justificativa = justificativa;
        DataSolicitacao = DateTime.Now;
        Status = StatusExame.Solicitado;
    }

    public void RegistrarResultado(string resultado)
    {
        if (Status != StatusExame.EmAndamento)
            throw new InvalidOperationException("Exame precisa estar em andamento");

        Resultado = resultado;
        Status = StatusExame.Concluido;
    }

    public void IniciarExame()
    {
        if (Status != StatusExame.Solicitado)
            throw new InvalidOperationException("Exame já foi iniciado");

        Status = StatusExame.EmAndamento;
    }
}
