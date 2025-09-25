string fraseUsuario, fraseCebolinha;

Console.Write("Digite uma frase: ");
fraseUsuario = Console.ReadLine()!;

fraseCebolinha = fraseUsuario
.Replace("r", "l")
.Replace("R", "L");

Console.WriteLine(fraseCebolinha);