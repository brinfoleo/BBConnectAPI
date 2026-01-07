using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBConnectAPI.Model.Retorno.Registro
{
    public class QrCode
    {
        public string url { get; set; }
        public string txId { get; set; }
        public string emv { get; set; }
    }
}
