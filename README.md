# 🤖 Robô RPA — Análise de Vendas

Robô de automação de processos (RPA) desenvolvido em **C# (.NET 8)** que lê dados de vendas em CSV, processa automaticamente com LINQ e gera um relatório executivo — sem nenhuma intervenção humana.

---

## 🎯 Objetivo

Demonstrar habilidades em **C#, LINQ, automação de processos e manipulação de arquivos** para portfólio profissional, entrevistas e eventos de tecnologia.

---

## 🛠️ Tecnologias utilizadas

| Tecnologia | Função |
|---|---|
| **C# 12** | Linguagem principal |
| **\.NET 8** | Plataforma de execução |
| **LINQ** | Processamento e análise dos dados |
| **System\.IO** | Leitura e escrita de arquivos |
| **StringBuilder** | Montagem eficiente do relatório |
| **Records** | Modelagem limpa de dados imutáveis |

---

## 📁 Estrutura do projeto

```
rpa_vendas/
├── Program.cs       # Código principal do robô
├── RoboRPA.csproj   # Configuração do projeto .NET
├── vendas.csv       # Dados de entrada (gerado automaticamente)
├── relatorio.txt    # Relatório de saída (gerado pelo robô)
└── README.md
```

---

## ▶️ Como executar

### Pré-requisito
Instale o .NET 8 SDK: https://dotnet.microsoft.com/download

### Passos

```bash
# 1. Clone ou baixe o projeto
cd rpa_vendas

# 2. Execute o robô
dotnet run

# 3. Veja o relatório gerado
cat relatorio.txt    # Linux/Mac
type relatorio.txt   # Windows
```

---

## 🔄 Fluxo de automação

```
vendas.csv  →  [LerCSV]  →  [ProcessarDados]  →  [ExibirRelatorio]  →  console
                                                →  [GerarArquivo]    →  relatorio.txt
```

**Passo 1 — Leitura:** O robô abre `vendas.csv` e transforma cada linha em um objeto `Venda` (Produto, Quantidade, Preço).

**Passo 2 — Processamento:** LINQ calcula receita total, média, produto mais vendido e maior faturamento.

**Passo 3 — Saída dupla:** Os resultados aparecem formatados no console E são salvos em `relatorio.txt` com data/hora automática.

---

## 📊 Exemplo de saída (relatorio.txt)

```
========================================================================
  ROBÔ RPA — RELATÓRIO DE ANÁLISE DE VENDAS
  Gerado em: 05/05/2026 09:00:00
========================================================================

  DETALHAMENTO POR PRODUTO
------------------------------------------------------------------------
  PRODUTO                               QTD         PREÇO       SUBTOTAL
------------------------------------------------------------------------
  Smartphone Samsung Galaxy              35  R$   1899.90  R$   66496.50
  Notebook Dell Inspiron                 12  R$   3499.90  R$   41998.80
  ...
------------------------------------------------------------------------

  RESUMO EXECUTIVO
------------------------------------------------------------------------
  Total de itens vendidos            : 255 unidades
  Receita total                      : R$ 257.524,50
  Média de receita por produto       : R$ 21.460,38
  Produto mais vendido (qtd)         : Teclado Mecânico Redragon (42 un.)
  Produto maior faturamento          : Smartphone Samsung Galaxy (R$ 66.496,50)
```

---

## 💡 Conceitos demonstrados

- **LINQ**: `Sum()`, `Average()`, `OrderByDescending()`, `Select()`, `First()`
- **Records**: tipos imutáveis e expressivos para modelar dados
- **Try/Catch**: tratamento elegante de erros (`FileNotFoundException`)
- **String formatting**: alinhamento de colunas com `{valor,-35}` e `{valor:N2}`
- **File I/O**: `File.ReadAllLines()`, `File.WriteAllText()`, `Encoding.UTF8`
- **StringBuilder**: montagem performática de texto grande
- **Console colors**: `ConsoleColor` para UX profissional no terminal

---

## 🧩 Como personalizar

Para analisar seus próprios dados, edite `vendas.csv` com o formato:

```
Produto,Quantidade,Preco
Meu Produto,10,99.90
```

O robô processa automaticamente qualquer número de produtos.

---

## 👤 Autor

Projeto desenvolvido para demonstração de habilidades em C# e automação de processos (RPA).
