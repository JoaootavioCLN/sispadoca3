using System;
using System.Collections.Generic;
using System.Text;

namespace SisPadoca.View
{
    using System.Text.Json.Serialization;

    public class Estado
    {
        public int Id { get; set; }
        public string Sigla { get; set; }
        public string Nome { get; set; }
    }

    public class Municipio
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
}
