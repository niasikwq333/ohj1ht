using System;
using System.Collections.Generic;
using Jypeli;
using Jypeli.Controls;
using Jypeli.Widgets;

/// @author Jegor Zadorozhnyi
/// @version 13.12.2026
/// <summary>
/// Sokkelon salaisuus -peli. Pelaaja kerää avaimia ja pyrkii uloskäyntiin.
/// </summary>
public class Sokkelo : Game
{
    /// <summary>
    /// Yhden ruudun koko pikseleinä.
    /// </summary>
    private const int RuudunKoko = 40;

    /// <summary>
    /// Pelaajan koko pikseleinä.
    /// </summary>
    private const int HahmonKoko = 30;

    /// <summary>
    /// Avaimen koko pikseleinä.
    /// </summary>
    private const int AvaimenKoko = 18;

    /// <summary>
    /// Uloskäynnin koko pikseleinä.
    /// </summary>
    private const int UloskaynninKoko = 30;

    /// <summary>
    /// Uloskäynnin valkoisen reunuksen paksuus pikseleinä.
    /// </summary>
    private const int UloskaynninReuna = 6;

    /// <summary>
    /// Varjon koko pikseleinä.
    /// </summary>
    private const int VarjonKoko = 30;

    /// <summary>
    /// Lattian reunan paksuus pikseleinä.
    /// </summary>
    private const int LattianRako = 2;

    /// <summary>
    /// Kuinka monta avainta kartalla on.
    /// </summary>
    private const int AvaintenMaara = 3;

    /// <summary>
    /// Kuinka nopeasti varjo liikkuu sekunneissa.
    /// </summary>
    private const double VarjonNopeus = 0.8;

    /// <summary>
    /// Varjon liikkumisväli toisella tasolla sekunteina.
    /// </summary>
    private const double ToisenTasonVarjonNopeus = 0.6;

    /// <summary>
    /// Seinän merkki kartassa.
    /// </summary>
    private const char SeinaMerkki = '#';

    /// <summary>
    /// Pelaajan merkki kartassa.
    /// </summary>
    private const char PelaajaMerkki = 'P';

    /// <summary>
    /// Avaimen merkki kartassa.
    /// </summary>
    private const char AvainMerkki = 'K';

    /// <summary>
    /// Uloskäynnin merkki kartassa.
    /// </summary>
    private const char UloskayntiMerkki = 'X';

    /// <summary>
    /// Varjon merkki kartassa.
    /// </summary>
    private const char VarjoMerkki = 'V';

    /// <summary>
    /// Ensimmäisen tason kartta riveinä.
    /// </summary>
    private static readonly string[] KarttaRivit =
    {
        "###############",
        "#P....#...K...#",
        "#.###.#.#####.#",
        "#.#...#.....#.#",
        "#.#.#####.#.#.#",
        "#V..#..K..#...#",
        "###.#.#####.#.#",
        "#...#...K.#...#",
        "#.#####.#.###.#",
        "#.......#.X...#",
        "###############"
    };

    /// <summary>
    /// Toisen tason kartta riveinä.
    /// </summary>
    private static readonly string[] ToinenKarttaRivit =
    {
        "###################",
        "#P....#.....#....K#",
        "#.###.#.###.#.###.#",
        "#...#...#...#.....#",
        "###.#####.#######.#",
        "#...#...#.....#...#",
        "#.###.#.#####.#.#.#",
        "#.....#...K...#.#.#",
        "#.#######.#####.#.#",
        "#...#.....#.....#.#",
        "#.#.#.#####.###.#.#",
        "#K#.........#X..#V#",
        "###################"
    };

    /// <summary>
    /// Nykyisen tason numero.
    /// </summary>
    private int taso;

    /// <summary>
    /// Kartta kaksiulotteisena taulukkona.
    /// </summary>
    private char[,] kartta;

    /// <summary>
    /// Pelaaja.
    /// </summary>
    private GameObject pelaaja;

    /// <summary>
    /// Kartalla olevat avaimet.
    /// </summary>
    private List<GameObject> avaimet;

    /// <summary>
    /// Uloskäynti.
    /// </summary>
    private GameObject uloskaynti;

    /// <summary>
    /// Onko uloskäynti auki.
    /// </summary>
    private bool uloskayntiAuki;

