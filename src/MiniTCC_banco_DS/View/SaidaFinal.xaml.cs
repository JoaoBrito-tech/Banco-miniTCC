using System.Windows;
using MiniTCC_banco_DS.Dados;

namespace MiniTCC_banco_DS.View
{
    public partial class SaidaFinal : Window
    {
        public SaidaFinal()
        {
            InitializeComponent();
            AtualizarDados();
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            AtualizarDados();
        }

        private void AtualizarDados()
        {
            GridLixeiras.ItemsSource = Repositorio.Lixeiras;
            GridResiduos.ItemsSource = Repositorio.Residuos;
            GridRegistros.ItemsSource = Repositorio.Registros;
            GridTiposResiduo.ItemsSource = Repositorio.TiposResiduo;
            GridCompartimentos.ItemsSource = Repositorio.Compartimentos;

            TxtTotalLixeiras.Text = $"Total: {Repositorio.Lixeiras.Count}";
            TxtTotalResiduos.Text = $"Total: {Repositorio.Residuos.Count}";
            TxtTotalRegistros.Text = $"Total: {Repositorio.Registros.Count}";
            TxtTotalTiposResiduo.Text = $"Total: {Repositorio.TiposResiduo.Count}";
            TxtTotalCompartimentos.Text = $"Total: {Repositorio.Compartimentos.Count}";
        }
    }
}
