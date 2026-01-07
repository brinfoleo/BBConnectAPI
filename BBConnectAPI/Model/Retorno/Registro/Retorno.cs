using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBConnectAPI.Model.Retorno.Registro
{
    public class Retorno
    {
        public Beneficiario beneficiario { get; set; }
        public QrCode qrCode { get; set; }
        public string numero { get; set; }
        public int numeroCarteira { get; set; }
        public int numeroVariacaoCarteira { get; set; }
        public long codigoCliente { get; set; }
        public string linhaDigitavel { get; set; }
        public string codigoBarraNumerico { get; set; }
        public long numeroContratoCobranca { get; set; }
        public string urlImagemBoleto { get; set; }
        public string observacao { get; set; }
    }
}
