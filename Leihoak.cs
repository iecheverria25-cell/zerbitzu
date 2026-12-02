using System.Drawing;
using System.Windows.Forms;

namespace Hariak;

internal sealed class KontaketaLeihoa : Form
{
    private readonly Label lblkontaketa = new() { AutoSize = true, Text = "Prest" };
    private readonly Button blokeatzailea = new() { AutoSize = true, Text = "Kontatu UI harian" };
    private readonly Button atzekoHaria = new() { AutoSize = true, Text = "Kontatu beste hari batean" };
    private readonly TextBox testua = new() { Width = 240 };
    private Font? letraLodia;
    private Font? letraArrunta;

    public KontaketaLeihoa()
    {
        Text = "6. Atzerako kontaketa";
        ClientSize = new Size(540, 165);
        var agurtu = new Button { AutoSize = true, Text = "Agurtu" };
        var belztu = new Button { AutoSize = true, Text = "Letra lodia" };
        var edukia = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 3 };
        edukia.Controls.Add(Errenkada(blokeatzailea, atzekoHaria, lblkontaketa));
        edukia.Controls.Add(Errenkada(agurtu));
        edukia.Controls.Add(Errenkada(testua, belztu));
        Controls.Add(edukia);

        blokeatzailea.Click += (_, _) =>
        {
            for (int i = 10; i >= 0; i--)
            {
                lblkontaketa.Text = i.ToString();
                lblkontaketa.Refresh(); // Zenbakia margotu, baina sarrerako mezuak ez prozesatu.
                Thread.Sleep(1000);
            }
            lblkontaketa.Text = "Kontaketa amaituta";
        };

        atzekoHaria.Click += (_, _) =>
        {
            blokeatzailea.Enabled = false;
            atzekoHaria.Enabled = false;
            // Progress-ek UI haria gordetzen du eta aldaketak bertan exekutatzen ditu.
            IProgress<string> egoera = new Progress<string>(mezua =>
            {
                if (IsDisposed || Disposing) return;
                lblkontaketa.Text = mezua;
                if (mezua == "Kontaketa amaituta")
                {
                    blokeatzailea.Enabled = true;
                    atzekoHaria.Enabled = true;
                }
            });

            var haria = new Thread(() =>
            {
                for (int i = 10; i >= 0; i--)
                {
                    egoera.Report(i.ToString());
                    Thread.Sleep(1000);
                }
                egoera.Report("Kontaketa amaituta");
            }) { IsBackground = true };
            haria.Start();
        };

        agurtu.Click += (_, _) => MessageBox.Show(this, "Kaixo");
        belztu.Click += (_, _) =>
        {
            letraArrunta ??= new Font(testua.Font, testua.Font.Style & ~FontStyle.Bold);
            letraLodia ??= new Font(testua.Font, testua.Font.Style | FontStyle.Bold);
            testua.Font = testua.Font.Bold ? letraArrunta : letraLodia;
        };
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            letraLodia?.Dispose();
            letraArrunta?.Dispose();
        }
    }

    private static FlowLayoutPanel Errenkada(params Control[] kontrolak)
    {
        var panela = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        panela.Controls.AddRange(kontrolak);
        return panela;
    }
}

internal sealed class LasterketaLeihoa : Form
{
    private readonly NumericUpDown kopurua = new() { Minimum = 2, Maximum = 5, Value = 3, Width = 50 };
    private readonly Button hasi = new() { Text = "Hasi", AutoSize = true };
    private readonly Label emaitza = new() { AutoSize = true };
    private readonly ProgressBar[] barrak = new ProgressBar[5];
    private readonly FlowLayoutPanel[] pistak = new FlowLayoutPanel[5];

    public LasterketaLeihoa()
    {
        Text = "7. Gamelu lasterketa";
        ClientSize = new Size(460, 280);
        var edukia = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(12)
        };
        var aukerak = new FlowLayoutPanel { AutoSize = true };
        aukerak.Controls.AddRange([new Label { Text = "Gamelu kopurua", AutoSize = true }, kopurua, hasi]);
        edukia.Controls.Add(aukerak);

        for (int i = 0; i < barrak.Length; i++)
        {
            barrak[i] = new ProgressBar { Width = 310, Maximum = 100 };
            pistak[i] = new FlowLayoutPanel { AutoSize = true };
            pistak[i].Controls.AddRange([new Label { Text = $"Gamelua {i + 1}", Width = 75 }, barrak[i]]);
            edukia.Controls.Add(pistak[i]);
        }

        edukia.Controls.Add(emaitza);
        Controls.Add(edukia);
        kopurua.ValueChanged += (_, _) => PistakErakutsi();
        PistakErakutsi();
        hasi.Click += async (_, _) => await LasterketaAsync();
    }

    private void PistakErakutsi()
    {
        for (int i = 0; i < pistak.Length; i++)
            pistak[i].Visible = i < kopurua.Value;
    }

    private async Task LasterketaAsync()
    {
        hasi.Enabled = false;
        kopurua.Enabled = false;
        emaitza.Text = "Lasterketa martxan";
        foreach (ProgressBar barra in barrak) barra.Value = 0;

        int irabazlea = -1;

        async Task KorrikaAsync(int i)
        {
            // Atzerapenak UI hariari kontrola itzultzen dio. Eguneratzeak UI harian egiten dira.
            while (irabazlea == -1 && !IsDisposed && !Disposing)
            {
                await Task.Delay(Random.Shared.Next(80, 251));
                if (irabazlea != -1 || IsDisposed || Disposing) return;

                ProgressBar barra = barrak[i];
                barra.Value = Math.Min(100, barra.Value + Random.Shared.Next(3, 14));
                // UI hari bakarrean egiaztatzen denez, irabazle bakarra egongo da.
                if (barra.Value == 100)
                {
                    irabazlea = i;
                    emaitza.Text = $"Gamelua {i + 1} da irabazlea!";
                }
            }
        }

        await Task.WhenAll(Enumerable.Range(0, (int)kopurua.Value).Select(KorrikaAsync));
        if (IsDisposed || Disposing) return;
        kopurua.Enabled = true;
        hasi.Enabled = true;
    }
}