    /// <summary>
    /// Uloskäynnin teksti.
    /// </summary>
    private Label ulosNaytto;

    /// <summary>
    /// Pelaajan rivi kartalla.
    /// </summary>
    private int pelaajaRivi;

    /// <summary>
    /// Pelaajan sarake kartalla.
    /// </summary>
    private int pelaajaSarake;

    /// <summary>
    /// Varjo.
    /// </summary>
    private GameObject varjo;

    /// <summary>
    /// Varjon rivi kartalla.
    /// </summary>
    private int varjoRivi;

    /// <summary>
    /// Varjon sarake kartalla.
    /// </summary>
    private int varjoSarake;

    /// <summary>
    /// Varjon ajastin.
    /// </summary>
    private Timer varjoAjastin;

    /// <summary>
    /// Onko peli päättynyt.
    /// </summary>
    private bool peliPaattynyt;


    /// <summary>
    /// Käynnistää pelin.
    /// </summary>
    public override void Begin()
    {
        taso = 1;
        AloitaTaso();
    }


    /// <summary>
    /// Valmistaa tason alusta.
    /// </summary>
    private void AloitaTaso()
    {
        ClearAll();

        if (varjoAjastin != null)
        {
            varjoAjastin.Stop();
        }

        string[] karttaRivit = KarttaRivit;
        if (taso == 2)
        {
            karttaRivit = ToinenKarttaRivit;
        }

        kartta = LueKartta(karttaRivit);
        avaimet = new List<GameObject>();
        uloskayntiAuki = false;
        peliPaattynyt = false;

        Level.BackgroundColor = Color.Black;

        LuoKentta();
        LuoPelaaja();
        LuoVarjo();
        RekisteroiOhjaimet();
        Camera.ZoomToAllObjects();

        varjoAjastin = new Timer();
        varjoAjastin.Interval = VarjonNopeus;
        if (taso == 2)
        {
            varjoAjastin.Interval = ToisenTasonVarjonNopeus;
        }
        varjoAjastin.Timeout += LiikutaVarjoa;
        varjoAjastin.Start();

        MessageDisplay.Add("Taso " + taso + ": Kerää " + AvaintenMaara + " avainta ja mene uloskäyntiin!");
    }


    /// <summary>
    /// Lukee kartan kaksiulotteiseen taulukkoon.
    /// </summary>
    /// <param name="karttaRivit">Valitun tason karttarivit.</param>
    /// <returns>Kartta taulukkona.</returns>
    private char[,] LueKartta(string[] karttaRivit)
    {
        char[,] tulos = new char[karttaRivit.Length, karttaRivit[0].Length];

        for (int rivi = 0; rivi < karttaRivit.Length; rivi++)
        {
            for (int sarake = 0; sarake < tulos.GetLength(1); sarake++)
            {
                tulos[rivi, sarake] = karttaRivit[rivi][sarake];
            }
        }

        return tulos;
    }


    /// <summary>
    /// Piirtää kartan ja luo sen oliot.
    /// </summary>
    private void LuoKentta()
    {
        for (int rivi = 0; rivi < kartta.GetLength(0); rivi++)
        {
            for (int sarake = 0; sarake < kartta.GetLength(1); sarake++)
            {
                Vector sijainti = RuudunSijainti(rivi, sarake);
                char merkki = kartta[rivi, sarake];

                if (merkki == SeinaMerkki)
                {
                    LuoRuutu(sijainti, RuudunKoko, Color.DarkGray);
                }
                else
                {
                    LuoRuutu(sijainti, RuudunKoko - LattianRako, Color.LightGray);
                }

                if (merkki == AvainMerkki)
                {
                    LuoAvain(sijainti);
                }
                else if (merkki == UloskayntiMerkki)
                {
                    LuoUloskaynti(sijainti);
                }
            }
        }
    }


    /// <summary>
    /// Luo yhden ruudun kartalle.
    /// </summary>
    /// <param name="sijainti">Ruudun paikka.</param>
    /// <param name="koko">Ruudun koko.</param>
    /// <param name="vari">Ruudun väri.</param>
    private void LuoRuutu(Vector sijainti, double koko, Color vari)
    {
        GameObject ruutu = new GameObject(koko, koko, Shape.Rectangle);
        ruutu.Position = sijainti;
        ruutu.Color = vari;
        Add(ruutu);
    }


