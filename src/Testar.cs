// Testa o comportamento do gatinho com um mouse simulado, sem abrir janela.
using System;
using System.Collections.Generic;
using System.Drawing;

static class Testar
{
    static int falhas;
    static void Conferir(string o, bool ok) { Console.WriteLine((ok ? "ok     " : "FALHA  ") + o); if (!ok) falhas++; }
    static List<Acao> Rodar(Cerebro c, double seg, double mx, double my, bool clique)
    {
        var l = new List<Acao> { c.Acao };
        for (double t = 0; t < seg; t += 1 / 60.0) { c.Passo(1 / 60.0, mx, my, clique && t == 0, 1); if (l[l.Count - 1] != c.Acao) l.Add(c.Acao); }
        return l;
    }
    static Bitmap Foto(Cerebro c, float e)
    {
        var s = Desenho.Tela(e); var p = Desenho.Pes(e); var b = new Bitmap(s.Width, s.Height);
        using (var g = Graphics.FromImage(b)) Desenho.Gato(g, c, p.X, p.Y, e);
        return b;
    }
    static double Custo(string qual)
    {
        var c = new Cerebro(0, 0) { Veste = new Veste { Gato = qual } }; var s = Desenho.Tela(0.85f); var p = Desenho.Pes(0.85f);
        using (var b = new Bitmap(s.Width, s.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb)) using (var g = Graphics.FromImage(b))
        {
            var r = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 300; i++) { g.Clear(Color.Transparent); c.Passo(1 / 60.0, 600 * Math.Sin(i / 60.0), 0, false, 1); Desenho.Gato(g, c, p.X, p.Y, 0.85f); }
            return r.Elapsed.TotalMilliseconds / 300;
        }
    }
    static bool Cortado(Bitmap b)
    {
        for (int x = 0; x < b.Width; x++) if (b.GetPixel(x, 0).A + b.GetPixel(x, b.Height - 1).A > 0) return true;
        for (int y = 0; y < b.Height; y++) if (b.GetPixel(0, y).A + b.GetPixel(b.Width - 1, y).A > 0) return true;
        return false;
    }
    static object Campo(object o, string n) { return o.GetType().GetField(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(o); }
    // Clica nas opções do menu, abre outra janela e vê se a escolha voltou. O arquivo do usuário é guardado antes e devolvido no fim.
    static void Menu()
    {
        // Um arquivo só do teste: as escolhas do usuário ficam em bin/gatinho.txt, e o teste não encosta nelas.
        string arq = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gatinho-teste-" + Guid.NewGuid().ToString("N") + ".txt"); Janela.Arquivo = arq;
        try
        {
            System.IO.File.Delete(arq);
            using (var f = new System.Threading.EventWaitHandle(false, System.Threading.EventResetMode.AutoReset))
            {
                Func<Janela> abre = () => new Janela(f);
                Func<Janela, string> le = j => { var v = ((Cerebro)Campo(j, "gato")).Veste; return Campo(j, "onde") + ":" + string.Join(";", ((List<string>)Campo(j, "lugares")).ToArray()) + "," + v.Gato + "," + v.Pescoco + "," + v.Cabeca + "," + v.Corpo + "," + v.Cor + "," + ((double)Campo(j, "tamanho")).ToString(System.Globalization.CultureInfo.InvariantCulture); };
                Action<Janela> fecha = j => { ((System.Windows.Forms.NotifyIcon)Campo(j, "bandeja")).Dispose(); j.Dispose(); };
                var a = abre(); Conferir("abre sem adereço na primeira vez", le(a) == "tudo:claude,preto,,,,vermelho,0.85");
                int marcas = 0;
                foreach (var par in new[] { "Gatinho/Siamês", "Pescoço/Gravata", "Pescoço/Cachecol", "Cabeça/Lacinho", "Corpo/Sainha", "Cor/Roxo", "Tamanho/Grande", "Onde aparece/Em todos, menos os da lista", "Derrubar a setinha/Nunca" })
                {
                    var n = par.Split('/'); var menu = ((System.Windows.Forms.NotifyIcon)Campo(a, "bandeja")).ContextMenuStrip;
                    foreach (System.Windows.Forms.ToolStripItem p in menu.Items) if (p.Text == n[0]) foreach (System.Windows.Forms.ToolStripMenuItem q in ((System.Windows.Forms.ToolStripMenuItem)p).DropDownItems) if (q.Text == n[1]) q.PerformClick();
                }
                foreach (System.Windows.Forms.ToolStripItem p in ((System.Windows.Forms.NotifyIcon)Campo(a, "bandeja")).ContextMenuStrip.Items)
                    if (p is System.Windows.Forms.ToolStripMenuItem) foreach (System.Windows.Forms.ToolStripMenuItem q in ((System.Windows.Forms.ToolStripMenuItem)p).DropDownItems) if (q.Checked) marcas++;
                string certo = "menos:claude,siames,cachecol,laco,saia,roxo,1.25"; Conferir("o menu muda a roupa, com uma marca por lista", le(a) == certo && marcas == 8 && !(bool)Campo(a, "derruba"));
                // A lista de programas: mostra o marcado, e o clique tira e põe de volta.
                var lista = new System.Windows.Forms.ToolStripMenuItem(); typeof(Janela).GetMethod("ListarProgramas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(a, new object[] { lista });
                System.Windows.Forms.ToolStripMenuItem cl = null; foreach (System.Windows.Forms.ToolStripMenuItem x in lista.DropDownItems) if ((string)x.Tag == "claude") cl = x;
                bool marcado = cl != null && cl.Checked; cl.PerformClick(); bool saiu = le(a).StartsWith("menos:,"); cl.PerformClick();
                Conferir("a lista de programas marca e desmarca (" + lista.DropDownItems.Count + " programas)", marcado && saiu && le(a) == certo); fecha(a);
                var b = abre(); Conferir("lembra a escolha ao reabrir", le(b) == certo && !(bool)Campo(b, "derruba"));
                typeof(Janela).GetMethod("Avisar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(b, new object[] { "9.9" }); typeof(Janela).GetMethod("Avisar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(b, new object[] { "9.10" });
                var mb = ((System.Windows.Forms.NotifyIcon)Campo(b, "bandeja")).ContextMenuStrip; Conferir("a versão nova entra no menu uma vez só", mb.Items[0].Text == "Baixar a versão 9.10" && mb.Items[1].Text == "Pausar"); fecha(b);
                System.IO.File.WriteAllText(arq, "onde=lua\ngatinho=dragao\ntamanho=99\ncor=abacate\nlixo\npescoco=cachecol"); var c = abre(); Conferir("ignora valor estranho no arquivo", le(c) == "tudo:claude,preto,cachecol,,,vermelho,0.85"); fecha(c);
            }
        }
        finally { System.IO.File.Delete(arq); }
    }
    static readonly Veste[] Roupas = {
        new Veste { Pescoco = "cachecol" }, new Veste { Pescoco = "gravata", Cor = "azul" }, new Veste { Pescoco = "borboleta" }, new Veste { Cabeca = "laco", Cor = "rosa" },
        new Veste { Corpo = "vestido", Cor = "rosa" }, new Veste { Corpo = "saia", Cor = "roxo" }, new Veste { Corpo = "vestido", Cabeca = "laco", Pescoco = "cachecol", Cor = "verde" }, new Veste(),
        new Veste { Gato = "branco" }, new Veste { Gato = "cinza" }, new Veste { Gato = "laranja" }, new Veste { Gato = "siames" }, new Veste { Gato = "laranja", Corpo = "saia", Pescoco = "borboleta", Cabeca = "laco", Cor = "azul" } };
    // Um passeio completo: corre, para, dá a patada, volta, dorme e acorda. Chama ver a cada quadro.
    static void Passeio(Action<Cerebro, int> ver)
    {
        var c = new Cerebro(0, 500) { Calmo = true };
        for (int i = 0; i < 60 * 24; i++) { double t = i / 60.0; c.Passo(1 / 60.0, t < 1 ? 50 : t < 5 ? 800 : t < 20 ? 60 : 700, t < 5 ? 462 : 700, i == 60 * 4, 1); ver(c, i); }
    }
    // Ataque, tontura e carinho, com um mouse de mentira. Cada quadro tem de caber na janela, com roupa e em qualquer lado.
    static void Brincadeiras()
    {
        bool corta = false; int n = 0; double pula = 0; Cerebro.Rondas = 0; Cerebro.Manhas = false;
        Func<Cerebro, double, Func<double, PointF>, List<Acao>> brinca = (k, seg, rato) =>
        {
            var l = new List<Acao> { k.Acao }; double[] a = null;
            for (double t = 0; t < seg; t += 1 / 60.0)
            {
                var m = rato(t); k.Passo(1 / 60.0, m.X, m.Y, false, 1); if (l[l.Count - 1] != k.Acao) l.Add(k.Acao);
                if (a != null) for (int j = 0; j < a.Length; j++) pula = Math.Max(pula, Math.Abs(a[j] - k.P[j])); a = (double[])k.P.Clone();
                if (n++ % 9 == 0) { k.Veste = Roupas[n / 9 % Roupas.Length]; using (var b = Foto(k, 0.85f)) corta |= Cortado(b); }
            }
            return l;
        };
        var c = new Cerebro(500, 500); var s = brinca(c, 7, t => new PointF(550, 462));
        Conferir("ataca o mouse parado: " + string.Join(" ", s), string.Join(" ", s) == "Sentado Tocaia Bote Sentado" && Math.Abs(c.X - 550) < 40 && Math.Abs(c.Y - 462) < 12);
        s = brinca(c, 14, t => new PointF(550, 462)); Conferir("ataca uma vez só por parada, e depois dorme", !s.Contains(Acao.Tocaia) && c.Acao == Acao.Dormindo);
        c = new Cerebro(500, 500); s = brinca(c, 6, t => t < 4.6 ? new PointF(550, 462) : new PointF(1400, 462));
        Conferir("desiste do ataque se o mouse foge: " + string.Join(" ", s), s.Contains(Acao.Tocaia) && !s.Contains(Acao.Bote) && s.Contains(Acao.Correndo));
        c = new Cerebro(500, 500); s = brinca(c, 5, t => new PointF((float)(500 + 110 * Math.Cos(t * 9)), (float)(455 + 80 * Math.Sin(t * 9))));
        Conferir("fica tonto com o mouse girando", s.Contains(Acao.Tonto));
        c = new Cerebro(500, 500); s = brinca(c, 12, t => new PointF((float)(500 + 300 * Math.Sin(t * 3)), 455));
        Conferir("ida e volta não deixa tonto", !s.Contains(Acao.Tonto));
        c = new Cerebro(500, 500); s = brinca(c, 3, t => new PointF((float)(500 + 25 * Math.Sin(t * 4)), 440)); double amor = c.Amor; brinca(c, 2.6, t => new PointF(500, 440));
        Conferir("gosta do carinho e para quando ele acaba", amor > .9 && c.Amor < .1 && s.Count == 1);
        // Tapinhas: conta quantas vezes a pata sobe. Um clique, um tapa; seis cliques seguidos, seis tapas, em pé e com as duas patas.
        Func<double, int[]> bate = cada =>
        {
            var k = new Cerebro(500, 500) { Calmo = true }; int n1 = 0; bool sobe = false, em = false; var maos = new HashSet<int>(); double[] a = null;
            for (int i = 0; i < 300; i++)
            {
                k.Passo(1 / 60.0, 550, 462, cada == 0 ? i == 0 : i < 6 * cada && i % (int)cada == 0, 1); em |= k.EmPeso > .8;
                if (k.Pata > .6 && !sobe) { n1++; sobe = true; maos.Add(k.Mao); } else if (k.Pata < .3) sobe = false;
                if (a != null) for (int j = 0; j < a.Length; j++) pula = Math.Max(pula, Math.Abs(a[j] - k.P[j])); a = (double[])k.P.Clone();
                if (i % 5 == 0) { k.Veste = Roupas[i / 5 % Roupas.Length]; using (var b = Foto(k, 0.85f)) corta |= Cortado(b); }
            }
            return new[] { n1, em ? 1 : 0, maos.Count, k.Acao == Acao.Sentado ? 1 : 0 };
        };
        var um = bate(0); var seis = bate(12); Conferir("um clique, um tapa sentado", um[0] == 1 && um[1] == 0 && um[3] == 1);
        Conferir("seis cliques, " + seis[0] + " tapas, em pé e com as duas patas", seis[0] == 6 && seis[1] == 1 && seis[2] == 2 && seis[3] == 1);
        // O tapa vai até a seta: no auge dele, há pata no ponto da seta, e antes do clique não havia. Embaixo, ele bate sentado; acima da cabeça, em pé.
        string erra = ""; foreach (var alvo in new[] { new[] { 46, -38, 0 }, new[] { 38, 4, 0 }, new[] { 4, 12, 0 }, new[] { -34, 6, 0 }, new[] { 34, -78, 1 } })
        {
            var k = new Cerebro(500, 500) { Calmo = true }; for (int i = 0; i < 50; i++) k.Passo(1 / 60.0, 500 + alvo[0], 500 + alvo[1], false, 1);
            Func<bool> tem = () => { var z = Desenho.Pes(1); using (var b = Foto(k, 1)) return b.GetPixel(z.X + alvo[0], z.Y + alvo[1]).A > 200; };
            bool havia = tem(), toca = false, em = false; for (int i = 0; i < 60; i++) { k.Passo(1 / 60.0, 500 + alvo[0], 500 + alvo[1], i == 0, 1); if (k.Pata > .95) toca |= tem(); em |= k.EmPeso > .5; }
            if (havia || !toca || em != (alvo[2] == 1)) erra += " " + alvo[0] + "," + alvo[1] + (havia ? " já tinha" : !toca ? " não chega" : " pose");
        }
        Conferir("o tapa chega na seta, em cima e embaixo" + erra, erra == "");
        // As marcas das costas continuam à vista quando ele para: conta os pontos da cor da marca, sem o rabo, andando e sentado.
        foreach (string cor in new[] { "laranja", "cinza", "branco" })
        {
            var k = new Cerebro(500, 500) { Calmo = true, Veste = new Veste { Gato = cor } }; var tinta = Pelo.Turma[cor].Marca;
            Func<int> tintas = () => { int n1 = 0; var z = Desenho.Pes(1); using (var b = Foto(k, 1)) for (int x = z.X - 18; x < z.X + 18; x++) for (int y = z.Y - 46; y < z.Y - 6; y++) { var w = b.GetPixel(x, y); if (Math.Abs(w.R - tinta.R) + Math.Abs(w.G - tinta.G) + Math.Abs(w.B - tinta.B) < 12) n1++; } return n1; };
            double mx = 550; for (int i = 0; i < 90; i++) { mx += 1.5; k.Passo(1 / 60.0, mx, 462, false, 1); } int anda = tintas(), menor = 9999; for (int i = 0; i < 90; i++) { k.Passo(1 / 60.0, mx, 462, false, 1); menor = Math.Min(menor, tintas()); }
            Conferir("as marcas ficam quando ele para, " + cor + " (andando " + anda + ", menor parado " + menor + ")", anda > 30 && menor > anda * .2);     // sentado, a listra é curta de propósito: comprida, parecia costela
        }
        int vezesEmPe = 0; for (int z = 0; z < 400; z++) { var k = new Cerebro(500, 500); System.Threading.Thread.SpinWait(1); for (int i = 0; i < 30; i++) k.Passo(1 / 60.0, 550, 462, i == 0, 1); if (k.EmPeso > .5) vezesEmPe++; if (z % 20 == 0) System.Threading.Thread.Sleep(16); }
        Conferir("às vezes um clique só faz ele ficar em pé (" + vezesEmPe + " em 400)", vezesEmPe > 0 && vezesEmPe < 300);
        // Laser: persegue a própria seta, bem mais rápido; bate nela quando alcança; depois para e descansa.
        c = new Cerebro(200, 500) { Calmo = true, Laser = 3 }; s = brinca(c, 2, t => new PointF(900, 462));
        Conferir("no laser, corre até a seta e bate nela: " + string.Join(" ", s), s.Contains(Acao.Correndo) && s.Contains(Acao.Patada) && Math.Abs(c.X - 866) < 27 && Math.Abs(c.Y - 470) < 27);
        c = new Cerebro(500, 500) { Calmo = true, Laser = 3 }; brinca(c, 3, t => new PointF((float)(500 + 330 * Math.Sin(t * 2.6)), 450)); brinca(c, .8, t => new PointF(1300, 450)); double px0 = c.X;
        brinca(c, .8, t => new PointF(1300, 450)); bool descansa = c.X == px0 && c.Acao == Acao.Sentado; brinca(c, 4, t => new PointF(1300, 450));
        Conferir("depois do laser, para, descansa e volta a seguir", descansa && Math.Abs(c.X - 1250) < 45);
        // Arrasto: o botão fica apertado, e a seta anda. Ele empurra por trás; se o rumo inverte, puxa; e dá a volta sozinho.
        Func<Cerebro, double, Func<double, PointF>, string> arrasta = (k, seg, rato) =>
        {
            string o = ""; double[] a = null; double longe = 0; int solto = 0;
            for (double t = 0; t < seg; t += 1 / 60.0)
            {
                var m = rato(t); k.Passo(1 / 60.0, m.X, m.Y, t == 0, 1, true); string q = k.Acao != Acao.Arrasto ? "" : k.Puxando ? "P" : "E"; if (q != "" && !o.EndsWith(q)) o += q;
                if (k.Acao == Acao.Arrasto && k.T > .5) longe = Math.Max(longe, Math.Abs(m.X - k.X - 42 * Math.Cos(k.Giro)) + Math.Abs(k.Y - m.Y - 8 + 42 * Math.Sin(k.Giro) * Math.Sin(.38))); if (k.Acao != Acao.Arrasto) solto++;
                if (a != null) for (int j = 0; j < a.Length; j++) pula = Math.Max(pula, Math.Abs(a[j] - k.P[j])); a = (double[])k.P.Clone();
                if (n++ % 5 == 0) { k.Veste = Roupas[n / 5 % Roupas.Length]; using (var b = Foto(k, 0.85f)) corta |= Cortado(b); }
            }
            return o + (longe < 6 ? "" : " longe " + (int)longe) + (solto < 90 ? "" : " solto " + solto);
        };
        foreach (double vel in new[] { 80.0, 300, 900 }) foreach (int z in new[] { -1, 1 })
        {
            c = new Cerebro(500, 500) { Calmo = true }; string o = arrasta(c, 3, t => new PointF((float)(550 + z * vel * t), 462)); Conferir("arrastando a " + z * vel + ", ele empurra: " + o, o == "E" && c.Esquerda == z < 0);
            o = arrasta(c, 3, t => new PointF((float)(550 + z * vel * (t < 1 ? 3 + t : 5 - t)), 462)); Conferir("  o rumo inverte, e ele puxa sem trocar de lugar: " + o, o == "EP" && c.Esquerda == z < 0);
            Rodar(c, 2, 550 + z * vel * 2, 462, false); Conferir("  soltou, ele senta", c.Acao == Acao.Sentado && !c.Leva);
        }
        c = new Cerebro(500, 500); string dv = arrasta(c, 14, t => new PointF((float)(550 + 150 * t), 462)); Conferir("num arrasto comprido, ele dá a volta sozinho: " + dv, dv.StartsWith("EPE"));
        c = new Cerebro(500, 500) { Calmo = true }; dv = arrasta(c, 3, t => new PointF(550, (float)(462 - 200 * t))); Conferir("para cima, ele vai junto: " + dv, dv == "E");
        c = new Cerebro(500, 500); dv = arrasta(c, 6, t => new PointF((float)(550 + 90 * Math.Cos(t * 9)), (float)(462 + 70 * Math.Sin(t * 9)))); Conferir("arrastando depressa em roda, ele não solta nem fica tonto: " + dv, c.Acao != Acao.Tonto && !dv.Contains("solto"));
        c = new Cerebro(500, 500) { Calmo = true }; dv = arrasta(c, 2, t => new PointF(550 + (t > .1 ? 6 : 0), 462)); Conferir("botão apertado sem arrastar não conta", dv.StartsWith(" ") && !c.Leva);
        c = new Cerebro(500, 500) { Calmo = true, Tela = new RectangleF(0, 0, 1920, 1080) }; arrasta(c, 4, t => new PointF((float)Math.Max(30, 550 - 200 * t), 462)); dv = arrasta(c, 2, t => new PointF((float)Math.Min(300, 30 + 200 * t), 462)); Conferir("na beira da tela, ele fica do lado que cabe", c.X > 0 && c.X < 1920);
        // Coelhadinha: o mouse mexe perto das patas. Ele agarra por baixo, solta quando o mouse para ou foge, e descansa depois.
        c = new Cerebro(500, 500); s = brinca(c, 4, t => new PointF((float)(510 + 14 * Math.Sin(t * 9)), 492)); bool vira = c.Rola > .9 && c.Acao == Acao.Coelho; bool dura = c.Acao == Acao.Coelho; s.AddRange(brinca(c, 3.4, t => new PointF(510, 460))); vira &= dura;
        Conferir("coelhadinha com o mouse embaixo, e solta quando ele para: " + string.Join(" ", s), vira && c.Acao != Acao.Coelho && c.Rola < .05);
        c = new Cerebro(500, 500); brinca(c, 1.5, t => new PointF((float)(510 + 14 * Math.Sin(t * 9)), 492)); vira = c.Acao == Acao.Coelho; brinca(c, 2, t => new PointF(1300, 460)); Conferir("larga a coelhadinha se o mouse foge", vira && c.X > 1000);
        c = new Cerebro(500, 500); s = brinca(c, 3, t => new PointF((float)(500 + 25 * Math.Sin(t * 4)), 440)); Conferir("carinho na cabeça não vira coelhadinha", !s.Contains(Acao.Coelho) && c.Amor > .9);
        // Coelhadinha comprida: com o mouse mexendo, ela dura bem mais que os 5 segundos de antes.
        c = new Cerebro(500, 500); int noChao = 0; for (int i = 0; i < 60 * 14; i++) { c.Passo(1 / 60.0, 510 + 14 * Math.Sin(i / 60.0 * 9), 492, false, 1); if (c.Acao == Acao.Coelho) noChao++; } Conferir("a coelhadinha dura (" + noChao / 60 + " s de 14)", noChao > 60 * 9);
        // O rabo: andando, ele usa todos os jeitos e passa boa parte do tempo no normal. A ponta não dá pulo.
        {
            var usados = new System.Collections.Generic.HashSet<int>(); int normal = 0, total = 0; double pulo = 0; for (int v = 0; v < 40; v++) { var k = new Cerebro(500, 500) { Calmo = true }; double mx = 550, antes = 0; for (int i = 0; i < 60 * 12; i++) { if (i % 360 < 240) mx += 1.6; k.Passo(1 / 60.0, mx, 462, false, 1); if (i > 0) pulo = Math.Max(pulo, Math.Abs(k.Ponta - antes)); antes = k.Ponta; if (k.Acao == Acao.Andando) { total++; if (k.Jeito < 0) normal++; else usados.Add(k.Jeito); } } }
            Conferir("o rabo tem vida própria (" + usados.Count + " jeitos, " + normal * 100 / total + "% normal, passo da ponta " + pulo.ToString("0.000") + ")", usados.Count >= 5 && normal > total * .4 && normal < total * .8 && pulo < .06);
        }
        // As voltinhas: ele passa por todos os lados do mouse, sem salto, e acaba no bote.
        foreach (int lado in new[] { -1, 1 })
        {
            c = new Cerebro(550 + 50 * lado, 500) { Calmo = true }; brinca(c, 1, t => new PointF(550, 462)); c.Comecar(Acao.Ronda, 550, 462, 1); int quadros = 0; double ox = c.X, oy = c.Y, passo = 0;
            s = brinca(c, 11, t => { passo = Math.Max(passo, Math.Abs(c.X - ox) + Math.Abs(c.Y - oy)); ox = c.X; oy = c.Y; if (c.Acao == Acao.Ronda) quadros |= (c.X > 550 ? 1 : 2) << (c.Y > 474 ? 2 : 0); return new PointF(550, 462); });
            Conferir("dá voltinhas e ataca (maior passo " + passo.ToString("0.0") + "): " + string.Join(" ", s), string.Join(" ", s).StartsWith("Ronda Tocaia Bote Sentado") && quadros == 15 && passo < 8);
        }
        c = new Cerebro(500, 500) { Calmo = true }; brinca(c, 1, t => new PointF(550, 462)); c.Comecar(Acao.Ronda, 550, 462, 1); s = brinca(c, 4, t => new PointF(t < 1 ? 550 : 1200, 462)); Conferir("larga as voltinhas se o mouse foge", !s.Contains(Acao.Bote) && c.X > 1000);
        // A mesa: a seta anda até a beira e cai. A mão no mouse, um clique ou a opção desligada param na hora.
        foreach (double e in new[] { .6, .85, 1.25 }) foreach (int lado in new[] { -1, 1 })
        {
            double mx = 900, my = 462, de = my, corre = 0; c = new Cerebro(mx + 50 * e * lado, my + 38 * e) { Calmo = true, PodeDerrubar = true, Tela = new RectangleF(0, 0, 1920, 1080) }; bool cabe = true;
            for (int i = 0; i < 60; i++) c.Passo(1 / 60.0, mx, my, false, e); c.Comecar(Acao.Mesa, mx, my, e); int fim = 0;
            for (int i = 0; i < 480 && c.Acao == Acao.Mesa; i++) { c.Passo(1 / 60.0, mx, my, false, e); if (c.Move) { corre = Math.Max(corre, Math.Abs(c.PedeX - mx)); mx = c.PedeX; my = c.PedeY; } fim = i; if (i % 5 == 0) { c.Veste = Roupas[i / 5 % Roupas.Length]; using (var b = Foto(c, (float)e)) cabe &= !Cortado(b); } }
            Conferir("derruba a seta (escala " + e + ", lado " + lado + "): caiu " + (int)(my - de) + " em " + (fim / 60.0).ToString("0.0") + " s", Math.Abs(my - de - 130 * e) < 3 && (mx - 900) * lado < 0 && c.Acao == Acao.Sentado && !c.Move && cabe && corre < 14);
        }
        bool insiste = false; for (int caso = 0; caso < 4; caso++) foreach (int quando in new[] { 20, 90, 150, 200, 215 })
        {
            double mx = 900, my = 462; c = new Cerebro(850, 500) { Calmo = true, PodeDerrubar = true, Tela = new RectangleF(0, 0, 1920, 1080) }; for (int i = 0; i < 60; i++) c.Passo(1 / 60.0, mx, my, false, 1); c.Comecar(Acao.Mesa, mx, my, 1); bool teima = false;
            for (int i = 0; i < 300; i++)
            {
                if (i == quando) { if (caso == 0) mx += 5; if (caso == 3) c.PodeDerrubar = false; }
                c.Passo(1 / 60.0, mx, my, caso == 1 && i == quando, 1, caso == 2 && i >= quando); if (c.Move) { mx = c.PedeX; my = c.PedeY; } if (i >= quando) teima |= c.Move;
            }
            insiste |= teima || c.Acao == Acao.Mesa;
        }
        Conferir("para de mexer na seta com a mão, o clique, o botão ou a opção desligada", !insiste);
        // Sozinho: só depois de 12 segundos com o mouse sem mexer, e nunca com a opção desligada.
        Func<bool, double, double> espera = (pode, treme) =>
        {
            c = new Cerebro(100, 500) { PodeDerrubar = pode, Tela = new RectangleF(0, 0, 1920, 1080) };
            for (int i = 0; i < 60 * 60; i++) { c.Passo(1 / 60.0, 900 + (treme > 0 && i % 60 == 0 ? treme : 0), 462, false, 1); if (c.Acao == Acao.Mesa) return i / 60.0; } return -1;
        };
        double quandoVem = 0; for (int i = 0; i < 12; i++) { double v = espera(true, 0); quandoVem = v < 0 ? 999 : Math.Max(quandoVem, v); if (v < 12) quandoVem = 999; } Conferir("sobe na mesa sozinho (12 vezes) em até " + quandoVem.ToString("0.0") + " s", quandoVem >= 12 && quandoVem < 30);
        Conferir("sem a mesa: opção desligada ou mouse em uso", espera(false, 0) < 0 && espera(true, 3) < 0);
        // A trama: vem antes da mesa. A mão no mouse desmancha o plano.
        c = new Cerebro(500, 500) { Calmo = true, PodeDerrubar = true }; brinca(c, 1, t => new PointF(550, 462)); c.Comecar(Acao.Trama, 550, 462, 1); s = brinca(c, 4, t => new PointF(550, 462)); bool cara = c.Malicia > .95; s = brinca(c, 1, t => new PointF(550, 462)); Conferir("trama antes de subir na mesa: " + string.Join(" ", s), cara && s.Contains(Acao.Mesa));
        c = new Cerebro(500, 500) { Calmo = true, PodeDerrubar = true }; brinca(c, 1, t => new PointF(550, 462)); c.Comecar(Acao.Trama, 550, 462, 1); s = brinca(c, 6, t => new PointF(t < 2 ? 550 : 1000, 462)); Conferir("desmancha o plano se o mouse mexe", !s.Contains(Acao.Mesa) && c.X > 900 && c.Malicia < .05);
        // Atrás do rabo, espiar e pãozinho.
        c = new Cerebro(500, 500) { Calmo = true }; brinca(c, 1, t => new PointF(550, 462)); c.Comecar(Acao.Rodopio, 550, 462, 1); double voltas = 0, g1 = c.Giro; s = brinca(c, 6, t => { voltas += Math.Abs(Math.Atan2(Math.Sin(c.Giro - g1), Math.Cos(c.Giro - g1))); g1 = c.Giro; return new PointF(550, 462); });
        Conferir("corre atrás do rabo e fica tonto: " + string.Join(" ", s) + ", " + (voltas / 2 / Math.PI).ToString("0.0") + " voltas", string.Join(" ", s).StartsWith("Rodopio Tonto Sentado") && voltas > 15 && Math.Abs(c.X - 500) < 60);
        c = new Cerebro(500, 800) { Calmo = true, Tela = new RectangleF(0, 0, 1920, 1080) }; brinca(c, 1, t => new PointF(550, 762)); c.Comecar(Acao.Espia, 550, 762, 1); double some = 0, vaza = 0;
        for (int i = 0; i < 540; i++) { c.Passo(1 / 60.0, 550, 762, false, 1); some = Math.Max(some, c.Y); if (i % 6 == 0 && !double.IsNaN(c.Beira)) { var pe = Desenho.Pes(1); using (var b = Foto(c, 1)) { int corteY = pe.Y + (int)(c.Beira - Math.Round(c.Y)) + 2; for (int y = Math.Max(0, corteY); y < b.Height; y += 3) for (int x = 0; x < b.Width; x += 3) if (b.GetPixel(x, y).A > 0) vaza++; } } }
        Conferir("espia na beira da tela e volta, sem vazar para fora", some == 1176 && vaza == 0 && c.Y < 1080 && c.Acao != Acao.Espia && double.IsNaN(c.Beira));
        c = new Cerebro(500, 800) { Calmo = true, Tela = new RectangleF(0, 0, 1920, 1080) }; brinca(c, 1, t => new PointF(550, 762)); c.Comecar(Acao.Espia, 550, 762, 1); brinca(c, 6, t => new PointF(t < 2.5 ? 550 : 1200, 400)); Conferir("larga a espiada se o mouse foge", c.X > 1000 && c.Y < 500);
        Cerebro.Manhas = true; var viu = new Dictionary<Acao, int>(); foreach (var a in new[] { Acao.Rodopio, Acao.Espia, Acao.Massa }) viu[a] = 0; for (int k = 0; k < 120; k++) { c = new Cerebro(100, 500) { Tela = new RectangleF(0, 0, 1920, 1080) }; var antes = c.Acao; for (int i = 0; i < 900; i++) { c.Passo(1 / 30.0, 900, 462, false, 1); if (c.Acao != antes && viu.ContainsKey(c.Acao)) viu[c.Acao]++; antes = c.Acao; } } Cerebro.Manhas = false;
        Conferir("em 120 paradas, faz sozinho: rabo " + viu[Acao.Rodopio] + ", espia " + viu[Acao.Espia] + ", pãozinho " + viu[Acao.Massa], viu[Acao.Rodopio] > 2 && viu[Acao.Espia] > 5 && viu[Acao.Massa] > 5);
        // Dez minutos com o mouse largado: a seta cai uma vez só. Com a mão mexendo o mouse a cada 2 minutos, cai mais vezes, e uma parte vem da soneca.
        // A derrubada que vem da soneca é rara: em 8 rodadas ela às vezes não aparece. Por isso, em uso são 24.
        Func<bool, int, int[]> conta = (maoMexe, rodadas) =>
        {
            int cai = 0, soneca = 0; for (int k = 0; k < rodadas; k++)
            {
                double mx = 900, my = 462; bool dormiu = false; var antes = Acao.Sentado; c = new Cerebro(100, 500) { PodeDerrubar = true, Tela = new RectangleF(0, 0, 1920, 1080) };
                for (int i = 0; i < 30 * 600; i++)
                {
                    if (maoMexe && i % 3600 == 3599) { mx = mx > 900 ? 500 : 1300; my = 462; } c.Passo(1 / 30.0, mx, my, false, 1); if (c.Move) { mx = c.PedeX; my = c.PedeY; }
                    if (c.Acao == Acao.Dormindo) dormiu = true; else if (c.Acao == Acao.Andando) dormiu = false; if (c.Acao == Acao.Mesa && antes != Acao.Mesa) { cai++; if (dormiu) soneca++; } antes = c.Acao;
                }
            }
            return new[] { cai, soneca };
        };
        var largado = conta(false, 8); var usado = conta(true, 24); Conferir("em rodadas de 10 minutos: largado " + largado[0] + " em 8, em uso " + usado[0] + " em 24" + " (da soneca " + usado[1] + ")", largado[0] == 8 && usado[0] >= 78 && usado[0] <= 120 && usado[1] > 0);
        // O mouse no nariz: vesguinho, qualquer um. Fora dele, não.
        c = new Cerebro(500, 500) { Calmo = true }; Rodar(c, 1, 505, 447, false); double melhor = 0, my0 = 0; for (int y = 425; y < 475; y += 3) { var k = new Cerebro(500, 500) { Calmo = true }; Rodar(k, 1.5, 508, y, false); if (k.Nariz > melhor) { melhor = k.Nariz; my0 = y; } }
        c = new Cerebro(500, 500) { Calmo = true }; Rodar(c, 2, 508, my0, false); double vn = c.Nariz; Rodar(c, 1, 560, my0, false); Conferir("fica vesguinho com o mouse no nariz, e só ali (altura " + my0 + ")", melhor > .9 && vn > .9 && c.Nariz < .1);
        int aberta = 0; for (int i = 0; i < 60 * 120; i++) { c.Passo(1 / 60.0, 560, my0, false, 1); if (c.Solta < 0) aberta++; } Conferir("a boca fica fechada quase sempre (aberta " + aberta / 60 + " s em 120)", aberta > 60 && aberta < 60 * 12);
        // Caixinha: depois de dormir bastante, ele vai, usa, cobre, volta ao mesmo lugar, e dorme outra vez.
        c = new Cerebro(500, 500) { Tela = new RectangleF(0, 0, 1920, 1080) }; s = brinca(c, 80, t => new PointF(550, 462)); string cs = string.Join(" ", s);
        Conferir("depois de dormir, vai à caixinha uma vez só: " + cs, cs.EndsWith("Dormindo Acordando Sentado Caixa Sentado Bocejo Dormindo") && Math.Abs(c.X - 512) < 40 && c.Caixa == 0);
        for (int lado = -1; lado <= 1; lado += 2) { c = new Cerebro(500, 500) { Calmo = true, Vai = true }; double mx = 500 + 50 * lado; s = brinca(c, 12, t => new PointF((float)mx, 462)); Conferir("caixinha do outro lado do mouse, e volta", s.Contains(Acao.Caixa) && c.Acao != Acao.Caixa && c.CaixaLado == -lado && c.X == 500 && c.Coberto == 1); }
        c = new Cerebro(80, 500) { Calmo = true, Vai = true, Tela = new RectangleF(0, 0, 1920, 1080) }; brinca(c, 3, t => new PointF(130, 462)); Conferir("na beira da tela, a caixinha vai para o lado que cabe", c.CaixaLado == 1);
        c = new Cerebro(500, 500) { Calmo = true, Vai = true, Tela = new RectangleF(440, 0, 120, 1080) }; s = brinca(c, 3, t => new PointF(550, 462)); Conferir("sem espaço, não tem caixinha", !s.Contains(Acao.Caixa));
        c = new Cerebro(500, 500) { Calmo = true, Vai = true }; s = brinca(c, 9, t => t < 4 ? new PointF(550, 462) : new PointF(1500, 462)); Conferir("larga a caixinha se o mouse vai embora: " + string.Join(" ", s), s.Contains(Acao.Caixa) && Math.Abs(c.X - 1450) < 8 && c.Caixa == 0);
        Conferir("as brincadeiras cabem na janela e não saltam (maior mudança " + pula.ToString("0.0") + ")", !corta && pula < 14);
    }
    [STAThread]
    static int Main(string[] args)
    {
        // Com um nome de arquivo, grava uma folha com as trocas de ação do passeio: dez quadros, um a cada 1/15 s, por linha.
        if (args.Length > 0)
        {
            var s = Desenho.Tela(0.85f);
            using (var f = new Bitmap(s.Width * 10, s.Height * 9)) using (var g = Graphics.FromImage(f))
            {
                g.Clear(Color.FromArgb(70, 90, 140)); var a = Acao.Sentado; int linha = -1, coluna = 10;
                Passeio((c1, i) =>
                {
                    if (c1.Acao != a && coluna >= 10 && linha < 8) { linha++; coluna = 0; }
                    a = c1.Acao;
                    if (coluna < 10 && i % 4 == 0) using (var b = Foto(c1, 0.85f)) g.DrawImageUnscaled(b, coluna++ * s.Width, linha * s.Height);
                });
                f.Save(args[0]);
            }
            // E uma folha com as roupas: cada linha uma roupa, cada coluna um momento do passeio, em ângulos diferentes.
            using (var f = new Bitmap(s.Width * 8, s.Height * Roupas.Length)) using (var g = Graphics.FromImage(f))
            {
                g.Clear(Color.FromArgb(70, 90, 140)); int coluna = 0; int[] quando = { 50, 95, 180, 185, 247, 320, 1190, 1250 };
                Passeio((c1, i) =>
                {
                    if (coluna > 7 || i != quando[coluna]) return;
                    double giro = c1.Giro; if (coluna == 2) c1.Giro = Math.PI / 2; if (coluna == 3) c1.Giro = -Math.PI / 2;
                    for (int k = 0; k < Roupas.Length; k++) { c1.Veste = Roupas[k]; if (coluna == 4) c1.Vesgo = 1; using (var b = Foto(c1, 0.85f)) g.DrawImageUnscaled(b, coluna * s.Width, k * s.Height); }
                    c1.Giro = giro; coluna++;
                });
                f.Save(args[0].Replace(".png", "-roupas.png"));
            }
            return 0;
        }
        bool corte = false; double salto = 0; double[] antes = null; var relogio = new System.Diagnostics.Stopwatch(); int fotos = 0;
        Passeio((c0, i) =>
        {
            if (antes != null) for (int j = 0; j < antes.Length; j++) salto = Math.Max(salto, Math.Abs(antes[j] - c0.P[j]));
            antes = (double[])c0.P.Clone();
            if (i % 12 != 0) return;
            // Cada pose, em oito ângulos, tem de caber na janela.
            double giro = c0.Giro;
            for (int k = 0; k < 8; k++) { c0.Veste = Roupas[(i / 12 + k) % Roupas.Length]; c0.Giro = k * Math.PI / 4; relogio.Start(); var b = Foto(c0, 0.85f); relogio.Stop(); fotos++; corte |= Cortado(b); b.Dispose(); }
            c0.Giro = giro;
        });
        Conferir("cabe na janela em todos os ângulos (" + fotos + " desenhos)", !corte);
        Conferir("a pose nunca salta (maior mudança por quadro " + salto.ToString("0.0") + ")", salto < 9);
        Conferir("é leve (" + (relogio.Elapsed.TotalMilliseconds / fotos).ToString("0.00") + " ms por desenho)", relogio.Elapsed.TotalMilliseconds / fotos < 3);
        Conferir("o mais detalhado também é leve (" + Custo("laranja").ToString("0.00") + " ms; o pretinho, " + Custo("preto").ToString("0.00") + " ms)", Custo("laranja") < 3);
        Brincadeiras();
        var c = new Cerebro(0, 500) { Calmo = true };
        var l = Rodar(c, 4, 1500, 300, false);
        Conferir("corre quando o mouse está longe", l.Contains(Acao.Correndo));
        Conferir("para sentado ao lado do mouse: " + (int)c.X + "," + (int)c.Y, c.Acao == Acao.Sentado && Math.Abs(c.X - 1450) < 8 && Math.Abs(c.Y - 338) < 8);
        Conferir("olha para o mouse", !c.Esquerda);
        Conferir("troca de ação sem tremer: " + string.Join(" ", l), l.Count <= 5);
        l = Rodar(c, 1, 1505, 305, false);
        Conferir("mexida pequena não tira ele do lugar", l.Count == 1);
        l = Rodar(c, 1, 1505, 305, true);
        Conferir("dá a patada no clique e volta a sentar", l.Contains(Acao.Patada) && c.Acao == Acao.Sentado);
        l = Rodar(c, 12, 1505, 305, false);
        Conferir("boceja e dorme parado", l.Contains(Acao.Bocejo) && c.Acao == Acao.Dormindo);
        l = Rodar(c, 5, 100, 900, false);
        Conferir("acorda, espreguiça e vai: " + string.Join(" ", l), l.Contains(Acao.Acordando) && c.Acao == Acao.Sentado && Math.Abs(c.X - 150) < 8);
        Conferir("vira para a esquerda", c.Esquerda);
        Rodar(c, 13, 100, 900, false); l = Rodar(c, 2, 100, 900, true);
        Conferir("clique acorda", l[0] == Acao.Dormindo && l.Contains(Acao.Acordando));
        // O mouse troca de lado: ele freia e vira, sem tranco, sem andar de ré e sem corridinha para o lado errado.
        double trancoMax = 0, re = 0; int viradas = 0, trocas = 0;
        foreach (var k in new[] { new[] { 400.0, 1.2 }, new[] { 150.0, .8 }, new[] { 70.0, .6 }, new[] { 250.0, .35 } })
        {
            var tl = new Cerebro(500, 500) { Calmo = true }; double vAnt = 0; int sinal = 0; trocas += (int)(20 / k[1]);
            for (int i = 0; i < 1600; i++)
            {
                double w = i / 80.0 / k[1] % 2, u = Math.Min(1, Math.Max(0, ((w < 1 ? w : 2 - w) - .35) / .3)), x0 = tl.X; tl.Passo(1 / 80.0, 500 + k[0] * (u * 2 - 1), 500, false, 1);
                double v = (tl.X - x0) * 80; trancoMax = Math.Max(trancoMax, Math.Abs(v - vAnt)); vAnt = v; if (v * Math.Cos(tl.Giro) < -60) re += 1 / 80.0;
                int sg = v > 40 ? 1 : v < -40 ? -1 : 0; if (sg != 0 && sg != sinal) { viradas++; sinal = sg; }
            }
        }
        Conferir("vira sem tranco quando o mouse troca de lado (" + (int)trancoMax + " px/s, de ré " + re.ToString("0.0") + " s, " + viradas + " viradas em " + trocas + " trocas)", trancoMax < 90 && re < .5 && viradas <= trocas + 6);
        // O mouse sobe ou desce reto, perto dele, com e sem a tremida da mão: o giro não pode ficar indo e voltando.
        int pior = 0;
        foreach (int sent in new[] { -1, 1 }) for (int dx = -60; dx <= 60; dx += 10) foreach (double vel in new[] { 60.0, 150, 300, 600, 1200 }) foreach (bool para in new[] { false, true }) foreach (double mao in new[] { 0.0, 2 })
        {
            var k = new Cerebro(500, 500) { Calmo = true }; double my = sent < 0 ? 470 : 430; for (int i = 0; i < 60; i++) k.Passo(1 / 60.0, 500 + dx, my, false, 1);
            var ida = new List<int>(); int sinal = 0;
            for (int i = 0; i < 240; i++)
            {
                if ((!para || i / 60.0 % .8 < .4) && Math.Abs(my - 450) < 900) my += sent * vel / 60;
                double g0 = k.Giro; k.Passo(1 / 60.0, 500 + dx + mao * Math.Sin(i * 1.7), my, false, 1); double di = Math.Atan2(Math.Sin(k.Giro - g0), Math.Cos(k.Giro - g0));
                if (Math.Abs(di) > .03) { int q = Math.Sign(di); if (sinal != 0 && q != sinal) ida.Add(i); sinal = q; }
            }
            foreach (int i in ida) pior = Math.Max(pior, ida.FindAll(j => j >= i && j < i + 30).Count);
        }
        Conferir("não treme com o mouse subindo ou descendo reto (no máximo " + pior + " mudanças de lado em meio segundo)", pior <= 2);
        var quieto = new Cerebro(500, 500) { Calmo = true }; bool andou = false; for (int i = 0; i < 800; i++) { quieto.Passo(1 / 80.0, 500 + 45 * Math.Sin(i / 40.0), 450, false, 1); andou |= quieto.X != 500; }
        Conferir("fica quieto com o mouse passando em cima", !andou);
        // Preso numa janela: com o mouse fora dela, ele para na beira de dentro.
        var pr = new Cerebro(5000, 5000) { Area = new RectangleF(100, 100, 800, 600) }; pr.Entrar(1);
        Conferir("ao aparecer, já nasce dentro da janela: " + (int)pr.X + "," + (int)pr.Y, pr.X == 845 && pr.Y == 684);
        bool fora = false; for (int i = 0; i < 900; i++) { pr.Passo(1 / 60.0, 500 + 2000 * Math.Cos(i / 50.0), 400 + 1500 * Math.Sin(i / 37.0), false, 1); fora |= pr.X < 154 || pr.X > 846 || pr.Y < 199 || pr.Y > 685; }
        Conferir("não sai da janela com o mouse fora dela", !fora);
        double vMax = 0; int vezes = 0; bool ja = false; for (int i = 0; i < 60 * 60; i++) { pr.Passo(1 / 60.0, 500, 400, false, 1); vMax = Math.Max(vMax, pr.Vesgo); bool v = pr.Vesgo > .5; if (v && !ja) vezes++; ja = v; }
        Conferir("fica vesgo de vez em quando (" + vezes + " vezes num minuto)", vMax > .95 && vezes >= 4 && vezes <= 12);
        // Mouse em círculo: não pode dar salto de posição.
        double maior = 0;
        for (int i = 0; i < 1200; i++) { double x = c.X, y = c.Y; c.Passo(1 / 60.0, 800 + 500 * Math.Cos(i / 40.0), 500 + 300 * Math.Sin(i / 40.0), false, 1); maior = Math.Max(maior, Math.Sqrt((c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y))); }
        Conferir("segue sem saltos (maior passo " + (int)maior + " px)", maior <= 26);
        Menu();
        Conferir("só avisa de versão maior", Versao.MaisNova("https://x/releases/tag/v1.10", "1.9") == "1.10" && Versao.MaisNova("https://x/releases/tag/v1.3", "1.3") == null && Versao.MaisNova("https://x/releases/tag/v1.2", "1.3") == null && Versao.MaisNova("https://x/releases", "1.3") == null && Versao.MaisNova("https://x/releases/tag/vabc", "1.3") == null && Versao.MaisNova(null, "1.3") == null);
        c = new Cerebro(500, 500) { Calmo = true, Avisar = 7 }; Rodar(c, 1, 550, 462, false); bool mostra = c.Aviso > .95; bool cabe = true;
        foreach (float k in new[] { .6f, .85f, 1.25f }) foreach (var v in Roupas) { c.Veste = v; using (var b = Foto(c, k)) cabe &= !Cortado(b); }
        Rodar(c, 1, 1500, 462, false); bool some = c.Aviso < .1; Rodar(c, 9, 1500, 462, false); Conferir("o balãozinho aparece sentado, some andando e acaba sozinho", mostra && cabe && some && c.Aviso < .05 && c.Avisar <= 0);
        Console.WriteLine(falhas == 0 ? "Tudo confere." : falhas + " falha(s).");
        return falhas;
    }
}
