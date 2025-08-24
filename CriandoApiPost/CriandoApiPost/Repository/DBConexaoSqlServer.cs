using Microsoft.Data.SqlClient;


namespace CriandoApiPost.Repository
{
    public class DBConexaoSqlServer
    {
        private SqlConnectionStringBuilder _builder = new SqlConnectionStringBuilder {
        DataSource = @"DESKTOP-KEQ3MBH\DBESTUDO_SAULLO",
        InitialCatalog = "EstudoApiClientes",
        IntegratedSecurity = true,
        TrustServerCertificate = true
        };

        private string _stringConexao => _builder.ConnectionString;
        private SqlConnection _conexao;

        protected SqlConnection Conectar()
        {
            _conexao = new SqlConnection(_stringConexao);

            if (_conexao.State == System.Data.ConnectionState.Closed)
                _conexao.Open();

            return _conexao;
        }
    }
}
