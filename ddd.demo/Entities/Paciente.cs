using System;
using ddd.demo.ValueObjects;

namespace ddd.demo.Entities;

public class Paciente
{
    public Guid Id { get; }
    public string Nome { get; }
    public Cpf Cpf { get; }
    public DateTime DataNascimento { get; }
    public Email Email { get; }

    public Paciente(Guid id, string nome, Cpf cpf, DateTime dataNascimento, Email email)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id inválido");
        
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio");

        Id = id;
        Nome = nome;
        Cpf = cpf;
        DataNascimento = dataNascimento;
        Email = email;
    }

    public int CalcularIdade()
    {
        var hoje = DateTime.Today;
        var idade = hoje.Year - DataNascimento.Year;
        if (DataNascimento.Date > hoje.AddYears(-idade)) idade--;
        return idade;
    }
}
