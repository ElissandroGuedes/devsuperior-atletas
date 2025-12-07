using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseCSharp
{
    public class Atletas
    {
        public string Nome;
        public char Sexo;
        public double Altura;
        public double Peso;

        public Atletas()
        {
        }

        public Atletas(string nome, char sexo, double altura, double peso)
        {
            Nome = nome;
            Sexo = sexo;
            Altura = altura;
            Peso = peso;
        }
    }
}