    /// <summary>
    /// Luo avaimen ja lisää sen listaan.
    /// </summary>
    /// <param name="sijainti">Avaimen paikka.</param>
    private void LuoAvain(Vector sijainti)
    {
        GameObject avain = new GameObject(AvaimenKoko, AvaimenKoko, Shape.Circle);
        avain.Position = sijainti;
        avain.Color = Color.Yellow;
        Add(avain);

        avaimet.Add(avain);
    }


    /// <summary>
    /// Luo uloskäynnin. Se on aluksi kiinni.
    /// </summary>
    /// <param name="sijainti">Uloskäynnin paikka.</param>
    private void LuoUloskaynti(Vector sijainti)
    {
        GameObject reuna = new GameObject(
            UloskaynninKoko + UloskaynninReuna,
            UloskaynninKoko + UloskaynninReuna,
            Shape.Rectangle);
        reuna.Position = sijainti;
        reuna.Color = Color.White;
        Add(reuna);

        uloskaynti = new GameObject(UloskaynninKoko, UloskaynninKoko, Shape.Rectangle);
        uloskaynti.Position = sijainti;
        uloskaynti.Color = Color.DarkRed;
        Add(uloskaynti);

        ulosNaytto = new Label();
        ulosNaytto.Text = "Kiinni";
        ulosNaytto.Position = new Vector(
            sijainti.X,
            sijainti.Y - UloskaynninKoko);
        ulosNaytto.TextColor = Color.White;
        Add(ulosNaytto, 1);
    }


    /// <summary>
    /// Luo pelaajan ja asettaa sen aloitusruutuun.
    /// </summary>
    private void LuoPelaaja()
    {
        for (int rivi = 0; rivi < kartta.GetLength(0); rivi++)
        {
            for (int sarake = 0; sarake < kartta.GetLength(1); sarake++)
            {
                if (kartta[rivi, sarake] == PelaajaMerkki)
                {
                    pelaajaRivi = rivi;
                    pelaajaSarake = sarake;
                }
            }
        }

        pelaaja = new GameObject(HahmonKoko, HahmonKoko, Shape.Circle);
        pelaaja.Position = RuudunSijainti(pelaajaRivi, pelaajaSarake);
        pelaaja.Color = Color.Blue;
        Add(pelaaja);
    }


    /// <summary>
    /// Luo varjon ja asettaa sen aloitusruutuun.
    /// </summary>
    private void LuoVarjo()
    {
        for (int rivi = 0; rivi < kartta.GetLength(0); rivi++)
        {
            for (int sarake = 0; sarake < kartta.GetLength(1); sarake++)
            {
                if (kartta[rivi, sarake] == VarjoMerkki)
                {
                    varjoRivi = rivi;
                    varjoSarake = sarake;
                }
            }
        }

        varjo = new GameObject(VarjonKoko, VarjonKoko, Shape.Circle);
        varjo.Position = RuudunSijainti(varjoRivi, varjoSarake);
        varjo.Color = Color.Purple;
        Add(varjo);
    }


    /// <summary>
    /// Laskee, mihin kohtaan ruutu piirretään.
    /// </summary>
    /// <param name="rivi">Ruudun rivi.</param>
    /// <param name="sarake">Ruudun sarake.</param>
    /// <returns>Ruudun paikka.</returns>
    private Vector RuudunSijainti(int rivi, int sarake)
    {
        double alkuX = -(kartta.GetLength(1) - 1) * RuudunKoko / 2.0;
        double alkuY = (kartta.GetLength(0) - 1) * RuudunKoko / 2.0;

        return new Vector(alkuX + sarake * RuudunKoko, alkuY - rivi * RuudunKoko);
    }


    /// <summary>
    /// Kertoo, onko ruudussa seinä tai onko ruutu kartan ulkopuolella.
    /// </summary>
    /// <param name="rivi">Ruudun rivi.</param>
    /// <param name="sarake">Ruudun sarake.</param>
    /// <returns>true, jos ruutuun ei voi mennä.</returns>
    private bool OnkoSeina(int rivi, int sarake)
    {
        if (rivi < 0 || rivi >= kartta.GetLength(0))
        {
            return true;
        }

        if (sarake < 0 || sarake >= kartta.GetLength(1))
        {
            return true;
        }

        return kartta[rivi, sarake] == SeinaMerkki;
    }


