using System;
using Jypeli;
using Jypeli.Controls;

/// @author Jegor Zadorozhnyi
/// @version 17.11.2026
/// <summary>
/// Sokkelon salaisuus -peli. Ensimmäisessä vaiheessa piirretään sokkelo
/// ja pelaaja voi liikkua käytävissä.
/// </summary>
public class Sokkelo : Game
{
    /// <summary>
    /// Yhden ruudun koko pikseleinä.
    /// </summary>
    private const int RuudunKoko = 40;

    /// <summary>
    /// Pelaajahahmon koko pikseleinä.
    /// </summary>
    private const int HahmonKoko = 30;

    /// <summary>
    /// Lattiaruudun reunan paksuus pikseleinä.
    /// </summary>
    private const int LattianRako = 2;

    /// <summary>
    /// Merkki, joka tarkoittaa seinää kartassa.
    /// </summary>
    private const char SeinaMerkki = '#';

    /// <summary>
    /// Merkki, joka tarkoittaa pelaajan aloitusruutua kartassa.
    /// </summary>
    private const char PelaajaMerkki = 'P';

    /// <summary>
    /// Ensimmäisen tason kartta riveinä.
    /// </summary>
    private static readonly string[] KarttaRivit =
    {
        "###############",
        "#P....#.......#",
        "#.###.#.#####.#",
        "#.#...#.....#.#",
        "#.#.#####.#.#.#",
        "#...#.....#...#",
        "###.#.#####.#.#",
        "#...#.....#...#",
        "#.#####.#.###.#",
        "#.......#.....#",
        "###############"
    };

    /// <summary>
    /// Kartta kaksiulotteisena taulukkona.
    /// </summary>
    private char[,] kartta;

    /// <summary>
    /// Pelaajan olio.
    /// </summary>
    private GameObject pelaaja;

    /// <summary>
    /// Pelaajan nykyinen rivi kartalla.
    /// </summary>
    private int pelaajaRivi;

    /// <summary>
    /// Pelaajan nykyinen sarake kartalla.
    /// </summary>
    private int pelaajaSarake;


    /// <summary>
    /// Käynnistää pelin.
    /// </summary>
    public override void Begin()
    {
        kartta = LueKartta();
        Level.BackgroundColor = Color.Black;

        LuoKentta();
        LuoPelaaja();
        RekisteroiOhjaimet();
    }


    /// <summary>
    /// Muuttaa kartan merkkijonot kaksiulotteiseksi char-taulukoksi.
    /// </summary>
    /// <returns>Kartta kaksiulotteisena taulukkona.</returns>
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
    /// Piirtää kartan seinät ja lattiat.
    /// </summary>
    private void LuoKentta()
    {
        for (int rivi = 0; rivi < kartta.GetLength(0); rivi++)
        {
            for (int sarake = 0; sarake < kartta.GetLength(1); sarake++)
            {
                Vector sijainti = RuudunSijainti(rivi, sarake);

                if (kartta[rivi, sarake] == SeinaMerkki)
                {
                    LuoRuutu(sijainti, RuudunKoko, Color.DarkGray);
                }
                else
                {
                    LuoRuutu(sijainti, RuudunKoko - LattianRako, Color.LightGray);
                }
            }
        }
    }


    /// <summary>
    /// Luo yhden näkyvän ruudun kartalle.
    /// </summary>
    /// <param name="sijainti">Ruudun sijainti pelimaailmassa.</param>
    /// <param name="koko">Ruudun koko pikseleinä.</param>
    /// <param name="vari">Ruudun väri.</param>
    private void LuoRuutu(Vector sijainti, double koko, Color vari)
    {
        GameObject ruutu = new GameObject(koko, koko, Shape.Rectangle);
        ruutu.Position = sijainti;
        ruutu.Color = vari;
        Add(ruutu);
    }


    /// <summary>
    /// Etsii pelaajan aloitusruudun kartalta ja luo pelaajan.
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
    /// Laskee ruudun sijainnin pelimaailmassa.
    /// </summary>
    /// <param name="rivi">Ruudun rivinumero.</param>
    /// <param name="sarake">Ruudun sarakenumero.</param>
    /// <returns>Ruudun sijainti pelimaailmassa.</returns>
    private Vector RuudunSijainti(int rivi, int sarake)
    {
        double alkuX = -(kartta.GetLength(1) - 1) * RuudunKoko / 2.0;
        double alkuY = (kartta.GetLength(0) - 1) * RuudunKoko / 2.0;

        return new Vector(alkuX + sarake * RuudunKoko, alkuY - rivi * RuudunKoko);
    }


    /// <summary>
    /// Tarkistaa, onko annettu ruutu seinä tai kartan ulkopuolella.
    /// </summary>
    /// <param name="rivi">Tarkistettava rivinumero.</param>
    /// <param name="sarake">Tarkistettava sarakenumero.</param>
    /// <returns>true, jos ruutuun ei voi liikkua.</returns>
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
    /// Siirtää pelaajaa yhden ruudun annettuun suuntaan, jos ruutu on vapaa.
    /// </summary>
    /// <param name="suunta">Liikkumissuunta yksikkövektorina.</param>
    private void LiikutaPelaajaa(Vector suunta)
    {
        int uusiRivi = pelaajaRivi - (int)Math.Round(suunta.Y);
        int uusiSarake = pelaajaSarake + (int)Math.Round(suunta.X);

        if (OnkoSeina(uusiRivi, uusiSarake))
        {
            return;
        }

        pelaajaRivi = uusiRivi;
        pelaajaSarake = uusiSarake;
        pelaaja.Position = RuudunSijainti(pelaajaRivi, pelaajaSarake);
    }


    /// <summary>
    /// Rekisteröi näppäimistökuuntelijat.
    /// </summary>
    private void RekisteroiOhjaimet()
    {
        Keyboard.ListenArrows(ButtonState.Pressed, LiikutaPelaajaa, "Liiku nuolinäppäimillä");
        Keyboard.ListenWSAD(ButtonState.Pressed, LiikutaPelaajaa, "Liiku WASD-näppäimillä");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
    }
}
