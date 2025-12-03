using System;
using System.Collections.Generic;
using System.Linq;

namespace Prova2Bim.Data.Repositories
{

    public class Crianca
    {
        public int Id { get; set; }
        public string CPF { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
    }

    public class InMemoryDbSet<T> : List<T>
    {
        public void Update(T item)
        {
            var idProp = typeof(T).GetProperty("Id");
            if (idProp != null)
            {
                var idValue = idProp.GetValue(item);
                var existing = this.FirstOrDefault(x =>
                {
                    var v = idProp.GetValue(x);
                    return v != null && v.Equals(idValue);
                });

                if (existing != null)
                {
                    var idx = this.IndexOf(existing);
                    this[idx] = item;
                    return;
                }
            }

            this.Add(item);
        }

    }


    public class AppDbContext
    {
        public InMemoryDbSet<Crianca> Criancas { get; } = new InMemoryDbSet<Crianca>();

        public void SaveChanges()
        {

        }

        public interface ICriancaRepository
        {
            void Criar(Crianca crianca);
            void Atualizar(Crianca crianca);
            Crianca BuscarPorCpf(string cpf);
            List<Crianca> BuscarTodos();
        }

        public class CriancaRepository : ICriancaRepository
        {
            private readonly AppDbContext _context;

            public CriancaRepository(AppDbContext context)
            {
                _context = context;
            }

            public void Criar(Crianca crianca)
            {
                _context.Criancas.Add(crianca);
                _context.SaveChanges();
            }

            public void Atualizar(Crianca crianca)
            {
                _context.Criancas.Update(crianca);
                _context.SaveChanges();
            }

            public Crianca BuscarPorCpf(string cpf)
            {
                return _context.Criancas.FirstOrDefault(x => x.CPF == cpf);
            }

            public List<Crianca> BuscarTodos()
            {
                return _context.Criancas.ToList();
            }
        }
    }
}