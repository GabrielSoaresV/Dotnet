using Mercatto.src.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Mercatto.src.Domain.ValueObjects
{
    public sealed class Email
    {
        public string Endereco { get; }

        private Email(string endereco)
        {
            Endereco = endereco;
        }

        public static Email Create(string endereco)
        {
            if (string.IsNullOrWhiteSpace(endereco))
                throw new DomainException("O e-mail não pode ser vazio.");

            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!regex.IsMatch(endereco))
                throw new DomainException("Formato de e-mail inválido.");

            return new Email(endereco.Trim().ToLower());
        }

        public override bool Equals(object? obj)
        {
            if (obj is Email other)
                return Endereco == other.Endereco;

            return false;
        }

        public override int GetHashCode()
        {
            return Endereco.GetHashCode();
        }

        public override string ToString()
        {
            return Endereco;
        }
    }
}