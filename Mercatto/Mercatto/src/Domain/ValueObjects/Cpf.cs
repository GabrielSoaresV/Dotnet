using Mercatto.src.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Mercatto.src.Domain.ValueObjects
{
    public sealed class Cpf
    {
        public string Numero { get; }

        private Cpf(string numero)
        {
            Numero = numero;
        }

        public static Cpf Create(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new DomainException("O CPF não pode ser vazio.");

            numero = Regex.Replace(numero, @"[^\d]", "");

            if (numero.Length != 11)
                throw new DomainException("O CPF deve conter 11 dígitos.");

            if (!ValidarCpf(numero))
                throw new DomainException("CPF inválido.");

            return new Cpf(numero);
        }

        private static bool ValidarCpf(string cpf)
        {
            if (new string(cpf[0], cpf.Length) == cpf)
                return false;

            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if (cpf[9] - '0' != digito1)
                return false;

            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf[10] - '0' == digito2;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Cpf other)
                return Numero == other.Numero;

            return false;
        }

        public override int GetHashCode()
        {
            return Numero.GetHashCode();
        }

        public override string ToString()
        {
            return Convert.ToUInt64(Numero).ToString(@"000\.000\.000\-00");
        }

        public static bool operator ==(Cpf left, Cpf right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Cpf left, Cpf right)
        {
            return !(left == right);
        }
    }
}