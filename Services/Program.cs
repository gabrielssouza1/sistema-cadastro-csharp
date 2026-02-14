using SistemaCadastro.Application.Services;

class Program
{
    static void Main()
    {
        var service = new PessoaService();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("1 - Cadastrar");
            Console.WriteLine("2 - Listar");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Nome: ");
                    var nome = Console.ReadLine();

                    Console.Write("Idade: ");
                    var idade = int.Parse(Console.ReadLine());

                    service.Cadastrar(nome, idade);
                    break;

                case "2":
                    var pessoas = service.Listar();

                    foreach (var p in pessoas)
                        Console.WriteLine($"{p.Nome} - {p.Idade}");

                    Console.ReadKey();
                    break;

                case "3":
                    return;
            }
        }
    }
}
