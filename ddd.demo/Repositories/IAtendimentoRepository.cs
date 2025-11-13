using System;
using System.Collections.Generic;
using ddd.demo.Aggregates;

namespace ddd.demo.Repositories;

/// <summary>
/// REPOSITORY INTERFACE - Contrato de persistência
/// </summary>
public interface IAtendimentoRepository
{
    void Salvar(Atendimento atendimento);
    Atendimento BuscarPorId(Guid id);
    IEnumerable<Atendimento> BuscarPorPaciente(Guid pacienteId);
    IEnumerable<Atendimento> BuscarAtendimentosAbertos();
}
