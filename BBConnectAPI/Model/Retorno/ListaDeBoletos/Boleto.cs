using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBConnectAPI.Model.Retorno.ListaDeBoletos
{
    internal class Boleto
    {
        string numeroBoletoBB;
        string dataRegistro;
        string dataVencimento;
        string valorOriginal;
        int carteiraConvenio;
        int variacaoCarteiraConvenio;
        int codigoEstadoTituloCobranca;
        string estadoTituloCobranca;
        string contrato;
        string dataMovimento;
        string dataCredito;
        string valorAtual;
        string valorPago;
    }
}
