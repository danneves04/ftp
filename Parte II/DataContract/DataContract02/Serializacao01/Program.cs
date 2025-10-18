using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Xml;
using System.IO;

namespace Serializacao01
{
    class Program
    {
        static void Main(string[] args)
        {
            System.IO.StreamReader file = new System.IO.StreamReader("abril2017.txt");
            OcorrenciaPonto umaOcorrencia = new OcorrenciaPonto();
            String linha;

            linha = file.ReadLine();
            while (linha != null)
            {
                umaOcorrencia.setProntuario(linha.Substring(0, 15));
                umaOcorrencia.setData(linha.Substring(15, 6));
                umaOcorrencia.setHora(linha.Substring(21, 4));
                umaOcorrencia.setFiller(linha.Substring(25));

                Console.WriteLine(umaOcorrencia.getProntuario());
                Console.WriteLine(umaOcorrencia.getData());
                Console.WriteLine(umaOcorrencia.getHora());
                Console.WriteLine(umaOcorrencia.getFiller());
                Console.WriteLine();
                linha = file.ReadLine();

            }
            Console.ReadKey();


        }
    }
}
