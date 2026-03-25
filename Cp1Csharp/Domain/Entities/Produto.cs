using System;
using System.Collections.Generic;
using System.Text;

namespace Cp1Csharp.Domain
{
    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Quantidade { get; private set; }
        public decimal Desconto { get; private set; }

        public Produto(string nome, decimal preco, int quantidade, decimal desconto)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
            Desconto = desconto;
        }

        public decimal CalcularCustoTotal()
        {
            decimal custoTotal = Preco * Quantidade;
            return custoTotal;
        }

        public decimal CalcularCustoFinal()
        {
            decimal custoTotal = CalcularCustoTotal();

            if (custoTotal > 5000)
            {
                decimal custoFinal = custoTotal - (custoTotal * (Desconto / 100));
                return custoFinal;
            }

            return custoTotal;
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome do ProProduto: {Nome}\nCusto Total: R$ {CalcularCustoTotal():F2}\nDesconto: {Desconto}\nCusto Final: R$ {CalcularCustoFinal():F2}");
        }
    }
}
