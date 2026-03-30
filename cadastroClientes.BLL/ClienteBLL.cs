using System.Collections.Generic;
using CadastroClientes.Model;
using CadastroClientes.DAL;

namespace CadastroClientes.BLL
{
    public class ClienteBLL
    {
        private ClienteDAL dal = new ClienteDAL();

        public void Salvar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nome))
                throw new System.Exception("Nome é obrigatório.");
            dal.Salvar(cliente);
        }

        public List<Cliente> Listar() => dal.Listar();

        public void Atualizar(Cliente cliente)
        {
            if (cliente.Id <= 0)
                throw new System.Exception("Cliente inválido.");
            dal.Atualizar(cliente);
        }

        public void Excluir(int id)
        {
            if (id <= 0)
                throw new System.Exception("Id inválido.");
            dal.Excluir(id);
        }
    }
}