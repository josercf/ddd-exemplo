using System;
using System.Collections.Generic;
using ddd.demo.Entities;
using ddd.demo.Enums;
using ddd.demo.ValueObjects;
using ddd.demo.Events;

namespace ddd.demo.Aggregates;

/// <summary>
/// AGGREGATE ROOT - Raiz de agregação que garante consistência
/// </summary>
public class Atendimento
{
    // Propriedades do agregado
    public Guid Id { get; }
    public Paciente Paciente { get; }
    public DateTime DataHoraAbertura { get; }
    public DateTime? DataHoraEncerramento { get; private set; }
    public StatusAtendimento Status { get; private set; }
    
    // Triagem
    public Prioridade? PrioridadeTriagem { get; private set; }
    public SinaisVitais? SinaisVitaisIniciais { get; private set; }
    public string? QueixaPrincipal { get; private set; }
    
    // Consulta
    public Medico? MedicoResponsavel { get; private set; }
    public string? Anamnese { get; private set; }
    public string? Diagnostico { get; private set; }
    
    // Coleções gerenciadas pelo agregado
    private readonly List<ExameSolicitado> _exames = new List<ExameSolicitado>();
    private readonly List<Prescricao> _prescricoes = new List<Prescricao>();
    
    public IReadOnlyCollection<ExameSolicitado> Exames => _exames.AsReadOnly();
    public IReadOnlyCollection<Prescricao> Prescricoes => _prescricoes.AsReadOnly();

    // Domain Events
    private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // Construtor - Abertura de Ficha
    public Atendimento(Paciente paciente)
    {
        if (paciente == null)
            throw new ArgumentNullException(nameof(paciente));

        Id = Guid.NewGuid();
        Paciente = paciente;
        DataHoraAbertura = DateTime.Now;
        Status = StatusAtendimento.AguardandoTriagem;

        AddDomainEvent(new AtendimentoAberto(Id, paciente.Id, DataHoraAbertura));
    }

    // Método da Triagem
    public void RealizarTriagem(Prioridade prioridade, SinaisVitais sinaisVitais, string queixaPrincipal)
    {
        if (Status != StatusAtendimento.AguardandoTriagem)
            throw new InvalidOperationException("Atendimento já passou da triagem");

        if (string.IsNullOrWhiteSpace(queixaPrincipal))
            throw new ArgumentException("Queixa principal é obrigatória");

        PrioridadeTriagem = prioridade ?? throw new ArgumentNullException(nameof(prioridade));
        SinaisVitaisIniciais = sinaisVitais ?? throw new ArgumentNullException(nameof(sinaisVitais));
        QueixaPrincipal = queixaPrincipal;
        Status = StatusAtendimento.AguardandoConsulta;

        AddDomainEvent(new TriagemRealizada(Id, prioridade, sinaisVitais.EstaEstavel()));
    }

    // Método para iniciar a Consulta
    public void IniciarConsulta(Medico medico)
    {
        if (Status != StatusAtendimento.AguardandoConsulta)
            throw new InvalidOperationException("Atendimento não está aguardando consulta");

        if (medico == null)
            throw new ArgumentNullException(nameof(medico));

        MedicoResponsavel = medico;
        Status = StatusAtendimento.EmConsulta;

        AddDomainEvent(new ConsultaIniciada(Id, medico.Id, DateTime.Now));
    }

    // Método para registrar diagnóstico
    public void RegistrarDiagnostico(string anamnese, string diagnostico)
    {
        if (Status != StatusAtendimento.EmConsulta)
            throw new InvalidOperationException("Consulta não está em andamento");

        if (string.IsNullOrWhiteSpace(diagnostico))
            throw new ArgumentException("Diagnóstico é obrigatório");

        Anamnese = anamnese;
        Diagnostico = diagnostico;

        AddDomainEvent(new DiagnosticoRegistrado(Id, diagnostico));
    }

    // Método para solicitar exame
    public void SolicitarExame(string tipoExame, string justificativa)
    {
        if (Status != StatusAtendimento.EmConsulta)
            throw new InvalidOperationException("Só é possível solicitar exames durante a consulta");

        var exame = new ExameSolicitado(tipoExame, justificativa);
        _exames.Add(exame);

        AddDomainEvent(new ExameSolicitadoEvent(Id, exame.Id, tipoExame));
    }

    // Método para prescrever medicamento
    public void PrescreverMedicamento(Prescricao prescricao)
    {
        if (Status != StatusAtendimento.EmConsulta)
            throw new InvalidOperationException("Só é possível prescrever durante a consulta");

        if (prescricao == null)
            throw new ArgumentNullException(nameof(prescricao));

        _prescricoes.Add(prescricao);

        AddDomainEvent(new MedicamentoPrescrito(Id, prescricao.Medicamento));
    }

    // Método para encerrar o atendimento
    public void EncerrarAtendimento()
    {
        if (Status == StatusAtendimento.Encerrado)
            throw new InvalidOperationException("Atendimento já está encerrado");

        if (Status != StatusAtendimento.EmConsulta)
            throw new InvalidOperationException("Atendimento precisa estar em consulta para ser encerrado");

        if (string.IsNullOrWhiteSpace(Diagnostico))
            throw new InvalidOperationException("Não é possível encerrar sem diagnóstico");

        DataHoraEncerramento = DateTime.Now;
        Status = StatusAtendimento.Encerrado;

        var tempoTotal = DataHoraEncerramento.Value - DataHoraAbertura;
        AddDomainEvent(new AtendimentoEncerrado(Id, DataHoraEncerramento.Value, tempoTotal));
    }

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
