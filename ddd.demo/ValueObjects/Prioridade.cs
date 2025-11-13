namespace ddd.demo.ValueObjects;

public class Prioridade
{
    public string Nivel { get; }
    public string Cor { get; }
    public int TempoMaximoEsperaMinutos { get; }

    private Prioridade(string nivel, string cor, int tempoMaximo)
    {
        Nivel = nivel;
        Cor = cor;
        TempoMaximoEsperaMinutos = tempoMaximo;
    }

    // Factory Methods para garantir valores válidos
    public static Prioridade Vermelho() => new Prioridade("Emergência", "Vermelho", 0);
    public static Prioridade Laranja() => new Prioridade("Muito Urgente", "Laranja", 10);
    public static Prioridade Amarelo() => new Prioridade("Urgente", "Amarelo", 60);
    public static Prioridade Verde() => new Prioridade("Pouco Urgente", "Verde", 120);
    public static Prioridade Azul() => new Prioridade("Não Urgente", "Azul", 240);

    public override string ToString() => $"{Cor} - {Nivel}";
}
