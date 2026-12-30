// O gatinho que segue o mouse: uma janela transparente por cima da tela, que deixa todo clique passar.
// Lê a posição do mouse, o formato da seta e se um botão está apertado. Move a seta só na brincadeira da mesa, com o mouse parado há 12 segundos; o menu desliga. Não lê teclado. Usa a rede só para ver se há versão nova, ao abrir e uma vez por dia (classe Versao).
// Na primeira vez, abre a página de boas-vindas no navegador.
// Grava um arquivo só, o gatinho.txt, ao lado do programa: onde aparece, em quais programas, qual gatinho, o tamanho e o que ele veste.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// A versão nova: pergunta à página do GitHub qual é a última. Não manda nenhum dado do usuário e não baixa nada sozinho.
public static class Versao
{
    public const string Atual = "1.6", Pagina = "https://github.com/MuriloNM/gatinho-mouse/releases/latest", BoasVindas = "https://murilonm.github.io/gatinho-mouse/?instalado";
    public static void Abrir(string pagina) { try { System.Diagnostics.Process.Start(pagina); } catch (Exception) { } }     // no navegador do usuário
    // Compara dois números de versão. Texto estranho não é versão nova.
    public static string MaisNova(string endereco, string atual)
    {
        Version a, b; int i = (endereco ?? "").LastIndexOf("/tag/v"); if (i < 0) return null; string n = endereco.Substring(i + 6);
        return Version.TryParse(n, out a) && Version.TryParse(atual, out b) && a > b ? n : null;
    }
    // A página responde com o endereço da última versão. Sem internet, ou com erro: nada.
    public static string Procurar(string atual)
    {
        try
        {
            System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;     // TLS 1.2
            var p = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(Pagina); p.Method = "HEAD"; p.AllowAutoRedirect = false; p.UserAgent = "gatinho"; p.Timeout = 15000;
            using (var r = p.GetResponse()) return MaisNova(r.Headers["Location"], atual);
        }
        catch (Exception) { return null; }
    }
}

static class Win
{
    [StructLayout(LayoutKind.Sequential)] public struct PT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct SZ { public int W, H; }
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct BLEND { public byte Op, Flags, Alfa, Formato; }
    [DllImport("user32.dll")] public static extern IntPtr SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out PT p);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [StructLayout(LayoutKind.Sequential)] public struct SETA { public int Tam, Estado; public IntPtr Qual; public PT Onde; }
    [DllImport("user32.dll")] static extern bool GetCursorInfo(ref SETA s);
    [DllImport("user32.dll")] static extern IntPtr LoadCursor(IntPtr h, IntPtr n);
    // A seta vira um "I" em cima de texto: aí o usuário seleciona texto, e não arrasta nada.
    public static bool EmTexto() { var s = new SETA(); s.Tam = Marshal.SizeOf(s); return GetCursorInfo(ref s) && s.Qual != IntPtr.Zero && s.Qual == LoadCursor(IntPtr.Zero, new IntPtr(32513)); }
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] public static extern IntPtr MonitorFromPoint(PT p, uint f);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(PT p);
    [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("dwmapi.dll")] public static extern int DwmFlush();
    [DllImport("shcore.dll")] public static extern int GetDpiForMonitor(IntPtr m, int tipo, out uint x, out uint y);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] public static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int cx, int cy, uint f);
    [DllImport("user32.dll")] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref PT p, ref SZ s, IntPtr src, ref PT sp, int key, ref BLEND b, int f);
    [StructLayout(LayoutKind.Sequential)] public struct BMI { public int Tam, W, H; public short Planos, Cores; public int Comp, Bytes, Px, Py, Usadas, Imp, Cor; }
    [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc, ref BMI b, uint uso, out IntPtr bits, IntPtr s, uint d);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
    [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr h);
}

class Janela : Form
{
    readonly System.Diagnostics.Stopwatch cronometro = System.Diagnostics.Stopwatch.StartNew();
    readonly NotifyIcon bandeja = new NotifyIcon();
    readonly EventWaitHandle fechar;
    readonly Cerebro gato;
    double ultimo, checagem, tamanho = 0.85;
    string onde = "tudo";               // so: só nos programas da lista; menos: em todos, menos os da lista; tudo: em todo lugar
    readonly System.Collections.Generic.List<string> lugares = new System.Collections.Generic.List<string> { "claude" };
    IntPtr dentro;                     // no modo "so", a janela em que ele está
    bool apertado, texto, escondido, pausado, derruba = true;     // derruba: ele pode empurrar a seta
    bool recebido;                     // a página de boas-vindas já abriu uma vez
    string nova;                       // a versão nova, se há uma
    volatile int ritmo = 1; volatile bool acabou;

