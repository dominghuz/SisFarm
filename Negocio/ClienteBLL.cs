using Dados;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ClienteBLL
    {
        ClienteDALL clienteDAL = new ClienteDALL();

        public void InserirCliente(string nome, string telefone, string endereco)
        {
            // Validações antes de chamar o DAL
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("O nome do cliente é obrigatório.");

            clienteDAL.InserirCliente(nome, telefone, endereco);
        }

        public DataTable ListarClientes()
        {
            return clienteDAL.ListarClientes();
        }

        public DataTable BuscarClientePorNome(string nome)
        {
            return clienteDAL.BuscarClientePorNome(nome);
        }

        public void AtualizarCliente(int clienteId, string nome, string telefone, string endereco)
        {
            if (clienteId <= 0) throw new ArgumentException("ID inválido.");
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("O nome do cliente é obrigatório.");

            clienteDAL.AtualizarCliente(clienteId, nome, telefone, endereco);
        }

        public void DeletarCliente(int clienteId)
        {
            if (clienteId <= 0) throw new ArgumentException("ID inválido.");

            // Regra de negócio: um cliente com vendas faz parte do histórico e não pode ser apagado.
            if (clienteDAL.ClienteTemVendas(clienteId))
                throw new InvalidOperationException("Este cliente tem vendas registadas e não pode ser eliminado.");

            clienteDAL.DeletarCliente(clienteId);
        }
    }
}
