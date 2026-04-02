using System.ComponentModel.Design;
string numero1 = Console.ReadLine();
int nun1 = Convert.ToInt32(numero1);
string numero2 = Console.ReadLine();
int nun2 = Convert.ToInt32(numero2);
string operador = Console.ReadLine();

if (operador == "+")
{
	Console.WriteLine(nun1 + nun2);
}
else if (operador == "-")
{
	Console.WriteLine(nun1 - nun2);
}
else if (operador == "*")
{
	Console.WriteLine(nun1 * nun2);
}
else if(operador == "/")
{ 
    int sobra = nun1 % nun2;
 if(nun1 < nun2)

	{ 
		Console.WriteLine("divisao nao realizada");
	}

	Console.WriteLine(nun1 / nun2);
	Console.WriteLine(nun1 % nun2);
}


