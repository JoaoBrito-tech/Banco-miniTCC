using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using MiniTCC_banco_DS.Dados;

namespace MiniTCC_banco_DS
{
    /// <summary>
    /// Interação lógica para App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // Carregar dados do banco de dados ao iniciar a aplicação
            Repositorio.CarregarDosBancos();
        }
    }
}