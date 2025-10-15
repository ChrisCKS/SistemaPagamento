using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPagamento
{
    public abstract class Pagamento
    {
        private double Valor;
        private DateTime DataPagamento; //tipo DateTime é usado para representar datas e horas

        public abstract void ProcessarPagamento();

        public void setValor(double valor)
        {
            this.Valor = valor;
        }
        public double getValor()
        {
            return this.Valor;
        }
        public void setDataPagamento(DateTime dataPagamento)
        {
            this.DataPagamento = dataPagamento;
        }
        public DateTime getDataPagamento()
        {
            return this.DataPagamento;
        }
    }
}
