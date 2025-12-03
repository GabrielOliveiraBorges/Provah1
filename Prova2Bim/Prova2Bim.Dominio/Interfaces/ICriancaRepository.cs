using Prova2Bim.Dominio.Entidades;
using System.Collections.Generic;

namespace Prova2Bim.Dominio.Interfaces
{
    public interface ICriancaRepository
    {
        void Criar(Crianca crianca);
        void Atualizar(Crianca crianca);
        Crianca BuscarPorCpf(string cpf);
        List<Crianca> BuscarTodos();
    }
}