    public Janela(EventWaitHandle f)
    {
        fechar = f;
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; Size = new Size(1, 1); Text = "Gatinho";
        Win.PT p; Win.GetCursorPos(out p);
        gato = new Cerebro(p.X - 260, p.Y + 60);
        var menu = new ContextMenuStrip();
        var pausar = new ToolStripMenuItem("Pausar");
        Action alternar = delegate { pausado = !pausado; pausar.Text = pausado ? "Continuar" : "Pausar"; bandeja.Text = pausado ? "Gatinho do mouse (pausado)" : "Gatinho do mouse"; checagem = 0; };
        pausar.Click += delegate { alternar(); };
        bandeja.MouseClick += delegate(object q, MouseEventArgs b) { if (b.Button == MouseButtons.Left) alternar(); };
        menu.Items.Add(pausar); menu.Items.Add(new ToolStripSeparator());
        Lembrar();
        var v = gato.Veste;
        Escolha(menu, "Gatinho", v.Gato, x => { v.Gato = x; TrocarIcone(); }, "preto", "Pretinho", "branco", "Branco", "cinza", "Cinza", "laranja", "Laranja", "siames", "Siamês");
        Escolha(menu, "Pescoço", v.Pescoco, x => v.Pescoco = x, "", "Nada", "cachecol", "Cachecol", "gravata", "Gravata", "borboleta", "Gravata-borboleta");
        Escolha(menu, "Cabeça", v.Cabeca, x => v.Cabeca = x, "", "Nada", "laco", "Lacinho");
        Escolha(menu, "Corpo", v.Corpo, x => v.Corpo = x, "", "Nada", "vestido", "Vestidinho", "saia", "Sainha");
        Escolha(menu, "Cor", v.Cor, x => v.Cor = x, "vermelho", "Vermelho", "rosa", "Rosa", "azul", "Azul", "amarelo", "Amarelo", "verde", "Verde", "roxo", "Roxo");
        Escolha(menu, "Onde aparece", onde, x => { onde = x; checagem = 0; }, "so", "Só nos programas da lista", "menos", "Em todos, menos os da lista", "tudo", "Em todo lugar");
        var lista = new ToolStripMenuItem("Programas da lista"); lista.DropDownItems.Add("..."); lista.DropDownOpening += delegate { ListarProgramas(lista); }; menu.Items.Add(lista);
        Escolha(menu, "Tamanho", tamanho.ToString(Ponto), x => tamanho = double.Parse(x, Ponto), "0.6", "Pequeno", "0.85", "Médio", "1.25", "Grande");
        Escolha(menu, "Derrubar a setinha", derruba ? "sim" : "nao", x => derruba = x == "sim", "sim", "De vez em quando", "nao", "Nunca");
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Como brincar", null, delegate { Versao.Abrir(Versao.BoasVindas); });
        menu.Items.Add("Fechar", null, delegate { Close(); });
        bandeja.ContextMenuStrip = menu; bandeja.Text = "Gatinho do mouse"; TrocarIcone(); bandeja.Visible = true;
    }

    static readonly System.Globalization.CultureInfo Ponto = System.Globalization.CultureInfo.InvariantCulture;
    public static string Arquivo = System.IO.Path.Combine(Application.StartupPath, "gatinho.txt");

    // Um submenu com uma marca só. itens: valor e nome, aos pares.
    void Escolha(ContextMenuStrip menu, string nome, string atual, Action<string> muda, params string[] itens)
    {
        var pai = new ToolStripMenuItem(nome);
        for (int i = 0; i < itens.Length; i += 2)
        {
            string valor = itens[i]; var item = new ToolStripMenuItem(itens[i + 1]) { Checked = valor == atual };
            item.Click += delegate { muda(valor); foreach (ToolStripMenuItem x in pai.DropDownItems) x.Checked = x == item; Guardar(); };
            pai.DropDownItems.Add(item);
        }
        menu.Items.Add(pai);
    }

