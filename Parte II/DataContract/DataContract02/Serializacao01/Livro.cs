using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace Serializacao01
{
    [DataContract]
    public class OcorrenciaPonto
    {
        [DataMember] private String prontuario;
        [DataMember] private String data;
        [DataMember] private String hora;
        [DataMember] private String filler;

        public void setProntuario(String _prontuario) { prontuario = _prontuario; }
        public void setData(String _data) { data = _data; }
        public void setHora(String _hora) { hora = _hora; }
        public void setFiller(String _filler) { filler = _filler; }

        public String getProntuario() { return prontuario; }
        public String getData() { return data; }
        public String getHora() { return hora; }
        public String getFiller() { return filler; }
    }
}
