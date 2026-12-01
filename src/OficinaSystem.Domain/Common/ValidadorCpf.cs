namespace OficinaSystem.Domain.Common;

// Validação dos dígitos verificadores do CPF (algoritmo oficial da Receita Federal)
public static class ValidadorCpf
{
    public static string SomenteNumeros(string? cpf) =>
        new string((cpf ?? string.Empty).Where(char.IsDigit).ToArray());

    public static bool EhValido(string? cpf)
    {
        var numeros = SomenteNumeros(cpf);
        if (numeros.Length != 11 || numeros.Distinct().Count() == 1)
            return false;

        var digitos = numeros.Select(c => c - '0').ToArray();
        return digitos[9] == CalcularDigito(digitos, 9) && digitos[10] == CalcularDigito(digitos, 10);
    }

    // Gera os dois dígitos verificadores a partir dos 9 primeiros números
    public static string CompletarDigitos(string noveDigitos)
    {
        var digitos = noveDigitos.Select(c => c - '0').ToList();
        digitos.Add(CalcularDigito(digitos.ToArray(), 9));
        digitos.Add(CalcularDigito(digitos.ToArray(), 10));
        return string.Concat(digitos);
    }

    private static int CalcularDigito(int[] digitos, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
            soma += digitos[i] * (quantidade + 1 - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
