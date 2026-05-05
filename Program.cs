// ============================================================
//  Program.cs — Robô RPA de Análise de Vendas
//  Tecnologia: C# (.NET Console Application)
//
//  O que este robô faz:
//   1. Lê o arquivo vendas.csv
//   2. Processa os dados com LINQ
//   3. Exibe os resultados no console
//   4. Gera o arquivo relatorio.txt automaticamente
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

// ── Modelo de dados ──────────────────────────────────────────
// Um "record" é como uma classe simples para guardar dados.
// Aqui ele representa uma linha do CSV.
record Venda(string Produto, int Quantidade, decimal Preco);

// ── Resultado do processamento ───────────────────────────────
record Relatorio(
    int      TotalItens,
    decimal  ReceitaTotal,
    decimal  MediaReceita,
    string   ProdutoMaisVendido,
    int      MaiorQuantidade,
    string   ProdutoMaiorReceita,
    decimal  MaiorReceita,
    List<(string Produto, int Qtd, decimal Preco, decimal Subtotal)> Linhas
);

// ────────────────────────────────────────────────────────────
//  CLASSE PRINCIPAL DO ROBÔ
// ────────────────────────────────────────────────────────────
class RoboRPA
{
    // Caminhos dos arquivos (mesmo diretório do executável)
    private const string ArquivoCSV      = "vendas.csv";
    private const string ArquivoRelatorio = "relatorio.txt";

    // ── Ponto de entrada do programa ────────────────────────
    static void Main(string[] args)
    {
        ExibirCabecalho();

        try
        {
            // PASSO 1 — Ler o arquivo CSV
            Log("Iniciando leitura do arquivo de vendas...");
            var vendas = LerCSV(ArquivoCSV);
            Log($"Arquivo lido com sucesso! {vendas.Count} registros encontrados.");

            // PASSO 2 — Processar os dados com LINQ
            Log("Processando dados e calculando métricas...");
            var relatorio = ProcessarDados(vendas);
            Log("Processamento concluído!");

            // PASSO 3 — Exibir no console
            ExibirRelatorio(relatorio);

            // PASSO 4 — Gerar arquivo de relatório
            Log("Gerando arquivo relatorio.txt...");
            GerarArquivoRelatorio(relatorio, ArquivoRelatorio);
            Log($"Arquivo '{ArquivoRelatorio}' gerado com sucesso!");
        }
        catch (FileNotFoundException)
        {
            // Erro amigável se o CSV não existir
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine("  [ERRO] Arquivo 'vendas.csv' não encontrado!");
            Console.WriteLine("  Certifique-se de que o arquivo está na mesma pasta do programa.");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            // Captura qualquer outro erro inesperado
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  [ERRO INESPERADO] {ex.Message}");
            Console.ResetColor();
        }

        ExibirRodape();
    }

    // ────────────────────────────────────────────────────────
    //  MÉTODO 1 — Ler o CSV e transformar em lista de objetos
    //
    //  Abre o arquivo linha por linha.
    //  Pula o cabeçalho (linha 0).
    //  Divide cada linha pela vírgula e cria um objeto Venda.
    // ────────────────────────────────────────────────────────
    static List<Venda> LerCSV(string caminho)
    {
        var vendas = new List<Venda>();

        // File.ReadAllLines lê todas as linhas de uma vez como array
        var linhas = File.ReadAllLines(caminho, Encoding.UTF8);

        // Skip(1) pula o cabeçalho (Produto,Quantidade,Preco)
        foreach (var linha in linhas.Skip(1))
        {
            // Ignora linhas em branco
            if (string.IsNullOrWhiteSpace(linha)) continue;

            // Split(',') divide "Notebook,12,3499.90" em ["Notebook","12","3499.90"]
            var partes = linha.Split(',');

            if (partes.Length < 3) continue; // linha inválida, pula

            string  produto    = partes[0].Trim();
            int     quantidade = int.Parse(partes[1].Trim());

            // Replace(',', '.') garante que funciona em sistemas com vírgula decimal
            decimal preco = decimal.Parse(
                partes[2].Trim().Replace(',', '.'),
                System.Globalization.CultureInfo.InvariantCulture
            );

            vendas.Add(new Venda(produto, quantidade, preco));
        }

        return vendas;
    }

    // ────────────────────────────────────────────────────────
    //  MÉTODO 2 — Processar dados com LINQ
    //
    //  LINQ (Language Integrated Query) é uma forma elegante
    //  de filtrar, ordenar e calcular sobre listas em C#.
    //  Funciona como SELECT, SUM, ORDER BY do SQL.
    // ────────────────────────────────────────────────────────
    static Relatorio ProcessarDados(List<Venda> vendas)
    {
        // Calcula o subtotal de cada venda (Quantidade × Preço)
        var linhas = vendas
            .Select(v => (
                Produto:  v.Produto,
                Qtd:      v.Quantidade,
                Preco:    v.Preco,
                Subtotal: v.Quantidade * v.Preco   // subtotal por produto
            ))
            .OrderByDescending(v => v.Subtotal)    // ordena do maior para o menor
            .ToList();

        // SUM de todas as quantidades
        int totalItens = vendas.Sum(v => v.Quantidade);

        // SUM de todos os subtotais = faturamento bruto
        decimal receitaTotal = linhas.Sum(l => l.Subtotal);

        // Média de receita por produto
        decimal mediaReceita = linhas.Average(l => l.Subtotal);

        // Produto com MAIOR quantidade vendida
        var maisVendido = vendas
            .OrderByDescending(v => v.Quantidade)
            .First();

        // Produto que gerou MAIOR receita
        var maiorReceita = linhas.First(); // já ordenado por Subtotal DESC

        return new Relatorio(
            TotalItens:           totalItens,
            ReceitaTotal:         receitaTotal,
            MediaReceita:         mediaReceita,
            ProdutoMaisVendido:   maisVendido.Produto,
            MaiorQuantidade:      maisVendido.Quantidade,
            ProdutoMaiorReceita:  maiorReceita.Produto,
            MaiorReceita:         maiorReceita.Subtotal,
            Linhas:               linhas
        );
    }

