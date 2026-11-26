using System.Collections.Generic;
using Jypeli;
using Jypeli.Controls;
using Jypeli.Widgets;

/// @author Jegor Zadorozhnyi
/// @version 26.11.2026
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
    /// Otsikon paikka ruudulla.
    /// </summary>
    private const double OtsikonKorkeus = 265;

    /// <summary>
    /// Avainlaskurin paikka ruudulla.
    /// </summary>
    private const double AvainNaytonKorkeus = 235;

    /// <summary>
    /// Lattian reunan paksuus pikseleinä.
    /// </summary>
    private const int LattianRako = 2;

    /// <summary>
    /// Kuinka monta avainta kartalla on.
    /// </summary>
    private const int AvaintenMaara = 3;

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
    /// Pelin kartta riveinä.
    /// </summary>
    private static readonly string[] KarttaRivit =
    {
        "###############",
        "#P....#...K...#",
        "#.###.#.#####.#",
        "#.#...#.....#.#",
        "#.#.#####.#.#.#",
        "#...#..K..#...#",
        "###.#.#####.#.#",
        "#...#...K.#...#",
        "#.#####.#.###.#",
        "#.......#.X...#",
        "###############"
    };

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
    /// Pelin otsikko.
    /// </summary>
    private Label otsikkoNaytto;

    /// <summary>
    /// Avainten laskuri.
    /// </summary>
    private Label avainNaytto;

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
    /// Käynnistää pelin.
    /// </summary>
    public override void Begin()
    {
        AloitaTaso();
    }


    /// <summary>
    /// Valmistaa tason alusta.
    /// </summary>
    private void AloitaTaso()
    {
        ClearAll();

        kartta = LueKartta();
        avaimet = new List<GameObject>();
        uloskayntiAuki = false;

        Level.BackgroundColor = Color.Black;

        LuoKentta();
        LuoPelaaja();
        LuoNaytot();
        RekisteroiOhjaimet();

        MessageDisplay.Add("Kerää " + AvaintenMaara + " avainta ja mene uloskäyntiin!");
    }


    /// <summary>
    /// Lukee kartan kaksiulotteiseen taulukkoon.
    /// </summary>
    /// <returns>Kartta taulukkona.</returns>
    private char[,] LueKartta()
    {
        char[,] tulos = new char[KarttaRivit.Length, KarttaRivit[0].Length];

        for (int rivi = 0; rivi < KarttaRivit.Length; rivi++)
        {
            for (int sarake = 0; sarake < tulos.GetLength(1); sarake++)
            {
                tulos[rivi, sarake] = KarttaRivit[rivi][sarake];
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
            sijainti.X - UloskaynninKoko / 2.0,
            sijainti.Y - UloskaynninKoko);
        ulosNaytto.TextColor = Color.White;
        Add(ulosNaytto);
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
    /// Luo otsikon ja avainlaskurin.
    /// </summary>
    private void LuoNaytot()
    {
        otsikkoNaytto = new Label();
        otsikkoNaytto.Text = "SOKKELON SALAISUUS";
        otsikkoNaytto.Position = new Vector(
            -kartta.GetLength(1) * RuudunKoko / 2.0,
            OtsikonKorkeus);
        otsikkoNaytto.TextColor = Color.White;
        Add(otsikkoNaytto);

        avainNaytto = new Label();
        avainNaytto.Position = new Vector(
            -kartta.GetLength(1) * RuudunKoko / 2.0,
            AvainNaytonKorkeus);
        avainNaytto.TextColor = Color.Yellow;
        Add(avainNaytto);

        PaivitaAvainNaytto();
    }


    /// <summary>
    /// Päivittää avainlaskurin tekstin.
    /// </summary>
    private void PaivitaAvainNaytto()
    {
        avainNaytto.Text = "Avaimet: " + (AvaintenMaara - avaimet.Count) + "/" + AvaintenMaara;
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
                PaivitaAvainNaytto();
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
    /// Lopettaa tason, jos pelaaja pääsee avoimeen uloskäyntiin.
    /// </summary>
    private void TarkistaUloskaynti()
    {
        if (!uloskayntiAuki)
        {
            return;
        }

        if (Vector.Distance(pelaaja.Position, uloskaynti.Position) < RuudunKoko / 2.0)
        {
            MessageDisplay.Add("Taso läpäisty!");
            AloitaTaso();
        }
    }


    /// <summary>
    /// Liikuttaa pelaajaa yhden ruudun, jos edessä ei ole seinää.
    /// </summary>
    /// <param name="suunta">Liikkumissuunta.</param>
    private void LiikutaPelaajaa(Vector suunta)
    {
        int uusiRivi = pelaajaRivi - (int)suunta.Y;
        int uusiSarake = pelaajaSarake + (int)suunta.X;

        if (OnkoSeina(uusiRivi, uusiSarake))
        {
            return;
        }

        pelaajaRivi = uusiRivi;
        pelaajaSarake = uusiSarake;
        pelaaja.Position = RuudunSijainti(pelaajaRivi, pelaajaSarake);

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
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
    }
}