    // O arquivo tem uma linha por escolha. Valor que o programa não conhece fica de fora.
    void Lembrar()
    {
        string[] l; try { l = System.IO.File.ReadAllLines(Arquivo); } catch (Exception) { return; }
        foreach (var x in l)
        {
            var k = x.Split('='); if (k.Length != 2) continue; string q = k[1].Trim(); double n;
            switch (k[0].Trim())
            {
                case "boasvindas": recebido = q == "sim"; break;
                case "derrubar": derruba = q != "nao"; break;
                case "onde": if (q == "so" || q == "menos" || q == "tudo") onde = q; break;
                case "programas": lugares.Clear(); foreach (var y in q.Split(';')) if (y.Trim() != "") lugares.Add(y.Trim().ToLowerInvariant()); break;
                case "gatinho": if (Pelo.Turma.ContainsKey(q)) gato.Veste.Gato = q; break;
                case "tamanho": if (double.TryParse(q, System.Globalization.NumberStyles.Float, Ponto, out n) && (n == 0.6 || n == 0.85 || n == 1.25)) tamanho = n; break;
                case "pescoco": if (q == "cachecol" || q == "gravata" || q == "borboleta") gato.Veste.Pescoco = q; break;
                case "cabeca": if (q == "laco") gato.Veste.Cabeca = q; break;
                case "corpo": if (q == "vestido" || q == "saia") gato.Veste.Corpo = q; break;
                case "cor": if (Veste.Cores.ContainsKey(q)) gato.Veste.Cor = q; break;
            }
        }
    }
    bool Guardar()
    {
        var v = gato.Veste;
        try { System.IO.File.WriteAllLines(Arquivo, new[] { "boasvindas=" + (recebido ? "sim" : "nao"), "derrubar=" + (derruba ? "sim" : "nao"), "onde=" + onde, "programas=" + string.Join(";", lugares.ToArray()), "gatinho=" + v.Gato, "tamanho=" + tamanho.ToString(Ponto), "pescoco=" + v.Pescoco, "cabeca=" + v.Cabeca, "corpo=" + v.Corpo, "cor=" + v.Cor }); return true; }
        catch (Exception) { return false; }   // sem permissão na pasta: a escolha vale só até fechar
    }

