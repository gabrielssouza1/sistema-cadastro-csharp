using SistemaCadastro.Domain.Pessoas;
using SistemaCadastro.Infrastructure.Repositories;

namespace SistemaCadastro.Application.Services
{
    public class PessoaService
    {
        private PessoaRepository _repository;

        public PessoaService()
        {
            _repository = new PessoaRepository();
        }

        public void Cadastrar(string nome, int idade)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("Nome inválido");

            if (idade <= 0)
                throw new Exception("Idade inválida");

            var pessoa = new Pessoa(nome, idade);
            _repository.Adicionar(pessoa);
        }

        public List<Pessoa> Listar()
        {
            return _repository.ObterTodos();
        }
    }
}
