using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// ============================================================================
// GRAWĄŻ - Klasyczna gra Snake dla .NET 10.0
// Sterowanie: Klawisze strzałek
// Cel: Zjedz jak najwięcej jabłek, unikając ścian i siebie samego
// ============================================================================

class Program
{
    // Stałe definiujące rozmiary planszy
    private const int SZEROKOSC_PLANSZY = 40;
    private const int WYSOKOSC_PLANSZY = 20;
    private const int SZYBKOSC_GRY = 100; // Milisekundy między klatkami

    // Kierunki ruchu
    private enum Kierunek
    {
        Gora,
        Dol,
        Lewo,
        Prawo
    }

    // Struktura reprezentująca punkt na planszy
    private struct Pozycja
    {
        public int X;
        public int Y;
    }

    // Zmienne globalne gry
    private static List<Pozycja> waz = new List<Pozycja>();
    private static Pozycja jablko;
    private static Kierunek kierunekAktualne = Kierunek.Prawo;
    private static Kierunek kierunekNastepny = Kierunek.Prawo;
    private static bool grajomy = true;
    private static int wynik = 0;

    static void Main()
    {
        // Przygotowanie konsoli
        Console.Clear();
        Console.CursorVisible = false;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Inicjalizacja gry
        InicjalizujGre();

        // Wątek obsługujący wejście z klawiatury
        Thread watekWejscia = new Thread(ObslugujWejscie)
        {
            IsBackground = true
        };
        watekWejscia.Start();

        // Główna pętla gry
        PetlaGry();

        // Zakończenie gry
        ZakonczeniaGry();
    }

    /// <summary>
    /// Inicjalizuje stan początkowy gry
    /// </summary>
    private static void InicjalizujGre()
    {
        // Utwórz początkowego węża na środku planszy
        waz.Clear();
        waz.Add(new Pozycja { X = SZEROKOSC_PLANSZY / 2, Y = WYSOKOSC_PLANSZY / 2 });
        waz.Add(new Pozycja { X = SZEROKOSC_PLANSZY / 2 - 1, Y = WYSOKOSC_PLANSZY / 2 });
        waz.Add(new Pozycja { X = SZEROKOSC_PLANSZY / 2 - 2, Y = WYSOKOSC_PLANSZY / 2 });

        wynik = 0;
        kierunekAktualne = Kierunek.Prawo;
        kierunekNastepny = Kierunek.Prawo;
        grajomy = true;

        // Generuj pierwsze jabłko
        GenerujJablko();
    }

    /// <summary>
    /// Główna pętla gry - Update i renderowanie
    /// </summary>
    private static void PetlaGry()
    {
        while (grajomy)
        {
            // Aktualizuj stan gry
            AktualizujStan();

            // Renderuj planszę
            RenderujPlanze();

            // Czekaj między klatkami
            Thread.Sleep(SZYBKOSC_GRY);
        }
    }

    /// <summary>
    /// Aktualizuje stan gry - poruszanie węża, kolizje, jedzenie
    /// </summary>
    private static void AktualizujStan()
    {
        // Zaktualizuj kierunek ruchu
        kierunekAktualne = kierunekNastepny;

        // Oblicz nową pozycję głowy węża
        Pozycja nowaGlowa = ObliczNowaGlowe();

        // Sprawdź kolizję ze ścianami
        if (nowaGlowa.X < 0 || nowaGlowa.X >= SZEROKOSC_PLANSZY ||
            nowaGlowa.Y < 0 || nowaGlowa.Y >= WYSOKOSC_PLANSZY)
        {
            grajomy = false;
            return;
        }

        // Sprawdź kolizję z sobą samym
        if (waz.Any(segment => segment.X == nowaGlowa.X && segment.Y == nowaGlowa.Y))
        {
            grajomy = false;
            return;
        }

        // Dodaj nową głowę
        waz.Insert(0, nowaGlowa);

        // Sprawdź czy wąż zjadł jabłko
        if (nowaGlowa.X == jablko.X && nowaGlowa.Y == jablko.Y)
        {
            wynik += 10;
            GenerujJablko();
        }
        else
        {
            // Usuń ogon jeśli wąż nie rośnie
            waz.RemoveAt(waz.Count - 1);
        }
    }

    /// <summary>
    /// Oblicza nową pozycję głowy węża na podstawie kierunku
    /// </summary>
    private static Pozycja ObliczNowaGlowe()
    {
        Pozycja glowa = waz[0];
        Pozycja nowaGlowa = new Pozycja { X = glowa.X, Y = glowa.Y };

        switch (kierunekAktualne)
        {
            case Kierunek.Gora:
                nowaGlowa.Y--;
                break;
            case Kierunek.Dol:
                nowaGlowa.Y++;
                break;
            case Kierunek.Lewo:
                nowaGlowa.X--;
                break;
            case Kierunek.Prawo:
                nowaGlowa.X++;
                break;
        }

        return nowaGlowa;
    }

