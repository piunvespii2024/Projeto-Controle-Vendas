using System;
using System.Windows.Forms;
using CadastroClientes.UI; // Importa o namespace onde está o FormCadastroClientes

namespace ProjetoControleVendas
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal da aplicação.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicializa o formulário principal
            Application.Run(new FormCadastroClientes());
        }
    }
}