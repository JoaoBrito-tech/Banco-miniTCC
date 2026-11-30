using MiniTCC_banco_DS.DAO;
using MiniTCC_banco_DS.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace MiniTCC_banco_DS.Dados
{
    /// <summary>
    /// Repositório central em memória do sistema.
    /// Funciona como o "banco de dados" da aplicação: tudo o que é cadastrado
    /// nas telas é guardado aqui, e é sincronizado com o banco MySQL.
    /// </summary>
    public static class Repositorio
    {
        public static ObservableCollection<Lixeira> Lixeiras { get; } = new ObservableCollection<Lixeira>();
        public static ObservableCollection<Residuo> Residuos { get; } = new ObservableCollection<Residuo>();
        public static ObservableCollection<Registro> Registros { get; } = new ObservableCollection<Registro>();
        public static ObservableCollection<TipoResiduo> TiposResiduo { get; } = new ObservableCollection<TipoResiduo>();
        public static ObservableCollection<Compartimento> Compartimentos { get; } = new ObservableCollection<Compartimento>();

        // ---------- LIXEIRAS ----------
        public static void SalvarLixeira(Lixeira lixeira)
        {
            var existente = Lixeiras.FirstOrDefault(l => l.Id == lixeira.Id);
            if (existente != null)
            {
                existente.Nome = lixeira.Nome;
                existente.Localizacao = lixeira.Localizacao;
                existente.Status = lixeira.Status;
                // Sincronizar com banco
                new LixeiraDAO().Atualizar(existente);
            }
            else
            {
                Lixeiras.Add(lixeira);
                // Salvar no banco
                new LixeiraDAO().Inserir(lixeira);
            }
        }

        public static bool RemoverLixeira(int id)
        {
            var existente = Lixeiras.FirstOrDefault(l => l.Id == id);
            if (existente == null) return false;

            // Delete dependent records and the lixeira in one database transaction.
            new LixeiraDAO().Excluir(id);

            foreach (var registro in Registros.Where(r => r.IdLixeiraFK == id).ToList())
            {
                Registros.Remove(registro);
            }
            Lixeiras.Remove(existente);
            return true;
        }

        // ---------- RESÍDUOS ----------
        public static void SalvarResiduo(Residuo residuo)
        {
            var existente = Residuos.FirstOrDefault(r => r.Id == residuo.Id);
            if (existente != null)
            {
                existente.Nome = residuo.Nome;
                existente.Tipo = residuo.Tipo;
                existente.ConfiancaIdentificacao = residuo.ConfiancaIdentificacao;
                existente.DataHora = residuo.DataHora;
                // Sincronizar com banco
                new ResiduoDAO().Atualizar(existente);
            }
            else
            {
                Residuos.Add(residuo);
                // Salvar no banco
                new ResiduoDAO().Inserir(residuo);
            }
        }

        public static bool RemoverResiduo(int id)
        {
            var existente = Residuos.FirstOrDefault(r => r.Id == id);
            if (existente == null) return false;
            Residuos.Remove(existente);
            // Remover do banco
            new ResiduoDAO().Excluir(id);
            return true;
        }

        // ---------- REGISTROS ----------
        public static void SalvarRegistro(Registro registro)
        {
            var existente = Registros.FirstOrDefault(r => r.Id == registro.Id);
            if (existente != null)
            {
                existente.DataHora = registro.DataHora;
                existente.Resultado = registro.Resultado;
                // Sincronizar com banco
                new RegistroDAO().Atualizar(existente);
            }
            else
            {
                Registros.Add(registro);
                // Salvar no banco
                new RegistroDAO().Inserir(registro);
            }
        }

        public static bool RemoverRegistro(int id)
        {
            var existente = Registros.FirstOrDefault(r => r.Id == id);
            if (existente == null) return false;
            Registros.Remove(existente);
            // Remover do banco
            new RegistroDAO().Excluir(id);
            return true;
        }

        // ---------- TIPOS DE RESÍDUO ----------
        public static void SalvarTipoResiduo(TipoResiduo tipoResiduo)
        {
            var existente = TiposResiduo.FirstOrDefault(t => t.Id == tipoResiduo.Id);
            if (existente != null)
            {
                existente.NomeTipo = tipoResiduo.NomeTipo;
                existente.Descricao = tipoResiduo.Descricao;
                // Sincronizar com banco
                new TipoResiduoDAO().Atualizar(existente);
            }
            else
            {
                TiposResiduo.Add(tipoResiduo);
                // Salvar no banco
                new TipoResiduoDAO().Inserir(tipoResiduo);
            }
        }

        public static bool RemoverTipoResiduo(int id)
        {
            var existente = TiposResiduo.FirstOrDefault(t => t.Id == id);
            if (existente == null) return false;
            TiposResiduo.Remove(existente);
            // Remover do banco
            new TipoResiduoDAO().Excluir(id);
            return true;
        }

        // ---------- COMPARTIMENTOS ----------
        public static void SalvarCompartimento(Compartimento compartimento)
        {
            var existente = Compartimentos.FirstOrDefault(c => c.Id == compartimento.Id);
            if (existente != null)
            {
                existente.Nome = compartimento.Nome;
                existente.Capacidade = compartimento.Capacidade;
                // Sincronizar com banco
                new CompartimentoDAO().Atualizar(existente);
            }
            else
            {
                Compartimentos.Add(compartimento);
                // Salvar no banco
                new CompartimentoDAO().Inserir(compartimento);
            }
        }

        public static bool RemoverCompartimento(int id)
        {
            var existente = Compartimentos.FirstOrDefault(c => c.Id == id);
            if (existente == null) return false;
            Compartimentos.Remove(existente);
            // Remover do banco
            new CompartimentoDAO().Excluir(id);
            return true;
        }

        // ---------- CARREGAMENTO INICIAL ----------
        public static void CarregarDosBancos()
        {
            try
            {
                Lixeiras.Clear();
                foreach (var item in new LixeiraDAO().ListarTodos())
                    Lixeiras.Add(item);

                Residuos.Clear();
                foreach (var item in new ResiduoDAO().ListarTodos())
                    Residuos.Add(item);

                Registros.Clear();
                foreach (var item in new RegistroDAO().ListarTodos())
                    Registros.Add(item);

                TiposResiduo.Clear();
                foreach (var item in new TipoResiduoDAO().ListarTodos())
                    TiposResiduo.Add(item);

                Compartimentos.Clear();
                foreach (var item in new CompartimentoDAO().ListarTodos())
                    Compartimentos.Add(item);
            }
            catch
            {
                // Se houver erro na conexão, continua com as coleções vazias
            }
        }
    }
}