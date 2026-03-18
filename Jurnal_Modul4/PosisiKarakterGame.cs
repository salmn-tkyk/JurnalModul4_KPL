using System;
using System.Collections.Generic;
using System.Text;

namespace Jurnal_Modul4
{
    internal class PosisiKarakterGame
    {
        public enum State { Jongkok, Berdiri, Tengkurap, Terbang }
        public enum Tombol { TombolW, TombolS, TombolX }
        State currentState = State.Berdiri;

        public void RequestStateChange(Tombol tombol)
        {
            if (currentState == State.Berdiri && tombol == Tombol.TombolS)
            {
                currentState = State.Jongkok;
                Console.WriteLine("Karakter sekarang: Jongkok");
            }
            else if (currentState == State.Berdiri && tombol == Tombol.TombolW)
            {
                currentState = State.Terbang;
                Console.WriteLine("posisi take off");
            }
            else if (currentState == State.Jongkok && tombol == Tombol.TombolW)
            {
                currentState = State.Berdiri;
                Console.WriteLine("Karakter sekarang: Berdiri");
            }
            else if (currentState == State.Jongkok && tombol == Tombol.TombolS)
            {
                currentState = State.Tengkurap;
                Console.WriteLine("Karakter sekarang: Tengkurap");
            }
            else if (currentState == State.Tengkurap && tombol == Tombol.TombolW)
            {
                currentState = State.Jongkok;
                Console.WriteLine("Karakter sekarang: Jongkok");
            }
            else if (currentState == State.Terbang && tombol == Tombol.TombolS)
            {
                currentState = State.Berdiri;
                Console.WriteLine("Karakter sekarang: Berdiri");
            }
            else if (currentState == State.Terbang && tombol == Tombol.TombolX)
            {
                currentState = State.Jongkok;
                Console.WriteLine("posisi landing");
            }
        }
    }
}