using System.Data;
using CriandoApiPost.Domain;
using CriandoApiPost.Repository.Interfaces;
using Microsoft.Data.SqlClient;

namespace CriandoApiPost.Repository
{
    public class ClienteRepository : DBConexaoSqlServer, IClienteRepository
    {

        public void AddCliente(Cliente cliente)
        {
            try
            {
                using (var conexao = Conectar())
                {
                    SqlCommand command = new SqlCommand(
                        "INSERT INTO Clientes (nome_cliente, cpf_cliente, idade_cliente)" +
                        "VALUES (@nome, @cpf, @idade)", conexao);

                    command.Parameters.AddWithValue("@nome", cliente.Nome);
                    command.Parameters.AddWithValue("@cpf", cliente.Cpf);
                    command.Parameters.AddWithValue("@idade", cliente.Idade);

                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException e)
            {
                throw new Exception($"Error em adicionar cliente: {e.Message}");
            }
        }


        public Cliente GetCliente(string cpf)
        {
            Cliente cliente = null;

            try
            {
                using (var conexao = Conectar())
                {
                    SqlCommand command = new SqlCommand(
                        "SELECT nome_cliente, cpf_cliente, idade_cliente FROM Clientes WHERE cpf_cliente = @CPF",
                        conexao);

                    command.Parameters.AddWithValue("@CPF", cpf);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nome = reader.GetString("nome_cliente");
                            string cpfCliente = reader.GetString("cpf_cliente");
                            int? idade = (reader.IsDBNull(reader.GetOrdinal("idade_cliente"))) ? (int?)null : reader.GetInt32("idade_cliente"); 
                            cliente = new Cliente(nome, cpfCliente, idade);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Error em tentar consultar a base de dados: {e.Message}");
            }

            return cliente;
        }

    }
}
