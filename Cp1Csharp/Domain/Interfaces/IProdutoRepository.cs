using System;
using System.Collections.Generic;
using System.Text;

namespace Cp1Csharp.Domain.Interfaces
{
    public interface IProdutoRepository
    {

        void Adicionar(Produto produto);
        IEnumerable<Produto> ListarTodos();
    }
}