    void TrocarIcone() { var velho = bandeja.Icon; bandeja.Icon = Icone(gato.Veste.Gato, nova != null); if (velho != null) velho.Dispose(); }
    static Icon Icone(string qual, bool ponto)
    {
        using (var b = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(b))
            {
                // Só a cabeça: o corpo inteiro fica pequeno demais perto do relógio.
                Desenho.Gato(g, new Cerebro(0, 0) { Giro = Math.PI / 2, Veste = new Veste { Gato = qual } }, 16, 48, 0.62f);
                if (ponto) { g.SmoothingMode = SmoothingMode.AntiAlias; g.FillEllipse(Brushes.White, 19, 19, 13, 13); using (var azul = new SolidBrush(Color.FromArgb(47, 128, 230))) g.FillEllipse(azul, 21, 21, 9, 9); }
            }
            IntPtr h = b.GetHicon();
            try { return (Icon)Icon.FromHandle(h).Clone(); } finally { Win.DestroyIcon(h); }
        }
    }

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams
    {
        get
        {
            var c = base.CreateParams;
            // Em camadas, atravessada pelo clique, fora do Alt+Tab, sem foco e sempre por cima.
            c.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return c;
        }
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); ultimo = cronometro.Elapsed.TotalSeconds;
        // Na primeira vez, a página de boas-vindas. Se não dá para gravar que ela já abriu, ela não abre: senão, abriria toda vez.
        if (!recebido) { recebido = true; if (Guardar()) Versao.Abrir(Versao.BoasVindas); }
        // Andando, ele acompanha as atualizações do monitor. Parado, basta um ritmo menor.
        var t = new Thread(delegate()
        {
            while (!acabou)
            {
                // Num monitor de 165, são uns 80 desenhos por segundo: o olho não vê a diferença, e custa a metade.
                if (ritmo > 1) Thread.Sleep(ritmo);
                else do { if (Win.DwmFlush() != 0) Thread.Sleep(10); } while (cronometro.Elapsed.TotalSeconds - ultimo < 0.009);
                try { Invoke((Action)Quadro); } catch (InvalidOperationException) { return; }
            }
        });
        t.IsBackground = true; t.Start();
        var v = new Thread(delegate()
        {
            Thread.Sleep(20000);
            while (!acabou)
            {
                string n = Versao.Procurar(Versao.Atual);
                if (n != null) try { Invoke((Action)delegate { Avisar(n); }); } catch (InvalidOperationException) { return; }
                Thread.Sleep(24 * 3600 * 1000);
            }
        });
        v.IsBackground = true; v.Start();
    }
    // Discreto: um balãozinho por 7 segundos, um ponto azul no ícone e uma linha no alto do menu, que abre a página de baixar.
    void Avisar(string n)
    {
        var menu = bandeja.ContextMenuStrip; if (nova != null) menu.Items.RemoveAt(0);
        nova = n; gato.Avisar = 7; TrocarIcone();
        var item = new ToolStripMenuItem("Baixar a versão " + n); item.Font = new Font(item.Font, FontStyle.Bold);
        item.Click += delegate { Versao.Abrir(Versao.Pagina); };
        menu.Items.Insert(0, item);
    }
    protected override void OnFormClosed(FormClosedEventArgs e) { acabou = true; bandeja.Visible = false; bandeja.Dispose(); Papel(0); base.OnFormClosed(e); }

    // Jogo ou vídeo em tela cheia: a janela da frente cobre o monitor inteiro e não tem barra de título.
    static bool TelaCheia()
    {
        IntPtr h = Win.GetForegroundWindow(); Win.RECT r;
        if (h == IntPtr.Zero || h == Win.GetShellWindow() || !Win.GetWindowRect(h, out r)) return false;
        if ((Win.GetWindowLong(h, -16) & 0x00C00000) == 0x00C00000) return false;
        var tela = Screen.FromHandle(h).Bounds;
        if (r.L > tela.Left || r.T > tela.Top || r.R < tela.Right || r.B < tela.Bottom) return false;
        var classe = new System.Text.StringBuilder(64); GetClassName(h, classe, 64);
        return classe.ToString() != "WorkerW" && classe.ToString() != "Progman";
    }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);

    // O programa dono da janela, em minúsculas. Vazio: não há janela, ou o programa fechou no meio.
    static string Dono(IntPtr h)
    {
        uint id; if (h == IntPtr.Zero) return ""; Win.GetWindowThreadProcessId(h, out id);
        try { using (var p = System.Diagnostics.Process.GetProcessById((int)id)) return p.ProcessName.ToLowerInvariant(); } catch (Exception) { return ""; }
    }
    bool NaLista(IntPtr h) { return lugares.Contains(Dono(h)); }
    // "Só nos da lista": a janela que está debaixo do mouse; se não é da lista, a da frente. Zero: nenhuma das duas serve.
    IntPtr AcharJanela(Win.PT m)
    {
        foreach (var h in new[] { Win.GetAncestor(Win.WindowFromPoint(m), 2), Win.GetForegroundWindow() })
        {
            Win.RECT r; if (h == IntPtr.Zero || Win.IsIconic(h) || !Win.GetWindowRect(h, out r) || r.R - r.L < 300 || r.B - r.T < 200) continue;
            if (NaLista(h)) return h;
        }
        return IntPtr.Zero;
    }

    // A lista do menu: os programas marcados e os que têm janela aberta agora.
    void ListarProgramas(ToolStripMenuItem pai)
    {
        var nomes = new System.Collections.Generic.SortedDictionary<string, string>(); foreach (var x in lugares) nomes[x] = x;
        foreach (var p in System.Diagnostics.Process.GetProcesses())
            using (p)
                try
                {
                    string k = p.ProcessName.ToLowerInvariant(); if (p.MainWindowHandle == IntPtr.Zero || p.MainWindowTitle == "" || k == "gatinho" || k == "testar") continue;
                    if (!nomes.ContainsKey(k) || nomes[k] == k) nomes[k] = p.ProcessName;
                    string d = p.MainModule.FileVersionInfo.FileDescription; if (!string.IsNullOrWhiteSpace(d)) nomes[k] = d.Trim();
                }
                catch (Exception) { }   // programa protegido, ou que fechou agora: fica o nome simples
        pai.DropDownItems.Clear();
        foreach (var x in nomes)
        {
            string k = x.Key; var item = new ToolStripMenuItem(x.Value.Replace("&", "&&")) { Checked = lugares.Contains(k), Tag = k };
            item.Click += delegate { if (!lugares.Remove(k)) lugares.Add(k); item.Checked = lugares.Contains(k); checagem = 0; Guardar(); };
            pai.DropDownItems.Add(item);
        }
    }
    // No modo "so", ele não passa da beira da janela, mesmo com o mouse fora dela.
    void MarcarArea()
    {
        Win.RECT r; if (dentro != IntPtr.Zero && Win.GetWindowRect(dentro, out r)) gato.Area = RectangleF.FromLTRB(r.L, r.T, r.R, r.B); else gato.Area = RectangleF.Empty;
    }

    void Quadro()
    {
        if (acabou) return;
        if (fechar.WaitOne(0)) { Close(); return; }
        double agora = cronometro.Elapsed.TotalSeconds, dt = Math.Min(0.1, agora - ultimo); ultimo = agora;
        Win.PT m;
        if (!Win.GetCursorPos(out m)) return;   // tela bloqueada
        uint px, py;
        if (Win.GetDpiForMonitor(Win.MonitorFromPoint(m, 2), 0, out px, out py) != 0) px = 96;
        double e = tamanho * px / 96.0;
        bool botao = ((Win.GetAsyncKeyState(1) | Win.GetAsyncKeyState(2)) & 0x8000) != 0, clicou = botao && !apertado; apertado = botao; if (clicou) texto = Win.EmTexto();

        if (agora - checagem > 0.5)
        {
            checagem = agora;
            bool cheia = pausado;
            dentro = onde == "so" ? AcharJanela(m) : IntPtr.Zero;
            if (onde == "so") cheia |= dentro == IntPtr.Zero;
            else cheia |= TelaCheia() || onde == "menos" && NaLista(Win.GetAncestor(Win.WindowFromPoint(m), 2));
            if (gato.Acao != Acao.Espia) gato.Tela = Screen.FromPoint(new Point((int)gato.X, (int)gato.Y)).Bounds;
            MarcarArea(); if (escondido && !cheia) gato.Entrar(e);
            if (cheia != escondido) { escondido = cheia; Visible = !cheia; }
            if (!cheia) Win.SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x13);
        }
        if (dentro != IntPtr.Zero) MarcarArea();
        // Escondido ou pausado, ele nunca mexe na seta.
        gato.PodeDerrubar = derruba && !escondido; gato.Passo(dt, m.X, m.Y, clicou, e, botao && !texto);
        if (gato.Move && !botao) Win.SetCursorPos((int)gato.PedeX, (int)gato.PedeY);
        ritmo = escondido ? 200 : gato.Acao == Acao.Andando || gato.Acao == Acao.Correndo || gato.Acao == Acao.Bote || gato.Acao == Acao.Arrasto || gato.Acao == Acao.Coelho || gato.Acao == Acao.Ronda || gato.Acao == Acao.Mesa || gato.Acao == Acao.Trama || gato.Acao == Acao.Rodopio || gato.Acao == Acao.Espia || gato.Acao == Acao.Caixa && gato.Vel > 0 ? 1 : gato.Acao == Acao.Dormindo ? 40 : 15;
        if (!escondido && !acabou) Pintar((float)e);
    }

    // O papel do desenho: a mesma memória serve ao desenho e à janela, sem cópia. Só muda quando a escala muda.
    IntPtr mem, papel, velho; Bitmap folha; Graphics lapis; float escala;
    void Papel(float e)
    {
        if (folha != null) { lapis.Dispose(); folha.Dispose(); Win.SelectObject(mem, velho); Win.DeleteObject(papel); Win.DeleteDC(mem); folha = null; }
        escala = e; if (e == 0) return;
        var s = Desenho.Tela(e); IntPtr bits;
        var f = new Win.BMI { Tam = 40, W = s.Width, H = -s.Height, Planos = 1, Cores = 32 };
        mem = Win.CreateCompatibleDC(IntPtr.Zero); papel = Win.CreateDIBSection(mem, ref f, 0, out bits, IntPtr.Zero, 0); velho = Win.SelectObject(mem, papel);
        folha = new Bitmap(s.Width, s.Height, s.Width * 4, PixelFormat.Format32bppPArgb, bits); lapis = Graphics.FromImage(folha);
    }

    void Pintar(float e)
    {
        if (folha == null || e != escala) Papel(e);
        var pes = Desenho.Pes(e);
        lapis.Clear(Color.Transparent); Desenho.Gato(lapis, gato, pes.X, pes.Y, e); lapis.Flush(FlushIntention.Sync);
        var p = new Win.PT { X = (int)Math.Round(gato.X) - pes.X, Y = (int)Math.Round(gato.Y) - pes.Y };
        var z = new Win.SZ { W = folha.Width, H = folha.Height }; var o = new Win.PT(); var f = new Win.BLEND { Alfa = 255, Formato = 1 };
        Win.UpdateLayeredWindow(Handle, IntPtr.Zero, ref p, ref z, mem, ref o, 0, ref f, 2);
    }

    [STAThread]
    static void Main(string[] a)
    {
        bool novo;
        using (var f = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\GatinhoMouse.fechar", out novo))
        {
            // Aberto de novo, só existe um. Com "fechar", manda o que está aberto sair.
            if (a.Length > 0 && a[0] == "fechar") { if (!novo) f.Set(); return; }
            if (!novo) return;
            try { Win.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch (EntryPointNotFoundException) { }
            Application.Run(new Janela(f));
        }
    }
}
