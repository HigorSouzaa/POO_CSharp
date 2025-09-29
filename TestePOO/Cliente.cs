using System;

namespace WinFormsApp1.Model
{
    public abstract class Cliente
    {
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public string Telefone { get; set; }
        protected string LimiteCredito { get; set; }


        protected Cliente(int codigo, string nome, string telefone)
        {
            Codigo = codigo;
            Nome = nome;
            Telefone = telefone;
        }

        public abstract bool Validar();

        public abstract string ObterTipoCliente();

        public virtual string Resumo()
        {
            return $"{Nome} - {Telefone}";
        }

        public virtual string GetLimiteCredito()
        {
            return LimiteCredito;
        }

    }

    public class ClienteNormal : Cliente

    {
        public ClienteNormal(int codigo, string nome, string telefone)
        : base(codigo, nome, telefone) 
        {
            LimiteCredito = "Baixo";
        }
       

        public override string GetLimiteCredito()
        {
           return LimiteCredito;
        }

        public override bool Validar()
        {
            return !string.IsNullOrWhiteSpace(Nome) &&
                   !string.IsNullOrWhiteSpace(Telefone);
        }

        public override string Resumo()
        {
            return $"Cliente: {Nome}, Telefone: {Telefone}";
        }

        public override string ObterTipoCliente()
        {
            return "Cliente Normal";
        }

        
    }

    public class ClienteVip : Cliente

    {
        public ClienteVip(int codigo, string nome, string telefone)
        : base(codigo, nome, telefone) 
        {
            LimiteCredito = "Médio";
        }


        public override string GetLimiteCredito()
        {
          
            return LimiteCredito;
        }

        public override bool Validar()
        {
            return !string.IsNullOrWhiteSpace(Nome) &&
                   !string.IsNullOrWhiteSpace(Telefone);
        }

        public override string Resumo()
        {
            return $"Cliente Vip: {Nome}, Telefone: {Telefone}";
        }

        public override string ObterTipoCliente()
        {
            return "Cliente Vip";
        }

    }
}
