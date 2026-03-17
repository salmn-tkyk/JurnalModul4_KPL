using System;
using System.Collections.Generic;
using System.Text;

namespace Jurnal_Modul4
{
    internal class KodeBuah
    {
        public enum Buah { Apel, Aprikot, Alpukat, Pisang, Paprika, Kurma, Durian, Anggur, Melon, Semangka }

        public string getKodeBuah(Buah buah)
        {
            return new[] { "A00", "B00", "C00", "D00", "E00", "K00", "L00", "M00", "N00", "O00" }[(int)buah];
        }
    }
}
