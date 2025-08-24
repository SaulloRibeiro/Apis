using CriandoApiPost.Services;
using System.Linq;


public class ValidarCpfServices : IValidarDocumento
{
    private static bool IsNumeros(string cpf)
    {
        int cont = 0;

        foreach(char c in cpf)
        {
            if (char.IsDigit(c))
                cont++;
            else
                break;
        }

        return (cont == 11);
    }

    private static int[] ConverterStringEmArrayCaracteresNumericos(string cpf)
    {
        return cpf.ToCharArray().Select(c => int.Parse(c.ToString())).ToArray();
    }

    private static int CalcularDigitosCpf(int soma)
    {
        int calculo = (soma * 10) % 11;
        return (calculo == 10 || calculo == 11) ? 0 : calculo;
    }


    public bool IsValidoDocumento(string documento)
    {

        if (!IsNumeros(documento) || documento.Length != 11)
            return false;

        int count = 10;
        int soma = 0;
        int somatoria = 0;
        int decimoDigitoCpf;
        int decimoPrimeiroDigitoCpf;
        int[] digitosCpf = ConverterStringEmArrayCaracteresNumericos(documento);

        for(int index = 0; index < 9; index++)
        {
            soma = digitosCpf[index] * count;
            somatoria += soma;
            count--;
        }

        decimoDigitoCpf = CalcularDigitosCpf(somatoria);

        somatoria = 0;
        count = 11;

        for(int index = 0; index < 10; index++)
        {
            soma = digitosCpf[index] * count;
            somatoria += soma;
            count--;
        }

        decimoPrimeiroDigitoCpf = CalcularDigitosCpf(somatoria);

        return (digitosCpf[9] == decimoDigitoCpf && digitosCpf[10] == decimoPrimeiroDigitoCpf);

    }

}