    /// <summary>
    /// Kerää avaimen, jos pelaaja on sen kohdalla.
    /// </summary>
    private void KeraaAvaimet()
    {
        for (int i = avaimet.Count - 1; i >= 0; i--)
        {
            if (Vector.Distance(pelaaja.Position, avaimet[i].Position) < RuudunKoko / 2.0)
            {
                avaimet[i].Destroy();
                avaimet.RemoveAt(i);

                MessageDisplay.Add("Avain kerätty! Avaimia jäljellä: " + avaimet.Count);
            }
        }
    }


    /// <summary>
    /// Avaa uloskäynnin, kun kaikki avaimet on kerätty.
    /// </summary>
    private void AvaaUloskaynti()
    {
        if (avaimet.Count == 0 && !uloskayntiAuki)
        {
            uloskayntiAuki = true;
            uloskaynti.Color = Color.Green;
            ulosNaytto.Text = "Ulos";
            ulosNaytto.TextColor = Color.Green;
            MessageDisplay.Add("Uloskäynti avautui!");
        }
    }


    /// <summary>
    /// Vaihtaa tasoa tai päättää pelin, kun pelaaja pääsee ulos.
    /// </summary>
    private void TarkistaUloskaynti()
    {
        if (!uloskayntiAuki)
        {
            return;
        }

        if (Vector.Distance(pelaaja.Position, uloskaynti.Position) < RuudunKoko / 2.0)
        {
            if (taso == 1)
            {
                taso = 2;
                AloitaTaso();
                return;
            }

            varjoAjastin.Stop();
            peliPaattynyt = true;

            Label voittoNaytto = new Label("Voitit!");
            voittoNaytto.TextColor = Color.White;
            voittoNaytto.Color = Color.Black;
            Add(voittoNaytto);
        }
    }


    /// <summary>
    /// Tarkistaa, osuuko varjo pelaajaan.
    /// </summary>
    private void TarkistaVarjo()
    {
        if (varjoRivi == pelaajaRivi && varjoSarake == pelaajaSarake)
        {
            varjoAjastin.Stop();
            peliPaattynyt = true;

            Label havioNaytto = new Label("Hävisit!");
            havioNaytto.TextColor = Color.White;
            havioNaytto.Color = Color.Black;
            Add(havioNaytto);
        }
    }


    /// <summary>
    /// Liikuttaa varjoa yhden ruudun kohti pelaajaa.
    /// </summary>
    private void LiikutaVarjoa()
    {
        int[,] etaisyys = LaskeEtaisyydetPelaajaan();

        int[] riviMuutokset = { -1, 1, 0, 0 };
        int[] sarakeMuutokset = { 0, 0, -1, 1 };

        int parasRivi = varjoRivi;
        int parasSarake = varjoSarake;
        int parasEtaisyys = 100000;

        for (int i = 0; i < riviMuutokset.Length; i++)
        {
            int rivi = varjoRivi + riviMuutokset[i];
            int sarake = varjoSarake + sarakeMuutokset[i];

            if (OnkoSeina(rivi, sarake))
            {
                continue;
            }

            int matka = etaisyys[rivi, sarake];
            if (matka >= 0 && matka < parasEtaisyys)
            {
                parasEtaisyys = matka;
                parasRivi = rivi;
                parasSarake = sarake;
            }
        }

        if (parasRivi == varjoRivi && parasSarake == varjoSarake)
        {
            return;
        }

        varjoRivi = parasRivi;
        varjoSarake = parasSarake;
        varjo.Position = RuudunSijainti(varjoRivi, varjoSarake);

        TarkistaVarjo();
    }


