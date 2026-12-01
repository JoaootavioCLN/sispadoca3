
using MySql.Data.MySqlClient;
using SisPadoca.Model;
using System.Data;
using System.Linq;

namespace SisPadoca.Controller
{
    public class ClienteController
    {
        private readonly ClienteDAO _dao = new ClienteDAO();

        private string Validar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.CPF) ||
                c.CPF.Count(char.IsDigit) != 11)
                return "Informe um CPF válido (11 dígitos).";

            if (string.IsNullOrWhiteSpace(c.Nome))
                return "Informe o nome do cliente!";

            if (string.IsNullOrWhiteSpace(c.Cep) ||
                c.Cep.Count(char.IsDigit) != 8)
                return "Informe um CEP válido!";

            if (string.IsNullOrWhiteSpace(c.Celular) ||
                c.Celular.Count(char.IsDigit) < 10)
                return "Informe um celular válido!";

            if (string.IsNullOrWhiteSpace(c.Email))
                return "Informe o e-mail do cliente!";

            if (string.IsNullOrWhiteSpace(c.Estado))
                return "Selecione um estado!";

            if (string.IsNullOrWhiteSpace(c.Cidade))
                return "Selecione uma cidade!";

            return null;
        }

        public string Salvar(Cliente c)
        {
            string erro = Validar(c);

            if (erro != null)
                return erro;

            try
            {
                _dao.Inserir(c);
                return null;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return "Já existe um cliente com este CPF.";
            }
            catch (Exception ex)
            {
                return "Erro ao salvar: " + ex.Message;
            }
        }

        public string Atualizar(Cliente c)
        {
            string erro = Validar(c);

            if (erro != null)
                return erro;

            try
            {
                _dao.AtualizarCliente(c);
                return null;
            }
            catch (Exception ex)
            {
                return "Erro ao atualizar: " + ex.Message;
            }
        }

        public string Excluir(string cpf)
        {
            try
            {
                int resultado = _dao.Excluir(cpf);

                if (resultado == 0)
                    return "Cliente não encontrado.";

                return null;
            }
            catch (Exception ex)
            {
                return "Erro ao excluir: " + ex.Message;
            }
        }

        public Cliente BuscarPorCPF(string cpf)
        {
            try
            {
                DataTable tabela = _dao.BuscarPorCPF(cpf);

                if (tabela.Rows.Count == 0)
                    return null;

                DataRow linha = tabela.Rows[0];

                return new Cliente
                {
                    CPF = linha["cpf"].ToString(),
                    Nome = linha["nome"].ToString(),
                    Sexo = linha["sexo"].ToString(),
                    Data_Nasc = Convert.ToDateTime(linha["data_nasc"]),
                    Celular = linha["celular"].ToString(),
                    Email = linha["email"].ToString(),
                    Cep = linha["cep"].ToString(),
                    Cidade = linha["cidade"].ToString(),
                    Estado = linha["estado"].ToString()
                };
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Erro ao buscar cliente: " + ex.Message);
            }
        }

        public DataTable Listar()
        {
            return _dao.ListarTodos();
        }

        public DataTable Buscar(string nome)
        {
            return _dao.BuscarPorNome(nome);
        }
    }
}
