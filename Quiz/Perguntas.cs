using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz
{
    public class Perguntas
    {
        public string Enunciado { get; set; }
        public string[] Alternativas { get; set; }
        public int Resposta { get; set; }

    public void Exibir()
        {
            Console.WriteLine(Enunciado);
            for (int i = 0; i < Alternativas.Length; i++) {
                Console.WriteLine($"{i + 1}- '{Alternativas[i]}'");
            }
        }
    public bool VerificaResposta(int respostaUsuario)
        {
            return respostaUsuario -1 == Resposta;
        }
    }
}
