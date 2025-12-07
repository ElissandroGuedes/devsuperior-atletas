using CourseCSharp;
using System.Globalization;

double altura;
char sexo;
double peso = 0.0;
List<Atletas> list = new List<Atletas>();

Console.Write("Qual é a quantidade de atletas: ");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Console.WriteLine("Digite os Dados do Alteta " + (i +1));
    Console.Write("Nome: ");
    string nome = Console.ReadLine();
    Console.Write("Sexo: ");
    sexo = char.Parse(Console.ReadLine());
    while(sexo != 'M' && sexo != 'F')
    {
        Console.Write("Valor digitado é diferente de M ou F : ");
        sexo = char.Parse(Console.ReadLine());
    }
    Console.Write("Altura: ");
    altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    while(altura <= 0)
    {
        Console.Write("Valor inválido!Por favor digitar um valor positivo: ");
        altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

    }
    
    Console.Write("Peso: ");
    peso = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    while (peso <= 0)
    {
        Console.Write("Valor inválido!Por favor digitar um valor positivo: ");
        peso = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    }
    list.Add(new Atletas(nome, sexo, altura, peso));


}

double somaPeso = list.Sum(x => x.Peso);
double mediaPeso = somaPeso / n;
var alturaMaxima = list.OrderByDescending(x => x.Altura).ToList();
double porcentagemMasculino = (list.Count(x => x.Sexo == 'M') / (double)n) * 100.0;




Console.WriteLine("RELATÓRIO: ");
Console.WriteLine("Peso médio do atletas: " + mediaPeso.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine("Atleta mais alto: " + alturaMaxima[0].Nome);
Console.WriteLine("Porcentagens de Homens: " + porcentagemMasculino.ToString("F2", CultureInfo.InvariantCulture) + "%");
if (list.Any(x => x.Sexo == 'F'))
{

    double mediaAlturaMulheres = list.Where(x => x.Sexo == 'F').Select(x => x.Altura).Average();
    Console.WriteLine("Média de altura das Mulheres: " + mediaAlturaMulheres.ToString("F2", CultureInfo.InvariantCulture));
}
else
{
    Console.WriteLine("Não há atletas do sexo feminino na lista.");
   
}
