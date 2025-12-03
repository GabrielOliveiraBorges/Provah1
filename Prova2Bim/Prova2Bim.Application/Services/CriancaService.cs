namespace Prova2Bim.Application.Services
{
    public class Crianca
    {
        public string CPF { get; set; } = string.Empty;
        public bool TemAlergia { get; set; }
        public string? DescricaoAlergia { get; set; }
    }

    public interface ICriancaRepository
    {
        void Criar(Crianca crianca);
        void Atualizar(Crianca crianca);
        Crianca? BuscarPorCpf(string cpf);
        List<Crianca> BuscarTodos();
    }

    public interface ICriancaService
    {
        void Criar(Crianca crianca);
        void Atualizar(Crianca crianca);
        Crianca? BuscarPorCpf(string cpf);
        List<Crianca> BuscarTodos();
    }

    public class CriancaService : ICriancaService
    {
        private readonly ICriancaRepository _repo;

        public CriancaService(ICriancaRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public void Criar(Crianca crianca)
        {
            if (crianca == null)
                throw new ArgumentNullException(nameof(crianca));

            var existe = _repo.BuscarPorCpf(crianca.CPF);
            if (existe != null)
                throw new Exception("CPF já foi cadastrado!");

            if (crianca.TemAlergia && string.IsNullOrEmpty(crianca.DescricaoAlergia))
                throw new Exception("Descrição obrigatória!");

            _repo.Criar(crianca);
        }

        public void Atualizar(Crianca crianca)
        {
            if (crianca == null)
                throw new ArgumentNullException(nameof(crianca));

            if (crianca.TemAlergia && string.IsNullOrEmpty(crianca.DescricaoAlergia))
                throw new Exception("Descrição da alergia é obrigatória!");

            _repo.Atualizar(crianca);
        }

        public Crianca? BuscarPorCpf(string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
                return null;

            return _repo.BuscarPorCpf(cpf);
        }

        public List<Crianca> BuscarTodos()
        {
            return _repo.BuscarTodos();
        }
    }
}