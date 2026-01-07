using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBConnectAPI.Model.Retorno.Registro
{
    public class Beneficiario
    {
        public int agencia { get; set; }
        public long contaCorrente { get; set; }
        public int tipoEndereco { get; set; }
        public string logradouro { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public int codigoCidade { get; set; }
        public string uf { get; set; }
        public long cep { get; set; }
        public string indicadorComprovacao { get; set; }
    }
}
