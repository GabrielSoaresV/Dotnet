using Mercatto.src.Domain.Exceptions;

namespace Mercatto.src.Domain.Entities
{

    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Estoque { get; private set; }

        public Produto(string nome, decimal preco, int estoqueInicial)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("O nome do produto não pode ser vazio.");

            if (preco <= 0)
                throw new DomainException("O preço deve ser maior que zero.");

            if (estoqueInicial < 0)
                throw new DomainException("O estoque inicial não pode ser negativo.");

            Id = Guid.NewGuid();
            Nome = nome;
            Preco = preco;
            Estoque = estoqueInicial;
        }

        public void Repor(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade para repor deve ser positiva.");

            Estoque += quantidade;
        }

        public void Debitar(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade para debitar deve ser positiva.");

            if (Estoque - quantidade < 0)
                throw new DomainException("Estoque insuficiente para realizar o débito.");

            Estoque -= quantidade;
        }
    }
}