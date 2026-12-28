using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

class HostBot : Form {
  string cfg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "host.txt");
  TextBox campo;
  Button botao;
  ProgressBar carga;
  WebBrowser web;
  int deslocado;

  Label Texto(string t, float tam, int y, int alt, Color c) {
    Label l = new Label();
    l.Text = t; l.Font = new Font("Segoe UI", tam); l.ForeColor = c;
    l.TextAlign = ContentAlignment.MiddleCenter; l.SetBounds(0, y, 420, alt);
    Controls.Add(l); return l;
  }

  HostBot() {
    Text = "HostBot"; ClientSize = new Size(420, 430); BackColor = Color.FromArgb(13, 15, 18);
    MinimumSize = new Size(440, 470);
    StartPosition = FormStartPosition.CenterScreen;
    try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

    PictureBox logo = new PictureBox();
    try { logo.Image = Icon.ToBitmap(); } catch { }
    logo.SizeMode = PictureBoxSizeMode.Zoom; logo.SetBounds(162, 30, 96, 96);
    Controls.Add(logo);

    Texto("HostBot", 22, 135, 45, Color.White);
    Texto("Sua hospedagem de bots 24h", 10, 180, 25, Color.Silver);
    Texto("Link do seu site na Discloud", 10, 235, 25, Color.White);

    campo = new TextBox();
    campo.Font = new Font("Segoe UI", 12); campo.SetBounds(50, 265, 320, 30);
    campo.Text = File.Exists(cfg) ? File.ReadAllText(cfg).Trim() : "https://SEU-SUBDOMINIO.discloud.app";
    Controls.Add(campo);

    botao = new Button();
    botao.Text = "Conectar"; botao.Font = new Font("Segoe UI", 12, FontStyle.Bold);
    botao.BackColor = Color.FromArgb(20, 99, 255); botao.ForeColor = Color.White;
    botao.FlatStyle = FlatStyle.Flat; botao.FlatAppearance.BorderSize = 0;
    botao.SetBounds(50, 320, 320, 48);
    botao.Click += Conectar; Controls.Add(botao);
    AcceptButton = botao;

    carga = new ProgressBar();
    carga.Style = ProgressBarStyle.Marquee;
    carga.SetBounds(50, 385, 320, 6);
    carga.Visible = false;
    Controls.Add(carga);
  }

  void Conectar(object s, EventArgs e) {
    string end = campo.Text.Trim();
    if (end == "") return;
    if (!end.StartsWith("http://") && !end.StartsWith("https://")) end = "https://" + end;

    Uri u;
    if (!Uri.TryCreate(end, UriKind.Absolute, out u) || end.Contains(" ") || end.Contains("\"")) {
      MessageBox.Show("Endereço inválido", "HostBot");
      return;
    }

    botao.Enabled = false;
    carga.Visible = true;

    try {
      if (web == null) {
        web = new WebBrowser();
        web.Dock = DockStyle.Fill;
        web.Visible = false;
        web.ScriptErrorsSuppressed = true;
        web.DocumentCompleted += (o, a) => {
          if (!botao.Enabled) {
            if (web.ReadyState == WebBrowserReadyState.Complete) {
              Mostrar();
            }
          }
        };
        Controls.Add(web);
      }

      File.WriteAllText(cfg, end);
      web.Navigate(u.AbsoluteUri);
    }
    catch (Exception x) {
      Voltar();
      MessageBox.Show("Erro ao abrir o painel: " + x.Message, "HostBot");
    }
  }

  void Mostrar() {
    botao.Enabled = true;
    carga.Visible = false;
    web.Visible = true;
    web.BringToFront();
    WindowState = FormWindowState.Maximized;
  }

  void Voltar() {
    botao.Enabled = true;
    carga.Visible = false;
    if (web != null) web.Visible = false;
    WindowState = FormWindowState.Normal;
    ClientSize = new Size(420, 430);
  }

  protected override void OnResize(EventArgs e) {
    base.OnResize(e);
    int dx = (ClientSize.Width - 420) / 2 - deslocado;
    foreach (Control x in Controls)
      if (!(x is WebBrowser)) x.Left += dx;
    deslocado += dx;
  }

  [STAThread]
  static void Main() {
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    Application.Run(new HostBot());
  }
}
