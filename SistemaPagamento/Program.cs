
using SistemaPagamento;

using SistemaPagamento;

Pagamento[] pagamentos = new Pagamento[2];

Random random = new Random();

for (int i = 0; i < pagamentos.Length; i++)
{
    double valorRandom = random.Next(50, 501); //Gera um valor aleatório entre 50 e 500

    Console.WriteLine("Pagamento:");
    Console.WriteLine($"Valor a ser pago: R$ {valorRandom:F2}");
    Console.WriteLine("Escolha a forma de pagamento:");
    Console.WriteLine("1 - Cartão de Crédito");
    Console.WriteLine("2 - Boleto");

    string opcao = Console.ReadLine();

    Pagamento pagamento;

    if (opcao == "1")
    {
        pagamento = new PagamentoCartaoCredito();
        pagamento.setValor(valorRandom);
        pagamento.setDataPagamento(DateTime.Now); // Define a data atual como data do pagamento
        pagamentos[i] = pagamento;
    }
    else if (opcao == "2")
    {
        pagamento = new PagamentoBoleto();
        pagamento.setValor(valorRandom);
        pagamento.setDataPagamento(DateTime.Now); // Define a data atual como data do pagamento
        pagamentos[i] = pagamento;
    }
    else
    {
        Console.WriteLine("Opção inválida!");
        i--; // Decrementa o índice para repetir a iteração
    }
}

Console.WriteLine("\n--- Processando Pagamentos ---\n");

for (int i = 0; i < pagamentos.Length; i++)
{
    Console.WriteLine($"----- Pagamento {i + 1} -----");
    pagamentos[i].ProcessarPagamento();
    Console.WriteLine();
}