    /// <summary>
    /// Generuje nowe jabłko na losowej pozycji na planszy
    /// </summary>
    private static void GenerujJablko()
    {
        Random los = new Random();
        bool pozycjaWolna = false;

        while (!pozycjaWolna)
        {
            jablko.X = los.Next(0, SZEROKOSC_PLANSZY);
            jablko.Y = los.Next(0, WYSOKOSC_PLANSZY);

            // Sprawdź czy jabłko nie pojawi się na węża
            pozycjaWolna = !waz.Any(segment => segment.X == jablko.X && segment.Y == jablko.Y);
        }
    }

    /// <summary>
    /// Renderuje planszę gry w konsoli z kolorami
    /// </summary>
    private static void RenderujPlanze()
    {
        Console.Clear();

        // Rysuj górną krawędź
        RysujGornaKrawedz();

        // Rysuj poszczególne wiersze planszy
        for (int y = 0; y < WYSOKOSC_PLANSZY; y++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("║ ");

            for (int x = 0; x < SZEROKOSC_PLANSZY; x++)
            {
                Pozycja pozycja = new Pozycja { X = x, Y = y };

                if (pozycja.X == waz[0].X && pozycja.Y == waz[0].Y)
                {
                    // Głowa węża - zielona
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("●");
                }
                else if (waz.Any(segment => segment.X == pozycja.X && segment.Y == pozycja.Y))
                {
                    // Ciało węża - jasnozielone
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("○");
                }
                else if (pozycja.X == jablko.X && pozycja.Y == jablko.Y)
                {
                    // Jabłko - czerwone
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("♦");
                }
                else
                {
                    // Pusta przestrzeń
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("·");
                }

                Console.Write(" ");
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("║");
        }

        // Rysuj dolną krawędź
        RysujDolnaKrawedz();

        // Wyświetl informacje o grze
        WyswietlInformacje();
    }

    /// <summary>
    /// Rysuje górną krawędź planszy
    /// </summary>
    private static void RysujGornaKrawedz()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╔═");
        for (int i = 0; i < SZEROKOSC_PLANSZY * 2 - 1; i++)
        {
            Console.Write("═");
        }
        Console.WriteLine("╗");
    }

    /// <summary>
    /// Rysuje dolną krawędź planszy
    /// </summary>
    private static void RysujDolnaKrawedz()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╚═");
        for (int i = 0; i < SZEROKOSC_PLANSZY * 2 - 1; i++)
        {
            Console.Write("═");
        }
        Console.WriteLine("╝");
    }

    /// <summary>
    /// Wyświetla informacje o grze (wynik, instrukcje)
    /// </summary>
    private static void WyswietlInformacje()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\nWynik: {wynik} | Długość węża: {waz.Count}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("Sterowanie: ↑ ↓ ← → (Klawisze strzałek) | ESC - Wyjście");
        Console.ResetColor();
    }

    /// <summary>
    /// Obsługuje wejście z klawiatury w osobnym wątku
    /// </summary>
    private static void ObslugujWejscie()
    {
        while (grajomy)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo klawisz = Console.ReadKey(true);

                switch (klawisz.Key)
                {
                    case ConsoleKey.UpArrow:
                        // Nie pozwól węża na zawrócenie do tyłu
                        if (kierunekAktualne != Kierunek.Dol)
                            kierunekNastepny = Kierunek.Gora;
                        break;

                    case ConsoleKey.DownArrow:
                        if (kierunekAktualne != Kierunek.Gora)
                            kierunekNastepny = Kierunek.Dol;
                        break;

                    case ConsoleKey.LeftArrow:
                        if (kierunekAktualne != Kierunek.Prawo)
                            kierunekNastepny = Kierunek.Lewo;
                        break;

                    case ConsoleKey.RightArrow:
                        if (kierunekAktualne != Kierunek.Lewo)
                            kierunekNastepny = Kierunek.Prawo;
                        break;

                    case ConsoleKey.Escape:
                        grajomy = false;
                        break;
                }
            }

            Thread.Sleep(10);
        }
    }

    /// <summary>
    /// Wyświetla ekran końcowy gry
    /// </summary>
    private static void ZakonczeniaGry()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    KONIEC GRY!                        ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════╝");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nTwój wynik: {wynik}");
        Console.WriteLine($"Długość węża: {waz.Count}");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nDziękujemy za grę! Naciśnij dowolny klawisz, aby wyjść...");

        Console.ResetColor();
        Console.CursorVisible = true;
        Console.ReadKey();
    }
}
