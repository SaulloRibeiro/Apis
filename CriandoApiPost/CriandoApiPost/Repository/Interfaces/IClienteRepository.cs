using CriandoApiPost.Domain;

namespace CriandoApiPost.Repository.Interfaces
{
    public interface IClienteRepository
    {
        void AddCliente(Cliente clinete);
        Cliente GetCliente(string cpf);

    }
}
