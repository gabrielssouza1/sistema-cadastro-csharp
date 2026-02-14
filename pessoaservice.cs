using System;
using System.Collections.Generic;
using System.IO;

public class PessoaService
{
    private string caminhoArquivo = "cadastros.txt";

    public void Cadastrar()
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Idade: ");
        int idade = int.Parse(Console.ReadLine());

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Pessoa pessoa = new Pessoa
        {
            Nome = nome,
            Idade = idade,
            Email = email
        };

        string linha = $"{pessoa.Nome};{pessoa.Idade};{pessoa.Email}";
        File.AppendAllText(caminhoArquivo, linha + Environment.NewLine);

        Console.WriteLine("\nCadastro salvo com sucesso!");
        Console.ReadKey();
    }

    public void Listar()
    {
        Console.Clear();

        if (!File.Exists(caminhoArquivo))
        {
            Console.WriteLine("Nenhum cadastro encontrado.");
        }
        else
        {
            string[] linhas = File.ReadAllLines(caminhoArquivo);

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split(';');

                Pessoa pessoa = new Pessoa
                {
                    Nome = dados[0],
                    Idade = int.Parse(dados[1]),
                    Email = dados[2]
                };

                Console.WriteLine($"Nome: {pessoa.Nome}");
                Console.WriteLine($"Idade: {pessoa.Idade}");
                Console.WriteLine($"Email: {pessoa.Email}");
                Console.WriteLine("---------------------------");
            }
        }

        Console.ReadKey();
    }
}
