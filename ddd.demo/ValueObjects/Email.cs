using System;
using System.Text.RegularExpressions;

namespace ddd.demo.ValueObjects;

public class Email
{
    public string Endereco { get; }

    public Email(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
            throw new ArgumentException("Email não pode ser vazio");

        if (!Regex.IsMatch(endereco, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Email inválido");

        Endereco = endereco.ToLower();
    }

    public static implicit operator Email(string endereco) => new Email(endereco);
    public static implicit operator string(Email email) => email.Endereco;

    public override string ToString() => Endereco;
}
