using System;
using System.Text.RegularExpressions;

namespace ddd.demo.ValueObjects;

public class Cpf
{
    public string Numero { get; }

    public Cpf(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("CPF não pode ser vazio");

        var cpfLimpo = Regex.Replace(numero, @"[^\d]", "");
        
        if (cpfLimpo.Length != 11)
            throw new ArgumentException("CPF deve conter 11 dígitos");

        Numero = cpfLimpo;
    }

    // Implicit operator - conversão automática de string para Cpf
    public static implicit operator Cpf(string numero) => new Cpf(numero);
    
    // Implicit operator - conversão automática de Cpf para string
    public static implicit operator string(Cpf cpf) => cpf.Numero;

    public override bool Equals(object? obj)
    {
        if (obj is Cpf outro)
            return Numero == outro.Numero;
        return false;
    }

    public override int GetHashCode() => Numero.GetHashCode();

    public override string ToString() => 
        $"{Numero.Substring(0, 3)}.{Numero.Substring(3, 3)}.{Numero.Substring(6, 3)}-{Numero.Substring(9, 2)}";
}
