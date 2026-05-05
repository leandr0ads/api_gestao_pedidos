namespace ApiGestaoPedidos.Domain.Clientes;

public static class ValidadorDocumento
{
    public static bool DocumentoValido(string documento)
    {
        var numeros = ApenasNumeros(documento);

        return numeros.Length switch
        {
            11 => CpfValido(numeros),
            14 => CnpjValido(numeros),
            _ => true
        };
    }

    private static string ApenasNumeros(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    private static bool CpfValido(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            return false;

        var soma = 0;

        for (var i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        if ((cpf[9] - '0') != digito1)
            return false;

        soma = 0;

        for (var i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return (cpf[10] - '0') == digito2;
    }

    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var soma = 0;

        for (var i = 0; i < 12; i++)
            soma += (cnpj[i] - '0') * pesos1[i];

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        if ((cnpj[12] - '0') != digito1)
            return false;

        soma = 0;

        for (var i = 0; i < 13; i++)
            soma += (cnpj[i] - '0') * pesos2[i];

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return (cnpj[13] - '0') == digito2;
    }
}