using MySql.Data.MySqlClient;

namespace Conexao.DAO
{
    public static class Conexao
    {
        // Connection String: O endereço do banco
        // SERVER: Onde o MySQL está rodando (localhost = esta máquina)
        // DATABASE: O nome do banco que criamos
        // UID/PWD: Usuário e senha do banco (root é o padrão)
        private static string stringConexao = "SERVER=localhost; DATABASE=lixeira_rec; UID=root; PWD=ebm060410;";

        // Método que retorna a "porta aberta" para o banco
        public static MySqlConnection ObterConexao()
        {
            return new MySqlConnection(stringConexao);
        }
    }
}