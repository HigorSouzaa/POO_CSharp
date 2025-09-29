using System;

namespace WinFormsApp1.Model
{
    public class Banco
    {
        private List<Cliente> clientes;

        public Banco()
        {
            clientes = new List<Cliente>();
        }

        // Adiciona um cliente à lista
        public void AdicionarCliente(Cliente cliente)
        {
            clientes.Add(cliente);
            Console.WriteLine("Cliente adicionado com sucesso!");
        }

        // Remove cliente pelo Id
        

        // Lista todos os clientes
        public void ListarClientes()
        {
            Console.WriteLine("Lista de clientes:");
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"{cliente.Resumo()} ---- Limite de Credito = {cliente.GetLimiteCredito()}");
                Console.WriteLine("------------------------------------------------------------------------------------");
            }
        }
    }

}
