string? nama;
string? alamat;
int umur;
int status;
int no;

Console.WriteLine("==========REGISTRASI==========");
Console.Write("Masukkan Nama Lengkap: ");
nama = Console.ReadLine();

Console.Write("Masukkan Alamat: ");
alamat = Console.ReadLine();

Console.Write("Masukkan Umur: ");
umur = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("(1) Pelajar");
Console.WriteLine("(2) Mahasiswa");
Console.WriteLine("(3) Pekerja");

Console.Write("Pilih Status Anda (ketik  angka): ");
status = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("==============================");

no = 2627982 + umur;

Console.WriteLine();
Console.WriteLine("=====KARTU ANGGOTA=====");
Console.WriteLine("Nomor Anggota: " + no);
Console.WriteLine("Nama: " + nama);
Console.WriteLine("Umur: " + umur);
Console.WriteLine("Alamat: " + alamat);


switch (status)
{
    case 1: 
    Console.WriteLine ("Status: Pelajar");
    break;

    case 2:
    Console.WriteLine("Status: Mahasiswa");
    break;

    case 3:
    Console.WriteLine("Status: Pekerja");
    break;

    default:
    Console.WriteLine("Input Tidak Valid");
    break;
}
Console.WriteLine("=======================");