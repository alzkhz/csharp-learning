string? KAR;

Console.Write("Masukkan Sebuah Huruf: ");
KAR = Console.ReadLine();

if (KAR=="B"||KAR=="C"||KAR=="D"||KAR=="F"||KAR=="G"||KAR=="H"||KAR=="J"||KAR=="K"||KAR=="L"||KAR=="M"||KAR=="N"||KAR=="P"||KAR=="Q"||KAR=="R"||KAR=="S"||KAR=="T"||KAR=="V"||KAR=="W"||KAR=="X"||KAR=="Y"||KAR=="Z")
{
    Console.WriteLine("Huruf Konsonan Kapital");
}
else if (KAR=="b"||KAR=="c"||KAR=="d"||KAR=="f"||KAR=="g"||KAR=="h"||KAR=="j"||KAR=="k"||KAR=="l"||KAR=="m"||KAR=="n"||KAR=="p"||KAR=="q"||KAR=="r"||KAR=="s"||KAR=="t"||KAR=="v"||KAR=="w"||KAR=="x"||KAR=="y"||KAR=="z")
{
    Console.WriteLine("Huruf Konsonan Kecil");
}
else if (KAR=="A"||KAR=="I"||KAR=="U"||KAR=="E"||KAR=="O")
{
    Console.WriteLine("Huruf Vokal Kapital");
}
else if (KAR=="a"||KAR=="i"||KAR=="u"||KAR=="e"||KAR=="o")
{
    Console.WriteLine("Huruf Vokal Kecil");
}
else
{
    Console.WriteLine("Input Tidak Valid");
}