    /// <summary>
    /// Laskee etäisyydet pelaajasta jokaiseen ruutuun.
    /// </summary>
    /// <returns>Taulukko, jossa on etäisyydet.</returns>
    private int[,] LaskeEtaisyydetPelaajaan()
    {
        int[,] etaisyys = new int[kartta.GetLength(0), kartta.GetLength(1)];

        for (int rivi = 0; rivi < kartta.GetLength(0); rivi++)
        {
            for (int sarake = 0; sarake < kartta.GetLength(1); sarake++)
            {
                etaisyys[rivi, sarake] = -1;
            }
        }

        List<int> rivit = new List<int>();
        List<int> sarakkeet = new List<int>();

        rivit.Add(pelaajaRivi);
        sarakkeet.Add(pelaajaSarake);
        etaisyys[pelaajaRivi, pelaajaSarake] = 0;

        int kohta = 0;
        while (kohta < rivit.Count)
        {
            int rivi = rivit[kohta];
            int sarake = sarakkeet[kohta];
            int seuraava = etaisyys[rivi, sarake] + 1;

            LisaaEtaisyys(rivi - 1, sarake, seuraava, etaisyys, rivit, sarakkeet);
            LisaaEtaisyys(rivi + 1, sarake, seuraava, etaisyys, rivit, sarakkeet);
            LisaaEtaisyys(rivi, sarake - 1, seuraava, etaisyys, rivit, sarakkeet);
            LisaaEtaisyys(rivi, sarake + 1, seuraava, etaisyys, rivit, sarakkeet);

            kohta++;
        }

        return etaisyys;
    }


    /// <summary>
    /// Lisää ruudun jonoon, jos sinne voi mennä.
    /// </summary>
    /// <param name="rivi">Ruudun rivi.</param>
    /// <param name="sarake">Ruudun sarake.</param>
    /// <param name="matka">Matka pelaajasta.</param>
    /// <param name="etaisyys">Etäisyystaulukko.</param>
    /// <param name="rivit">Jonon rivit.</param>
    /// <param name="sarakkeet">Jonon sarakkeet.</param>
    private void LisaaEtaisyys(int rivi, int sarake, int matka, int[,] etaisyys, List<int> rivit, List<int> sarakkeet)
    {
        if (OnkoSeina(rivi, sarake))
        {
            return;
        }

        if (etaisyys[rivi, sarake] >= 0)
        {
            return;
        }

        etaisyys[rivi, sarake] = matka;
        rivit.Add(rivi);
        sarakkeet.Add(sarake);
    }


    /// <summary>
    /// Liikuttaa pelaajaa yhden ruudun, jos edessä ei ole seinää.
    /// </summary>
    /// <param name="suunta">Liikkumissuunta.</param>
    private void LiikutaPelaajaa(Vector suunta)
    {
        if (peliPaattynyt)
        {
            return;
        }

        int uusiRivi = pelaajaRivi - (int)suunta.Y;
        int uusiSarake = pelaajaSarake + (int)suunta.X;

        if (OnkoSeina(uusiRivi, uusiSarake))
        {
            return;
        }

        pelaajaRivi = uusiRivi;
        pelaajaSarake = uusiSarake;
        pelaaja.Position = RuudunSijainti(pelaajaRivi, pelaajaSarake);

        TarkistaVarjo();
        if (peliPaattynyt)
        {
            return;
        }

        KeraaAvaimet();
        AvaaUloskaynti();
        TarkistaUloskaynti();
    }


    /// <summary>
    /// Kytkee näppäimet toimimaan.
    /// </summary>
    private void RekisteroiOhjaimet()
    {
        Keyboard.ListenArrows(ButtonState.Pressed, LiikutaPelaajaa, "Liiku nuolinäppäimillä");
        Keyboard.ListenWSAD(ButtonState.Pressed, LiikutaPelaajaa, "Liiku WASD-näppäimillä");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, KysyLopetus, "Lopeta peli");
        PhoneBackButton.Listen(KysyLopetus, "Lopeta peli");
    }


    /// <summary>
    /// Kysyy suomeksi, haluaako pelaaja lopettaa pelin.
    /// </summary>
    private void KysyLopetus()
    {
        YesNoWindow kysymys = new YesNoWindow("Haluatko lopettaa pelin?", "Kyllä", "Ei");
        kysymys.IsModal = true;
        kysymys.DefaultCancel = 1;
        kysymys.Yes += Exit;
        kysymys.Closed += ikkuna => IsPaused = false;
        IsPaused = true;
        Add(kysymys);
    }
}
