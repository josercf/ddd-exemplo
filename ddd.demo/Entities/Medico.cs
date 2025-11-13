using System;

namespace ddd.demo.Entities;

public class Medico
{
    public Guid Id { get; }
    public string Nome { get; }
    public string Crm { get; }
    public string Especialidade { get; }

    public Medico(Guid id, string nome, string crm, string especialidade)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id inválido");

        Id = id;
        Nome = nome;
        Crm = crm;
        Especialidade = especialidade;
    }
}
