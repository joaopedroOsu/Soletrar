Console.WriteLine("--- Soletrar ---");
Console.WriteLine("Digite uma palavra;");
String palavra = Console.ReadLine();
palavra = palavra.ToUpper();
palavra = palavra.Insert(1, "-");
palavra = palavra.Insert(3, "-");
palavra = palavra.Insert(5, "-");
palavra = palavra.Insert(7, "-");
palavra = palavra.Insert(9, "-");
palavra = palavra.Insert(11, "-");

Console.WriteLine(palavra);
