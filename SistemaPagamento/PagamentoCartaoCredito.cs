using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPagamento
{
    public class PagamentoCartaoCredito : Pagamento
    {
        public override void ProcessarPagamento()
        {
            Console.WriteLine("Pagamento com Cartão de Crédito");
            Console.WriteLine("Valor: R$ " + getValor());
            Console.WriteLine("Data: " + getDataPagamento());
        }
    }
}
