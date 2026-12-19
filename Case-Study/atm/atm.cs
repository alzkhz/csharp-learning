bool kartu;
int pin;
int menu;
int setor;
int tarik;
int saldo = 10000;
int sisa;

Console.WriteLine("========== PROGRAM ATM ==========");

Console.Write("Masukkan Kartu (true/false): ");
kartu = Convert.ToBoolean(Console.ReadLine());

if (kartu == true)
{
    Console.Write("Masukkan Pin: ");
    pin = Convert.ToInt32(Console.ReadLine());
    if (pin == 1234)
    {
        Console.WriteLine();
        Console.WriteLine("Pilih Menu (ketik angka): ");
        Console.WriteLine("(1) Setor Tunai");
        Console.WriteLine("(2) Tarik Tunai");
        menu = Convert.ToInt32(Console.ReadLine());

        if (menu == 1)
        {
            Console.WriteLine();
            Console.Write("Masukkan Nominal Setor: ");
            setor = Convert.ToInt32(Console.ReadLine());
            saldo = saldo + setor;
            Console.WriteLine("Setor Berhasil");
            Console.WriteLine("Saldo: " + saldo);
        } 
        
        else if (menu == 2)
        {
            Console.WriteLine();
            Console.Write("Masukkan Nominal Tarik: ");
            tarik = Convert.ToInt32(Console.ReadLine());
            if (tarik <= saldo)
            {
                sisa = saldo - tarik;
                Console.WriteLine("Penarikan Berhasil");
                Console.WriteLine("Sisa saldo: " + sisa);   
            }
            else
            {
                Console.WriteLine("Maaf, Saldo Tidak Mencukupi");
            }
        }
        else
        {
            Console.WriteLine("Input Tidak Valid");
        }
    }
    else
    {
        Console.WriteLine("Pin Salah");
    }
}
else
{
    Console.WriteLine("Transaksi Gagal, Kartu Tidak Terbaca");
}

Console.WriteLine("=================================");