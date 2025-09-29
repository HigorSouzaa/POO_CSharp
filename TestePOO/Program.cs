using WinFormsApp1.Model;

Banco banco = new Banco();

ClienteNormal c1 = new ClienteNormal(1, "Higor", "1898239983982");
ClienteNormal c2 = new ClienteNormal(2, "Carlos", "1898239983982");
ClienteNormal c3 = new ClienteNormal(3, "Paulo", "1898239983982");

ClienteVip c4 = new ClienteVip(1, "Anna", "1231381273");
ClienteVip c5 = new ClienteVip(2, "Brenda", "1231381273");
ClienteVip c6 = new ClienteVip(3, "Priscila", "1231381273");


banco.AdicionarCliente(c1);
banco.AdicionarCliente(c2);
banco.AdicionarCliente(c3);
banco.AdicionarCliente(c4);
banco.AdicionarCliente(c5);
banco.AdicionarCliente(c6);


banco.ListarClientes();