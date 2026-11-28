using System.Windows;
using MiniTCC_banco_DS.Dados;

namespace MiniTCC_banco_DS.View
{
    /// <summary>
    /// Tela de Saída Final: reúne e exibe, de forma organizada, tudo o que foi
    /// cadastrado nas telas de Lixeira, Resíduo e Registro.
    /// </summary>
    public partial class SaidaFinal : Window
    {
        public SaidaFinal()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            // Recarregar dados do banco de dados
            Repositorio.CarregarDosBancos();

            // Ligar grids aos dados do repositório
            GridLixeiras.ItemsSource = Repositorio.Lixeiras;
            GridResiduos.ItemsSource = Repositorio.Residuos;
            GridRegistros.ItemsSource = Repositorio.Registros;
            GridTiposResiduo.ItemsSource = Repositorio.TiposResiduo;
            GridCompartimentos.ItemsSource = Repositorio.Compartimentos;

            // Atualizar totais
            TxtTotalLixeiras.Text = $"Total: {Repositorio.Lixeiras.Count}";
            TxtTotalResiduos.Text = $"Total: {Repositorio.Residuos.Count}";
            TxtTotalRegistros.Text = $"Total: {Repositorio.Registros.Count}";
            TxtTotalTiposResiduo.Text = $"Total: {Repositorio.TiposResiduo.Count}";
            TxtTotalCompartimentos.Text = $"Total: {Repositorio.Compartimentos.Count}";
        }

        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            CarregarDados();
            MessageBox.Show("Dados recarregados com sucesso do banco de dados!", "Atualização", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}