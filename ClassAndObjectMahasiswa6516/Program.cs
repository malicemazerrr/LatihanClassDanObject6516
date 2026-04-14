using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObjectMahasiswa6516
{
    class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa saya = new Mahasiswa();
            Mahasiswa kamu = new Mahasiswa();
   
            saya.Nim = "25.11.6516"; 
            saya.Nama = "Renna Sahda Paramitha"; 
            saya.Ipk = 3.95f;

            kamu.Nim = "12346"; 
            kamu.Nama = "Paijo";
            kamu.Ipk = 3.70f;
        
            saya.Registrasi();
            saya.IsiKrs();
            kamu.Registrasi(); 
            kamu.IsiKrs();
            Console.ReadKey();
        }
    }
}
