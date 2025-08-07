using Quiz;

List<Perguntas>quiz = new List<Perguntas> 
{ 
    new Perguntas{Enunciado = "Qual o nome do presidente do Brasil?", Alternativas = new string[]{"Lula", "Bolsonaro", "Gusttavo Lima", "Neymar"}, Resposta = 0},
    new Perguntas{Enunciado = "Quanto é a capital do Brasil?", Alternativas = new string[]{"Guarulhos", "São Paulo", "Rio de Janeiro", "Brasília"}, Resposta = 3}
};

foreach (var pergunta in quiz)
{
    pergunta.Exibir();
    Console.WriteLine("Sua resposta?");
    int resposta;

    if (int.TryParse(Console.ReadLine(), out resposta))
    {
        if (pergunta.VerificaResposta(resposta))
        {
            Console.WriteLine("Correto!\n");
        }
        else
        {
            Console.WriteLine("Errado!\n");
        }
    }
 }