    // ────────────────────────────────────────────────────────
    //  MÉTODO 3 — Exibir relatório formatado no console
    // ────────────────────────────────────────────────────────
    static void ExibirRelatorio(Relatorio r)
    {
        Console.WriteLine();
        Separador();
        Titulo("  DETALHAMENTO POR PRODUTO");
        Separador();

        // Cabeçalho da tabela
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"  {"PRODUTO",-35} {"QTD",5}  {"PREÇO",12}  {"SUBTOTAL",13}");
        Console.ResetColor();
        Console.WriteLine(new string('─', 72));

        // Uma linha por produto
        foreach (var (produto, qtd, preco, subtotal) in r.Linhas)
        {
            Console.Write($"  {produto,-35} {qtd,5}  ");
            Console.Write($"R$ {preco,9:N2}  ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"R$ {subtotal,10:N2}");
            Console.ResetColor();
        }

        Console.WriteLine(new string('─', 72));

        // ── Métricas principais ──────────────────────────────
        Separador();
        Titulo("  RESUMO EXECUTIVO");
        Separador();

        Metrica("Total de itens vendidos",    $"{r.TotalItens} unidades");
        Metrica("Receita total",               $"R$ {r.ReceitaTotal:N2}");
        Metrica("Média de receita por produto",$"R$ {r.MediaReceita:N2}");
        Metrica("Produto mais vendido (qtd)",  $"{r.ProdutoMaisVendido} ({r.MaiorQuantidade} un.)");
        Metrica("Produto maior faturamento",   $"{r.ProdutoMaiorReceita} (R$ {r.MaiorReceita:N2})");

        Console.WriteLine();
    }

    // ────────────────────────────────────────────────────────
    //  MÉTODO 4 — Gravar relatório em arquivo .txt
    // ────────────────────────────────────────────────────────
    static void GerarArquivoRelatorio(Relatorio r, string caminho)
    {
        // StringBuilder monta o texto na memória antes de gravar
        var sb = new StringBuilder();

        string linha72 = new string('=', 72);
        string data    = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        sb.AppendLine(linha72);
        sb.AppendLine("  ROBÔ RPA — RELATÓRIO DE ANÁLISE DE VENDAS");
        sb.AppendLine($"  Gerado em: {data}");
        sb.AppendLine(linha72);
        sb.AppendLine();
        sb.AppendLine("  DETALHAMENTO POR PRODUTO");
        sb.AppendLine(new string('-', 72));
        sb.AppendLine($"  {"PRODUTO",-35} {"QTD",5}  {"PREÇO",12}  {"SUBTOTAL",13}");
        sb.AppendLine(new string('-', 72));

        foreach (var (produto, qtd, preco, subtotal) in r.Linhas)
            sb.AppendLine($"  {produto,-35} {qtd,5}  R$ {preco,9:N2}  R$ {subtotal,10:N2}");

        sb.AppendLine(new string('-', 72));
        sb.AppendLine();
        sb.AppendLine("  RESUMO EXECUTIVO");
        sb.AppendLine(new string('-', 72));
        sb.AppendLine($"  Total de itens vendidos     : {r.TotalItens} unidades");
        sb.AppendLine($"  Receita total               : R$ {r.ReceitaTotal:N2}");
        sb.AppendLine($"  Média de receita por produto: R$ {r.MediaReceita:N2}");
        sb.AppendLine($"  Produto mais vendido (qtd)  : {r.ProdutoMaisVendido} ({r.MaiorQuantidade} un.)");
        sb.AppendLine($"  Produto maior faturamento   : {r.ProdutoMaiorReceita} (R$ {r.MaiorReceita:N2})");
        sb.AppendLine();
        sb.AppendLine(linha72);
        sb.AppendLine("  Relatório gerado automaticamente pelo Robô RPA TechStore.");
        sb.AppendLine(linha72);

        // Grava o arquivo em UTF-8 (aceita acentos)
        File.WriteAllText(caminho, sb.ToString(), Encoding.UTF8);
    }

    // ────────────────────────────────────────────────────────
    //  HELPERS — Funções auxiliares de formatação do console
    // ────────────────────────────────────────────────────────

    static void ExibirCabecalho()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════════════════╗");
        Console.WriteLine("  ║       ROBÔ RPA — ANÁLISE DE VENDAS v1.0         ║");
        Console.WriteLine("  ║       Automação de Processos Empresariais        ║");
        Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void ExibirRodape()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine();
        Console.WriteLine("  ──────────────────────────────────────────────────");
        Console.WriteLine("  Robô finalizado. Pressione qualquer tecla para sair.");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void Log(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"  [{DateTime.Now:HH:mm:ss}] ");
        Console.ResetColor();
        Console.WriteLine(msg);
    }

    static void Separador()    => Console.WriteLine("  " + new string('═', 68));
    static void Titulo(string t)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(t);
        Console.ResetColor();
    }

    static void Metrica(string label, string valor)
    {
        Console.Write($"  {label,-35}: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(valor);
        Console.ResetColor();
    }
}
