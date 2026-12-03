using System;
using System.Windows;
using MiniTCC_banco_DS.Dados;
using MiniTCC_banco_DS.Models;

namespace MiniTCC_banco_DS.View
{
    /// <summary>
    /// Tela da acao principal: registrar e validar um descarte.
    /// A decisao sobre o descarte e feita pela Stored Procedure no MySQL.
    /// </summary>
    public partial class CadastroRegistro : Window
    {
        public CadastroRegistro()
        {
            InitializeComponent();
            TxtDataHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Os dois envolvidos sao carregados a partir dos dados do banco.
            CmbResiduo.ItemsSource = Repositorio.Residuos;
            CmbLixeira.ItemsSource = Repositorio.Lixeiras;
        }

        private void BtnEnviar_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Informe um ID positivo e válido (número inteiro).", "Dados inválidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Residuo residuoSelecionado = CmbResiduo.SelectedItem as Residuo;
            if (residuoSelecionado == null)
            {
                MessageBox.Show("Selecione o resíduo que será descartado.", "Dados inválidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Lixeira lixeiraSelecionada = CmbLixeira.SelectedItem as Lixeira;
            if (lixeiraSelecionada == null)
            {
                MessageBox.Show("Selecione a lixeira que receberá o resíduo.", "Dados inválidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var registro = new Registro
            {
                Id = id,
                DataHora = DateTime.Now,
                IdResiduoFK = residuoSelecionado.Id,
                IdLixeiraFK = lixeiraSelecionada.Id
            };

            try
            {
                // SalvarRegistro chama RegistroDAO.RegistrarDescarte(),
                // que executa a Stored Procedure sp_registrar_descarte.
                Repositorio.SalvarRegistro(registro);

                MessageBox.Show(
                    "Registro realizado!" + Environment.NewLine +
                    "ID: " + registro.Id + Environment.NewLine +
                    "Resíduo: " + residuoSelecionado.Nome + Environment.NewLine +
                    "Lixeira: " + lixeiraSelecionada.Nome + Environment.NewLine +
                    "Resultado: " + registro.Resultado,
                    "Resultado do descarte", MessageBoxButton.OK, MessageBoxImage.Information);

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível registrar o descarte." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Erro ao registrar", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnApagar_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtId.Text, out int id))
            {
                MessageBox.Show("Informe o ID do registro que deseja apagar.", "ID inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (Repositorio.RemoverRegistro(id))
                {
                    MessageBox.Show("Registro removido com sucesso.", "Removido", MessageBoxButton.OK, MessageBoxImage.Information);
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Nenhum registro encontrado com esse ID.", "Não encontrado", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível apagar o registro." + System.Environment.NewLine + System.Environment.NewLine + ex.Message,
                    "Erro ao apagar", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimparCampos()
        {
            TxtId.Text = string.Empty;
            TxtDataHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            CmbResiduo.SelectedIndex = -1;
            CmbLixeira.SelectedIndex = -1;
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
