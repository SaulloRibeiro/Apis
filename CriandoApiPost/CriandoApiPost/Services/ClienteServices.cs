using CriandoApiPost.Domain;
using CriandoApiPost.Repository;
using CriandoApiPost.Repository.Interfaces;

namespace CriandoApiPost.Services
{
    public class ClienteServices
    {

        private static bool ValidarNome(string nome)
        {
            return string.IsNullOrWhiteSpace(nome) ? throw new Exception("O campo nome esta vazio!") : true;
        }

        private static bool ValidarCpf(string cpf)
        {
            IValidarDocumento validarDocumento = new ValidarCpfServices();
            return (validarDocumento.IsValidoDocumento(cpf)) ? true : throw new Exception("Cpf invalido!");

           
        }

        public static void CadasTrarCliente(string nome, string cpf, int ? idade)
        {
            try
            {
                ValidarNome(nome);
                ValidarCpf(cpf);

                Cliente cliente = new Cliente(nome,cpf,idade);

                IClienteRepository clienteRepository = new ClienteRepository();
                clienteRepository.AddCliente(cliente);
            }

            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Cliente GetCliente(string cpf)
        {
            try
            {
                ValidarCpf(cpf);
                IClienteRepository clienteRepository = new ClienteRepository();

                Cliente cliente = clienteRepository.GetCliente(cpf);
                return cliente;

            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

    }
}
