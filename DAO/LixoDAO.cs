using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using MiniTCC_banco_DS.Models;
using Conexao.DAO;

namespace MiniTCC_banco_DS.DAO
{
    // ===================== RESIDUO DAO =====================
    public class ResiduoDAO
    {
        public void Inserir(Residuo r)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "INSERT INTO residuo (id_residuo, nome, tipo, data_hora, confianca_identificacao) " +
                             "VALUES (@Id, @Nome, @Tipo, @DataHora, @ConfiancaIdentificacao)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", r.Id);
                    cmd.Parameters.AddWithValue("@Nome", r.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Tipo", r.Tipo ?? "");
                    cmd.Parameters.AddWithValue("@DataHora", r.DataHora);
                    cmd.Parameters.AddWithValue("@ConfiancaIdentificacao", r.ConfiancaIdentificacao);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Residuo> ListarTodos()
        {
            List<Residuo> lista = new List<Residuo>();

            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT id_residuo, nome, tipo, data_hora, confianca_identificacao FROM residuo ORDER BY data_hora DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Residuo r = new Residuo
                            {
                                Id = Convert.ToInt32(reader["id_residuo"]),
                                Nome = reader["nome"].ToString(),
                                Tipo = reader["tipo"].ToString(),
                                DataHora = Convert.ToDateTime(reader["data_hora"]),
                                ConfiancaIdentificacao = Convert.ToInt32(reader["confianca_identificacao"])
                            };
                            lista.Add(r);
                        }
                    }
                }
            }
            return lista;
        }

        public void Atualizar(Residuo r)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "UPDATE residuo SET nome = @Nome, tipo = @Tipo, " +
                             "data_hora = @DataHora, confianca_identificacao = @ConfiancaIdentificacao " +
                             "WHERE id_residuo = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", r.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Tipo", r.Tipo ?? "");
                    cmd.Parameters.AddWithValue("@DataHora", r.DataHora);
                    cmd.Parameters.AddWithValue("@ConfiancaIdentificacao", r.ConfiancaIdentificacao);
                    cmd.Parameters.AddWithValue("@Id", r.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Excluir(int id)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "DELETE FROM residuo WHERE id_residuo = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }

    // ===================== LIXEIRA DAO =====================
    public class LixeiraDAO
    {
        public void Inserir(Lixeira l)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "INSERT INTO lixeira (id_lixeira, nome, localizacao, status_) " +
                             "VALUES (@Id, @Nome, @Localizacao, @Status)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", l.Id);
                    cmd.Parameters.AddWithValue("@Nome", l.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Localizacao", l.Localizacao ?? "");
                    cmd.Parameters.AddWithValue("@Status", l.Status ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Lixeira> ListarTodos()
        {
            List<Lixeira> lista = new List<Lixeira>();

            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT id_lixeira, nome, localizacao, status_ FROM lixeira ORDER BY nome";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Lixeira l = new Lixeira
                            {
                                Id = Convert.ToInt32(reader["id_lixeira"]),
                                Nome = reader["nome"].ToString(),
                                Localizacao = reader["localizacao"].ToString(),
                                Status = reader["status_"].ToString()
                            };
                            lista.Add(l);
                        }
                    }
                }
            }
            return lista;
        }

        public void Atualizar(Lixeira l)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "UPDATE lixeira SET nome = @Nome, localizacao = @Localizacao, status_ = @Status " +
                             "WHERE id_lixeira = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", l.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Localizacao", l.Localizacao ?? "");
                    cmd.Parameters.AddWithValue("@Status", l.Status ?? "");
                    cmd.Parameters.AddWithValue("@Id", l.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Excluir(int id)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "DELETE FROM lixeira WHERE id_lixeira = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }

    // ===================== TIPO_RESIDUO DAO =====================
    public class TipoResiduoDAO
    {
        public void Inserir(TipoResiduo tr)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "INSERT INTO tipo_residuo (id_tipo, nome_tipo, descricao) " +
                             "VALUES (@Id, @NomeTipo, @Descricao)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", tr.Id);
                    cmd.Parameters.AddWithValue("@NomeTipo", tr.NomeTipo ?? "");
                    cmd.Parameters.AddWithValue("@Descricao", tr.Descricao ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<TipoResiduo> ListarTodos()
        {
            List<TipoResiduo> lista = new List<TipoResiduo>();

            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT id_tipo, nome_tipo, descricao FROM tipo_residuo ORDER BY nome_tipo";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TipoResiduo tr = new TipoResiduo
                            {
                                Id = Convert.ToInt32(reader["id_tipo"]),
                                NomeTipo = reader["nome_tipo"].ToString(),
                                Descricao = reader["descricao"].ToString()
                            };
                            lista.Add(tr);
                        }
                    }
                }
            }
            return lista;
        }

        public void Atualizar(TipoResiduo tr)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "UPDATE tipo_residuo SET nome_tipo = @NomeTipo, descricao = @Descricao " +
                             "WHERE id_tipo = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@NomeTipo", tr.NomeTipo ?? "");
                    cmd.Parameters.AddWithValue("@Descricao", tr.Descricao ?? "");
                    cmd.Parameters.AddWithValue("@Id", tr.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "DELETE FROM tipo_residuo WHERE id_tipo = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    // ===================== COMPARTIMENTO DAO =====================
    public class CompartimentoDAO
    {
        public void Inserir(Compartimento c)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "INSERT INTO compartimento (id_compartimento, nome, capacidade) " +
                             "VALUES (@Id, @Nome, @Capacidade)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@Nome", c.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Capacidade", c.Capacidade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Compartimento> ListarTodos()
        {
            List<Compartimento> lista = new List<Compartimento>();

            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT id_compartimento, nome, capacidade FROM compartimento ORDER BY nome";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Compartimento c = new Compartimento
                            {
                                Id = Convert.ToInt32(reader["id_compartimento"]),
                                Nome = reader["nome"].ToString(),
                                Capacidade = Convert.ToInt32(reader["capacidade"])
                            };
                            lista.Add(c);
                        }
                    }
                }
            }
            return lista;
        }

        public void Atualizar(Compartimento c)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "UPDATE compartimento SET nome = @Nome, capacidade = @Capacidade " +
                             "WHERE id_compartimento = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", c.Nome ?? "");
                    cmd.Parameters.AddWithValue("@Capacidade", c.Capacidade);
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "DELETE FROM compartimento WHERE id_compartimento = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    // ===================== REGISTRO DAO =====================
    public class RegistroDAO
    {
        // Registra um descarte chamando a Stored Procedure do MySQL.
        // A regra de negocio e o resultado ficam no banco de dados.
        public string RegistrarDescarte(Registro reg)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();

                using (var cmd = new MySqlCommand("sp_registrar_descarte", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_id_registro", reg.Id);
                    cmd.Parameters.AddWithValue("@p_data_hora", reg.DataHora);
                    cmd.Parameters.AddWithValue("@p_id_residuo", reg.IdResiduoFK);
                    cmd.Parameters.AddWithValue("@p_id_lixeira", reg.IdLixeiraFK);

                    object resultado = cmd.ExecuteScalar();
                    return resultado == null || resultado == DBNull.Value
                        ? "Descarte registrado"
                        : Convert.ToString(resultado);
                }
            }
        }

        public void Inserir(Registro reg)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "INSERT INTO registro (id_registro, data_hora, resultado, id_residuo_FK, id_lixeira_FK) " +
                             "VALUES (@Id, @DataHora, @Resultado, @IdResiduoFK, @IdLixeiraFK)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", reg.Id);
                    cmd.Parameters.AddWithValue("@DataHora", reg.DataHora);
                    cmd.Parameters.AddWithValue("@Resultado", reg.Resultado ?? "");
                    cmd.Parameters.AddWithValue("@IdResiduoFK", reg.IdResiduoFK);
                    cmd.Parameters.AddWithValue("@IdLixeiraFK", reg.IdLixeiraFK);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Registro> ListarTodos()
        {
            List<Registro> lista = new List<Registro>();

            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT id_registro, data_hora, resultado, id_residuo_FK, id_lixeira_FK FROM registro ORDER BY data_hora DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Registro reg = new Registro
                            {
                                Id = Convert.ToInt32(reader["id_registro"]),
                                DataHora = Convert.ToDateTime(reader["data_hora"]),
                                Resultado = reader["resultado"].ToString(),
                                IdResiduoFK = Convert.ToInt32(reader["id_residuo_FK"]),
                                IdLixeiraFK = Convert.ToInt32(reader["id_lixeira_FK"])
                            };
                            lista.Add(reg);
                        }
                    }
                }
            }
            return lista;
        }

        public void Atualizar(Registro reg)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "UPDATE registro SET data_hora = @DataHora, resultado = @Resultado, " +
                             "id_residuo_FK = @IdResiduoFK, id_lixeira_FK = @IdLixeiraFK " +
                             "WHERE id_registro = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@DataHora", reg.DataHora);
                    cmd.Parameters.AddWithValue("@Resultado", reg.Resultado ?? "");
                    cmd.Parameters.AddWithValue("@IdResiduoFK", reg.IdResiduoFK);
                    cmd.Parameters.AddWithValue("@IdLixeiraFK", reg.IdLixeiraFK);
                    cmd.Parameters.AddWithValue("@Id", reg.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Excluir(int id)
        {
            using (var conn = Conexao.DAO.Conexao.ObterConexao())
            {
                conn.Open();
                string sql = "DELETE FROM registro WHERE id_registro = @Id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}