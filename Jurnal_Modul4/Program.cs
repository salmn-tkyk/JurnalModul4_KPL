using Jurnal_Modul4;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Daftar Buah ===");
        KodeBuah kb = new KodeBuah();

        for (int i = 0; i < 10; i++)
        {
            KodeBuah.Buah buah = (KodeBuah.Buah)i;
            Console.WriteLine($"{buah} : {kb.getKodeBuah(buah)}");
        }

        Console.WriteLine("");
        Console.WriteLine("=== Posisi Karakter Game ===");
        PosisiKarakterGame game = new PosisiKarakterGame();

        game.RequestStateChange(PosisiKarakterGame.Tombol.TombolW);
        game.RequestStateChange(PosisiKarakterGame.Tombol.TombolX);
    }
}
