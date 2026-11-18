using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dados;

namespace Negocio
{
    public class FornecedorBLL
    {
        private FornecedorDAL fornecedorDAL = new FornecedorDAL();

        // Método para inserir um fornecedor
        public void InserirFornecedor(string nome, string telefone, string endereco, string nif)
        {
            // Validações antes de chamar o DAL
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("O nome do fornecedor é obrigatório.");
            ValidarNIF(nif);

            // Chama o DAL para inserção
            fornecedorDAL.InserirFornecedor(nome, telefone, endereco, nif);
        }

        // Método para listar todos os fornecedores
        public DataTable ListarFornecedores()
        {
            return fornecedorDAL.ListarFornecedores();
        }

        // Método para atualizar um fornecedor existente
        public void AtualizarFornecedor(int fornecedorId, string nome, string telefone, string endereco, string nif)
        {
            if (fornecedorId <= 0) throw new ArgumentException("ID inválido.");
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("O nome do fornecedor é obrigatório.");
            ValidarNIF(nif);

            fornecedorDAL.AtualizarFornecedor(fornecedorId, nome, telefone, endereco, nif);
        }

        // A mesma regra é usada ao inserir e ao actualizar, por isso fica num só método.
        // NIF em Angola: 10 dígitos para empresas; nº do BI (14 caracteres) para pessoas singulares.
        private void ValidarNIF(string nif)
        {
            if (string.IsNullOrWhiteSpace(nif)) throw new ArgumentException("O NIF do fornecedor é obrigatório.");
            if (nif.Trim().Length < 9 || nif.Trim().Length > 14)
                throw new ArgumentException("O NIF deve ter entre 9 e 14 caracteres.");
        }

        // Método para deletar um fornecedor
        public void DeletarFornecedor(int fornecedorId)
        {
            if (fornecedorId <= 0) throw new ArgumentException("ID inválido.");

            // Regra de negócio: não se apaga um fornecedor que ainda tem produtos associados.
            if (fornecedorDAL.FornecedorTemProdutos(fornecedorId))
                throw new InvalidOperationException("Este fornecedor tem produtos associados e não pode ser eliminado.");

            fornecedorDAL.DeletarFornecedor(fornecedorId);
        }

        // Método para buscar fornecedor por nome
        public DataTable BuscarFornecedorPorNome(string nome)
        {
            return fornecedorDAL.BuscarFornecedorPorNome(nome);
        }

        // Método para buscar fornecedores por nome ou NIF
        public DataTable BuscarFornecedores(string termo)
        {
            return fornecedorDAL.BuscarFornecedores(termo);
        }

        // Método para buscar fornecedor por NIF
        public DataTable BuscarFornecedorPorNIF(string nif)
        {
            return fornecedorDAL.BuscarFornecedorPorNIF(nif);
        }
    }
}
