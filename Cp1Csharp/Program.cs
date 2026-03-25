using Cp1Csharp.Domain.Application.Services;
using Cp1Csharp.Domain.Infrastructure.Persistence;
using Cp1Csharp.Domain.Interfaces;
using System;

class Program
{
    static void Main (string[] args)
    {
        IProdutoRepository repository = new ProdutoRepository();
        ProdutoService service = new ProdutoService(repository);

        Console.WriteLine("----- Cadastro de Produto -----");

        Console.WriteLine("\nDigite os dados do Primeiro Produto:");

        Console.Write("Nome: ");
        string nome1 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        decimal preco1 = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int qtd1 = int.Parse(Console.ReadLine());

        Console.Write("Desconto Percentual (%): ");
        decimal desconto1 = decimal.Parse(Console.ReadLine());

        service.CadastrarNovoProduto(nome1, preco1, qtd1, desconto1);

        Console.WriteLine("\nDigite os dados do Produto 2:");

        Console.Write("Nome: ");
        string nome2 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        decimal preco2 = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int qtd2 = int.Parse(Console.ReadLine());

        Console.Write("Desconto (%): ");
        decimal desconto2 = decimal.Parse(Console.ReadLine());

        service.CadastrarNovoProduto(nome2, preco2, qtd2, desconto2);

        Console.WriteLine("\n=== Catálogo ===");
        service.ExibirCatalogo();

        var produtos = repository.ListarTodos();

        var lista = new System.Collections.Generic.List<Cp1Csharp.Domain.Produto>(produtos);

        var p1 = lista[0];
        var p2 = lista[1];

        Console.WriteLine("\n----- Comparação -----");

        if (p1.CalcularCustoFinal() > p2.CalcularCustoFinal())
        {
            Console.WriteLine($"Produto com maior custo final: {p1.Nome}");
        }
        else if (p2.CalcularCustoFinal() > p1.CalcularCustoFinal())
        {
            Console.WriteLine($"Produto com maior custo final: {p2.Nome}");
        }
        else
        {
            Console.WriteLine("Os dois produtos possuem o mesmo custo final.");
        }

        Console.WriteLine("\n----- Detalhes -----");
        p1.ExibirDados();
        p2.ExibirDados();
    }
}