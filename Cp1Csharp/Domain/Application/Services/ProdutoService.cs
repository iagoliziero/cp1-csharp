using Cp1Csharp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cp1Csharp.Domain.Application.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public void CadastrarNovoProduto(string nome, decimal preco, int quantidade, decimal desconto)
        {
            Produto novoProduto = new Produto(nome, preco, quantidade, desconto);
            _produtoRepository.Adicionar(novoProduto);
        }

        public void ExibirCatalogo()
        {
            var todosProdutos = _produtoRepository.ListarTodos();
            foreach (var produto in todosProdutos)
            {
                Console.WriteLine($"Nome: {produto.Nome}, Quantidade: {produto.Quantidade}, Preço: {produto.Preco}");
            }
        }
    }
}
