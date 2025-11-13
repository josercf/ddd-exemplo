using System;
using ddd.demo.Aggregates;
using ddd.demo.Entities;
using ddd.demo.ValueObjects;

// ============================================================================
// BOUNDED CONTEXT: Atendimento Médico
// Este contexto poderia ser um microsserviço independente responsável
// por gerenciar o ciclo de vida de um atendimento hospitalar
// ============================================================================

namespace ddd.demo;

public class Program
    {
    public static void Main()
    {
        Console.WriteLine("=== SISTEMA DE ATENDIMENTO HOSPITALAR - DDD ===\n");

        // 1. ABERTURA DE FICHA
        Console.WriteLine("1. ABERTURA DE FICHA");
        Console.WriteLine("--------------------");
        
        var paciente = new Paciente(
            id: Guid.NewGuid(),
            nome: "João Silva",
            cpf: "12345678901", // Usando implicit operator
            dataNascimento: new DateTime(1985, 5, 15),
            email: "joao.silva@email.com" // Usando implicit operator
        );

        Console.WriteLine($"Paciente: {paciente.Nome}");
        Console.WriteLine($"CPF: {paciente.Cpf}"); // ToString formatado
        Console.WriteLine($"Idade: {paciente.CalcularIdade()} anos");
        Console.WriteLine($"Email: {paciente.Email}\n");

        var atendimento = new Atendimento(paciente);
        Console.WriteLine($"Atendimento aberto - ID: {atendimento.Id}");
        Console.WriteLine($"Status: {atendimento.Status}\n");

        // 2. TRIAGEM
        Console.WriteLine("2. TRIAGEM");
        Console.WriteLine("----------");
        
        var sinaisVitais = new SinaisVitais(
            pasSistolica: 130,
            pasDiastolica: 85,
            temperatura: 37.2m,
            freqCardiaca: 88,
            freqRespiratoria: 18,
            saturacao: 97
        );

        Console.WriteLine($"Sinais Vitais: {sinaisVitais}");
        Console.WriteLine($"Paciente está estável: {sinaisVitais.EstaEstavel()}");

        var prioridade = Prioridade.Amarelo();
        Console.WriteLine($"Prioridade: {prioridade}");
        
        atendimento.RealizarTriagem(
            prioridade,
            sinaisVitais,
            "Dor abdominal intensa há 3 horas"
        );

        Console.WriteLine($"Status: {atendimento.Status}");
        Console.WriteLine($"Queixa: {atendimento.QueixaPrincipal}\n");

        // 3. CONSULTA MÉDICA
        Console.WriteLine("3. CONSULTA MÉDICA");
        Console.WriteLine("------------------");
        
        var medico = new Medico(
            id: Guid.NewGuid(),
            nome: "Dra. Maria Santos",
            crm: "CRM/SP 123456",
            especialidade: "Clínica Geral"
        );

        Console.WriteLine($"Médico: {medico.Nome} - {medico.Especialidade}");
        
        atendimento.IniciarConsulta(medico);
        Console.WriteLine($"Status: {atendimento.Status}\n");

        // 4. DIAGNÓSTICO
        atendimento.RegistrarDiagnostico(
            anamnese: "Paciente relata dor abdominal em QID, iniciada há 3h. Nega febre, náuseas ou vômitos.",
            diagnostico: "Apendicite aguda - suspeita"
        );

        Console.WriteLine($"Diagnóstico: {atendimento.Diagnostico}\n");

        // 5. SOLICITAÇÃO DE EXAMES
        Console.WriteLine("4. EXAMES SOLICITADOS");
        Console.WriteLine("---------------------");
        
        atendimento.SolicitarExame(
            "Hemograma Completo",
            "Investigação de processo infeccioso"
        );
        
        atendimento.SolicitarExame(
            "Ultrassom de Abdome",
            "Confirmação de apendicite"
        );

        foreach (var exame in atendimento.Exames)
        {
            Console.WriteLine($"- {exame.TipoExame} ({exame.Status})");
        }
        Console.WriteLine();

        // 6. PRESCRIÇÕES
        Console.WriteLine("5. PRESCRIÇÕES");
        Console.WriteLine("--------------");
        
        atendimento.PrescreverMedicamento(new Prescricao(
            medicamento: "Dipirona",
            dosagem: "500mg",
            frequencia: "6/6 horas",
            duracaoDias: 3,
            observacoes: "Tomar se dor"
        ));

        atendimento.PrescreverMedicamento(new Prescricao(
            medicamento: "Omeprazol",
            dosagem: "20mg",
            frequencia: "1x ao dia (manhã)",
            duracaoDias: 7
        ));

        foreach (var prescricao in atendimento.Prescricoes)
        {
            Console.WriteLine($"- {prescricao}");
        }
        Console.WriteLine();

        // 7. ENCERRAMENTO
        Console.WriteLine("6. ENCERRAMENTO");
        Console.WriteLine("---------------");
        
        atendimento.EncerrarAtendimento();
        
        Console.WriteLine($"Status: {atendimento.Status}");
        Console.WriteLine($"Encerrado em: {atendimento.DataHoraEncerramento}");
        
        if (atendimento.DataHoraEncerramento.HasValue)
        {
            var tempoTotal = atendimento.DataHoraEncerramento.Value - atendimento.DataHoraAbertura;
            Console.WriteLine($"Tempo total: {tempoTotal.TotalMinutes:F0} minutos\n");
        }

        // 8. DOMAIN EVENTS
        Console.WriteLine("7. DOMAIN EVENTS GERADOS");
        Console.WriteLine("------------------------");
        
        foreach (var evento in atendimento.DomainEvents)
        {
            Console.WriteLine($"- {evento.GetType().Name} às {evento.OcurredAt:HH:mm:ss}");
        }

        Console.WriteLine("\n=== FIM DA SIMULAÇÃO ===");
    }
}