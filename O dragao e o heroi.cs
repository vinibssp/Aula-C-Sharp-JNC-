using System;

public class ItemCura
{
    public string Nome; 
    public int PontosCura;

    public ItemCura(string nome, int pontosCura)
    {
        this.Nome = nome;
        this.PontosCura = pontosCura;
    }

    public void Usar(Personagem alvo)
    {
        alvo.Vida += this.PontosCura;
        Console.WriteLine($"\n[ITEM] {alvo.Nome} usou {this.Nome} e recuperou {this.PontosCura} HP!");
    }
}

public class Personagem
{
    public string Nome;
    public int Vida;
    public int Forca;

    public Personagem(string nome, int vida, int forca)
    {
        this.Nome = nome;
        this.Vida = vida;
        this.Forca = forca;
    }

    public void Atacar(Personagem alvo, int dado)
    {
        Console.WriteLine($"\n--- {this.Nome} lançou os dados ({dado}) ---");

        if (dado == 1)
        {
            Console.WriteLine($"FALHA CRÍTICA! {this.Nome} tropeçou e perdeu 5 de vida.");
            this.Vida -= 5;
        }
        else if (dado <= 3)
        {
            int dano = this.Forca / 2;
            alvo.Vida -= dano;
            Console.WriteLine($"Ataque fraco! {alvo.Nome} sofreu {dano} de dano.");
        }
        else if (dado <= 5)
        {
            int dano = this.Forca;
            alvo.Vida -= dano;
            Console.WriteLine($"Ataque certeiro! {alvo.Nome} sofreu {dano} de dano.");
        }
        else
        {
            int dano = this.Forca * 2;
            alvo.Vida -= dano;
            Console.WriteLine($"DANO CRÍTICO! {alvo.Nome} sofreu {dano} de dano!");
        }
    }
}

public class Program
{
    public static void Main()
    {
        Personagem heroi = new Personagem("Guerreiro", 100, 20);
        Personagem dragao = new Personagem("Dragão", 100, 15);
        ItemCura pocao = new ItemCura("Poção Mágica", 40);
        
        bool pocaoDisponivel = true;

        while (heroi.Vida > 0 && dragao.Vida > 0)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine($"STATUS: {heroi.Nome}: {heroi.Vida} HP | {dragao.Nome}: {dragao.Vida} HP");
            Console.WriteLine("========================================");

            if (heroi.Vida <= 30 && pocaoDisponivel)
            {
                pocao.Usar(heroi);
                pocaoDisponivel = false;
                continue;
            }

            Console.Write("Quem vai atacar? (1-Heroi / 2-Dragão): ");
            // O "?? """ garante que se o ReadLine retornar nulo, ele assumirá uma string vazia
            string escolha = Console.ReadLine() ?? "";

            Console.Write("Digite o valor do dado (1-6): ");
            // TryParse é mais seguro para evitar erros caso o aluno digite uma letra
            if (!int.TryParse(Console.ReadLine(), out int valorDado))
            {
                Console.WriteLine("Valor inválido! Digite um número.");
                continue;
            }

            if (escolha == "1")
            {
                heroi.Atacar(dragao, valorDado);
            }
            else
            {
                dragao.Atacar(heroi, valorDado);
            }
        }

        Console.WriteLine("\n--- FIM DE JOGO ---");
        if (heroi.Vida > 0) Console.WriteLine("O Herói sobreviveu!");
        else Console.WriteLine("O Dragão foi vitorioso...");
    }
}