using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Hariak;

internal static class Program
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private static readonly object FitxategiBlokeoa = new();

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        while (true)
        {
            Console.WriteLine("""
                
                1. Hari sinplea eta Join
                2. Hogeita hamar hari
                3. Webguneak aztertu
                4. Race condition
                5. Deadlock
                6. Atzerako kontaketa
                7. Gamelu lasterketa
                0. Irten
                """);
            switch (Console.ReadLine())
            {
                case "1": HariSinplea(true); HariSinplea(false); break;
                case "2": HogeitaHamarHari(); break;
                case "3": Webguneak(); break;
                case "4": Kontagailua(false); Kontagailua(true); break;
                case "5": Deadlock(true); Deadlock(false); break;
                case "6":
                    using (var leihoa = new KontaketaLeihoa()) Application.Run(leihoa);
                    break;
                case "7":
                    using (var leihoa = new LasterketaLeihoa()) Application.Run(leihoa);
                    break;
                case "0":
                case null: return;
                default: Console.WriteLine("Aukeratu 0 eta 7 arteko zenbaki bat."); break;
            }
        }
    }

    private static void HariSinplea(bool join)
    {
        Console.WriteLine(join ? "Join erabilita" : "Join gabe");
        var haria = new Thread(() => Console.WriteLine("Kaixo haritik"));
        haria.Start();
        if (join) haria.Join();
        Console.WriteLine("Kaixo nagusitik");
    }

    private static void HogeitaHamarHari()
    {
        var hariak = new Thread[30];
        for (int i = 0; i < hariak.Length; i++)
        {
            int indizea = i + 1;
            hariak[i] = new Thread(() => Console.WriteLine($"Kaixo haritik {indizea}"));
            hariak[i].Start();
        }

        Console.WriteLine("Kaixo nagusitik");
        foreach (Thread haria in hariak) haria.Join();
    }

    private static void Webguneak()
    {
        string[] urlak =
        [
            "https://example.com/",
            "https://www.iana.org/domains/reserved",
            "https://example.org/",
            "https://www.w3.org/"
        ];
        Thread[] hariak = urlak.Select(url => new Thread(() => AztertuWebgunea(url))).ToArray();
        foreach (Thread haria in hariak) haria.Start();
        foreach (Thread haria in hariak) haria.Join();
        Console.WriteLine("Denak amaituta");
    }

    private static void AztertuWebgunea(string url)
    {
        try
        {
            string html = Http.GetStringAsync(url).GetAwaiter().GetResult();
            const RegexOptions aukerak = RegexOptions.IgnoreCase | RegexOptions.Singleline;
            Match titulua = Regex.Match(html, @"<title\b[^>]*>(.*?)</title\s*>", aukerak);
            if (!titulua.Success)
            {
                Console.WriteLine($"Ez da titulurik aurkitu: {url}");
                return;
            }

            string izenburua = Regex.Replace(WebUtility.HtmlDecode(titulua.Groups[1].Value), @"\s+", " ").Trim();
            var estekak = new List<string>();
            foreach (Match a in Regex.Matches(html, @"<a\b(?:[^'""<>]|""[^""]*""|'[^']*')*>", aukerak))
            {
                Match href = Regex.Match(a.Value, @"\s+href\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>]+))", aukerak);
                if (!href.Success) continue;
                string balioa = WebUtility.HtmlDecode(href.Groups.Cast<Group>().Skip(1).First(g => g.Success).Value).Trim();
                if (Uri.TryCreate(balioa, UriKind.Absolute, out Uri? esteka)
                    && (esteka.Scheme == Uri.UriSchemeHttp || esteka.Scheme == Uri.UriSchemeHttps))
                {
                    estekak.Add(balioa);
                }
            }

            string izena = string.Concat(izenburua.Select(c =>
                Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            izena = izena[..Math.Min(izena.Length, 100)].TrimEnd('.', ' ');
            if (izena.Length == 0) izena = "Izenbururik gabe";
            if (Regex.IsMatch(izena.Split('.')[0], @"^(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])$", RegexOptions.IgnoreCase))
                izena = "_" + izena;

            string karpeta = Path.Combine(Environment.CurrentDirectory, "WebEmaitzak");
            Directory.CreateDirectory(karpeta);
            string bidea;
            lock (FitxategiBlokeoa)
            {
                bidea = Path.Combine(karpeta, izena + ".txt");
                for (int i = 2; File.Exists(bidea); i++)
                    bidea = Path.Combine(karpeta, $"{izena} ({i}).txt");
                File.WriteAllLines(bidea, new[] { izenburua }.Concat(estekak.Distinct()));
            }
            Console.WriteLine(bidea);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"{url}: {e.Message}");
        }
    }

    private static void Kontagailua(bool blokeoa)
    {
        const int errepikapenak = 1000;
        int kontagailua = 0;
        object giltza = new();
        using var hesi = new Barrier(2);

        void Handitu()
        {
            for (int i = 0; i < errepikapenak; i++)
            {
                if (blokeoa)
                {
                    lock (giltza) kontagailua++;
                }
                else
                {
                    // Biek balio bera irakurtzen dute. Idazketa batek bestea gainidazten du.
                    int aurrekoa = kontagailua;
                    hesi.SignalAndWait();
                    kontagailua = aurrekoa + 1;
                    hesi.SignalAndWait();
                }
            }
        }

        var lehenengoa = new Thread(Handitu);
        var bigarrena = new Thread(Handitu);
        lehenengoa.Start();
        bigarrena.Start();
        lehenengoa.Join();
        bigarrena.Join();
        Console.WriteLine($"lock {(blokeoa ? "erabilita" : "gabe")}: {kontagailua} (espero zena: {2 * errepikapenak})");
    }

    private static void Deadlock(bool sortu)
    {
        object a = new();
        object b = new();
        // Hirugarren parte-hartzailea Main da. Bi giltzak hartuta daudela ziurtatzen du.
        var hesi = new Barrier(3);

        void Hartu(object lehena, object bigarrena, string izena)
        {
            lock (lehena)
            {
                if (sortu)
                {
                    // Biek lehen giltza eusten dute bigarrena eskatu aurretik.
                    hesi.SignalAndWait();
                }

                lock (bigarrena) Console.WriteLine($"{izena}: bi giltzak hartuta");
            }
        }

        var lehenengoa = new Thread(() => Hartu(a, b, "1. haria")) { IsBackground = sortu };
        var bigarrena = new Thread(() => Hartu(sortu ? b : a, sortu ? a : b, "2. haria")) { IsBackground = sortu };
        lehenengoa.Start();
        bigarrena.Start();

        if (sortu)
        {
            hesi.SignalAndWait();
            if (!lehenengoa.Join(500))
                Console.WriteLine("Deadlock: hari bakoitzak besteak duen giltza behar du.");
        }
        else
        {
            lehenengoa.Join();
            bigarrena.Join();
            Console.WriteLine("Bi hariek A eta B ordena bera erabili dute.");
        }
    }
}
