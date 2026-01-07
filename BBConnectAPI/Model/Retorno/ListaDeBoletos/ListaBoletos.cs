using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBConnectAPI.Model.Retorno.ListaDeBoletos
{
    internal class ListaBoletos
    {
        string indicadorContinuidade;
        List<Boleto> boletos;
        int quantidadeRegistros;
        int proximoIndice;
    }
}
