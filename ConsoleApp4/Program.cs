using System;

public class Pessoa
{
    public string nome;
    public int idade;

    public string Apresentar()
    {
        return $"Olá, meu nome é {nome} e tenho {idade} anos.";

    }
}
class Program
{
    static void Main(string[] args)
    {
        Pessoa pessoa = new Pessoa();
        pessoa.nome = "João";
        pessoa.idade = 30; 
        Console.WriteLine($Olá, meu nome e { pessoa.nome} e tenho {pessoa.idade} anos.);
    }
}


