
using System;
using CadastroLegado.Negocio;

namespace CadastroLegado.Setup
{
    internal class Program
    {
        private static void Main()
        {
            Console.Write("Nome do administrador: ");
            string nome = Console.ReadLine();

            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Senha: ");
            string senha = LerSenha();

            try
            {
                var service = new AutenticacaoService();
                service.CadastrarUsuario(nome, login, senha, "Administrador");

                Console.WriteLine(
                    "\nAdministrador criado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "\nErro ao criar administrador: " + ex.Message);
            }

            Console.ReadKey();
        }

        private static string LerSenha()
        {
            var senha = new System.Text.StringBuilder();

            while (true)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                    break;

                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (senha.Length > 0)
                        senha.Length--;

                    continue;
                }

                if (!char.IsControl(tecla.KeyChar))
                    senha.Append(tecla.KeyChar);
            }

            return senha.ToString();
        }
    }
}
