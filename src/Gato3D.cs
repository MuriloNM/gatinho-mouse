// O pretinho em 3D: um esqueleto de poucas peças, desenhado na hora. É o mesmo de opcoes\gato3d.js: se um mudar, mude o outro.
// Eixos do gato: f para a frente, s para o lado, u para cima, com o chão em u = 0. Uns 88 de altura sentado.
// Mundo: X para a direita da tela, Y para quem olha, Z para cima. A câmera olha um pouco de cima.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// O que ele veste. Vazio é nada; a cor vale para o conjunto.
public class Veste
{
    public string Pescoco = "", Cabeca = "", Corpo = "", Cor = "vermelho", Gato = "preto";
    // cheia, sombra e detalhe
    public static readonly Dictionary<string, Color[]> Cores = new Dictionary<string, Color[]> {
        { "vermelho", Tons(0xe0433e, 0xa92a2d, 0xffd9a0) }, { "rosa", Tons(0xf583b0, 0xc9558a, 0xffffff) }, { "azul", Tons(0x3f7fe0, 0x2857a8, 0xffe08a) },
        { "amarelo", Tons(0xf6b73c, 0xc48519, 0xfff6dc) }, { "verde", Tons(0x3fae7c, 0x28805a, 0xffffff) }, { "roxo", Tons(0x9268dd, 0x6844ad, 0xffd6f2) } };
    static Color[] Tons(params int[] c) { return Array.ConvertAll(c, x => Color.FromArgb(255, Color.FromArgb(x))); }
}

// Um gatinho da turma. Marca: listra ou mancha. Longe: as patas do outro lado. Pe: a meia. Cor vazia: não tem.
public class Pelo
{
    public Color Cor, Longe, Marca, Dentro, Olho, Nariz, Pe, Focinho, Rabo, Orelha, Mascara, Traco = Color.FromArgb(28, 26, 32), Fecha = Color.FromArgb(28, 26, 32), Risco = Color.FromArgb(28, 26, 32);
    public bool Linha = true, Listras, Manchas, Tedio, Vesgo; public string Boca = "";
    static Color C(int x) { return Color.FromArgb(255, Color.FromArgb(x)); }
    public static readonly Dictionary<string, Pelo> Turma = new Dictionary<string, Pelo> {
        { "preto", new Pelo { Cor = C(0x111113), Longe = C(0x111113), Dentro = C(0x3a3a40), Olho = C(0xffcf5e), Fecha = C(0xffd166), Nariz = C(0x55555d), Risco = C(0x55555d), Traco = Color.White, Linha = false } },
        { "branco", new Pelo { Cor = C(0xfff7ef), Longe = C(0xf0dccf), Marca = C(0xf6a02d), Dentro = C(0xf0808b), Olho = C(0xfff8dc), Nariz = C(0xee6a75), Boca = "lingua", Manchas = true } },
        { "cinza", new Pelo { Cor = C(0xa599a3), Longe = C(0x8d818b), Marca = C(0x6c606a), Dentro = C(0x6c606a), Olho = C(0xfbf6dc), Nariz = C(0xd9777f), Listras = true, Tedio = true } },
        { "laranja", new Pelo { Cor = C(0xfa9f2a), Longe = C(0xe58a1a), Marca = C(0xd3660f), Dentro = C(0xee7f86), Olho = C(0xfff8dc), Nariz = C(0xee6a75), Pe = C(0xfdebd0), Focinho = C(0xfdebd0), Listras = true, Boca = "o" } },
        { "siames", new Pelo { Cor = C(0xfdeac8), Longe = C(0xecd3aa), Dentro = C(0xf08a80), Olho = C(0x9ddcf8), Nariz = C(0xee6a75), Pe = C(0x864d42), Rabo = C(0x864d42), Orelha = C(0x864d42), Vesgo = true, Mascara = C(0x864d42) } } };
}

public enum Acao { Sentado, Andando, Correndo, Patada, Bocejo, Dormindo, Acordando, Tocaia, Bote, Tonto, Caixa, Arrasto }

// O comportamento, sem janela: recebe o mouse e diz onde o gato está, para onde olha e em que pose.
public class Cerebro
{
    // Uma pose é uma lista de números. Misturar poses é misturar os números: por isso um movimento se liga no outro.
    // quadril f,u · peito f,u · cabeça a partir do peito f,u · quatro patas f,s,u · rabo: subida, curva, lado · abaixar a cabeça
    const int N = 23;
    static readonly double[]
        DePe = { -19,25, 13,26, 14,20, 15,7,0, 15,-7,0, -20,7,0, -20,-7,0, .9,.16,0, 0,0 },
        Senta = { -11,15, 3,32, 6,20, 10,6,0, 10,-6,0, 3,13,0, 3,-13,0, -.1,.24,.13, 0,0 },
        Deita = { -15,13, 10,12, 12,10, 25,8,0, 24,-8,0, -4,14,0, -6,-13,0, -.1,0,.33, .35,0 },
        Estica = { -17,29, 13,14, 13,11, 38,7,0, 38,-7,0, -20,8,0, -20,-8,0, 1.1,.14,0, -.25,0 },
        Agacha = { -17,25, 14,14, 14,12, 27,8,0, 23,-8,0, -13,10,0, -13,-10,0, .35,.08,0, -.15,0 },
        Voa = { -19,25, 15,29, 15,17, 37,7,24, 37,-7,27, -37,7,9, -37,-7,13, .3,.05,0, 0,0 },
        EmPe = { -6,28, 3,53, 7,18, 17,8,42, 17,-8,42, -3,9,0, -3,-9,0, -.95,.12,.05, .1,0 },
        Fazendo = { -13,14, 2,28, 7,19, 12,8,0, 12,-8,0, -1,13,0, -1,-13,0, 1.25,.09,0, 0,0 },
        Empurra = { -13,25, 16,32, 9,20, 42,6,23, 41,-6,18, -20,8,0, -20,-8,0, .75,.13,0, .12,0 },
        Puxa = { -19,14, 7,25, 3,21, 42,5,20, 41,-5,16, 2,11,0, 2,-11,0, -.05,.13,0, -.2,0 };

    public double X, Y, Vel;           // a posição dos pés, em pixels da tela
    public Acao Acao = Acao.Sentado;
    public double T;                   // tempo na ação atual
    public bool Esquerda { get { return Math.Cos(Giro) < 0; } }
    // O que o desenho usa
    public double Giro = .95, CabecaGiro, CabecaSobe, Olho = 1, Pupila = .4, Boca, Pata, Tempo, Vesgo, Amor, Zonzo, Pulo, Escala = 1;
    public bool Calmo;                 // não ataca: para os testes que precisam de um passeio sempre igual
    public RectangleF Area;            // se não é vazia, ele não sai deste pedaço da tela
    public readonly double[] P = (double[])Senta.Clone();
    public Veste Veste = new Veste();
    public double Fase { get { return fase; } }
    public double Deitado { get { return pesos[4]; } }
    // O mouse: a rapidez e o afago, para o carinho; quanto ele girou, para a tontura; e o ataque, uma vez por parada.
    double antX = double.NaN, antY, pontoX, pontoY, rumo = double.NaN, giros, rapidez, afago, espera = 4, deX, deY, ateX, ateY; bool amado, atacou;
    // Os tapas: quantos faltam, com que pata, se em pé, a altura e a duração de um. O laser: quanto falta da corrida e do descanso depois dela.
    int tapas, cliques; double dur = .46, clique = 9, laser, cansa; bool empe;
    public int Mao = 1; public double Alto = 1; public double EmPeso { get { return pesos[8]; } }
    public double Laser { get { return laser; } set { laser = value; } }
    // A caixinha: a etapa (0 vai, 1 cava, 2 faz, 3 cobre, 4 volta, 5 some), o tamanho dela, o lugar, o lado, o que ele fez, quanto está coberto e quanto falta para a próxima.
    public int Etapa, CaixaLado = 1; public double Caixa, CaixaX, Feito, Coberto, Boco; public bool Coco, Vai;
    // O arrasto: se ele está levando algo, se está puxando, onde o botão desceu, o rumo e a rapidez da seta, e quanto falta para trocar de lado.
    public bool Leva, Puxando; double descX, descY, rumoM = 1, mvx, mvy, dmx, dmy, amx = double.NaN, amy, troca; public double Troca { get { return troca; } set { troca = value; } }
    public RectangleF Tela;            // a tela onde ele está; vazia é sem limite. A caixinha tem de caber nela
    double origem, caixaMx, caixaMy, vontade;
    double vx, vy; bool freia;         // a velocidade tem direção: para inverter, ele freia, vira e arranca
    double giroV, fioX = double.NaN, fioY;   // a velocidade do giro; o ponto que ele segue
    public double Avisar, Aviso;       // o balãozinho de versão nova: quantos segundos faltam e o quanto ele aparece
    public double LadoRabo = 1; double ladoAlvo = 1; public bool RaboNaFrente;   // o lado do rabo, de -1 a 1; de costas, ele fica na frente do corpo
    int sentido;                       // para que lado ele está dando a meia-volta; 0 é nenhuma
    double parado, fase, pisca = 3, envesga = 3, lado = 1;
    readonly double[] pesos = { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, alvo = new double[12];      // sentado, de pé, andando, correndo, deitado, esticado, agachado, voando, em pé nas duas patas, na caixinha, empurrando, puxando
    readonly double[][] poses = { Senta, DePe, new double[N], new double[N], Deita, Estica, Agacha, Voa, EmPe, Fazendo, new double[N], new double[N] };
    readonly Random sorte = new Random();
    public double Sentar { get { return Math.Min(1, pesos[0] + pesos[4] + pesos[9]); } }

    public Cerebro(double x, double y) { X = x; Y = y; }
    static double Lim(double v, double a, double b) { return v < a ? a : v > b ? b : v; }
    public static double Suave(double x) { x = Lim(x, 0, 1); return x * x * (3 - 2 * x); }
    static double Volta(double a) { return Math.Atan2(Math.Sin(a), Math.Cos(a)); }
    static double Perto(double dt, double k) { return 1 - Math.Exp(-dt * k); }
    void Mudar(Acao a) { if (a == Acao) return; Acao = a; T = 0; }

    static readonly double[] FaseAnda = { .25, .75, 0, .5 }, FaseCorre = { .5, .6, 0, .1 };
    static void Passada(double[] p, double f, bool corre)
    {
        // Cada pata: no chão ela vai para trás; no ar ela volta para a frente.
        double S = corre ? 36 : 21, D = corre ? .4 : .62, alto = corre ? 11 : 7, a = 2 * Math.PI * f;
        Array.Copy(DePe, p, N);
        for (int i = 0; i < 4; i++)
        {
            double q = (f + (corre ? FaseCorre : FaseAnda)[i]) % 1; int k = 6 + i * 3;
            if (q < D) p[k] += S / 2 - S * q / D;
            else { double w = (q - D) / (1 - D); p[k] += -S / 2 + S * Suave(w); p[k + 2] = alto * Math.Sin(Math.PI * w); }
        }
        if (corre)
        {
            p[0] += 5 * Math.Cos(a); p[1] += 3 * Math.Sin(a) + 1; p[2] += 3 - 4 * Math.Cos(a); p[3] += -3 * Math.Sin(a) - 1; p[5] -= 3;
            p[18] = .25 + .15 * Math.Sin(a); p[19] = .05; p[21] = -.05;
        }
        else { p[1] += Math.Sin(2 * a); p[3] += Math.Sin(2 * a + 1.5); p[20] = .05 * Math.Sin(a); }
    }

    // Empurrar e puxar: o corpo fica na pose, e as patas de trás dão os passos de andar.
    void Esforco(double[] p, double[] b, double m) { for (int i = 0; i < N; i++) p[i] = b[i] + (i >= 12 && i < 18 || i == 1 || i == 3 ? (poses[2][i] - DePe[i]) * m : 0); }

    // O usuário segura o botão e arrasta algo: ele vai para trás da coisa e empurra. Se o rumo inverte, ele já está na frente dela, e puxa.
    // De tempos em tempos, ele dá a volta por conta própria. lado: para que lado dele está a seta.
    bool CabeAoLado(double mx, double l, double e) { double x = mx - l * 46 * e; var a = Area.IsEmpty ? Tela : Area; return a.IsEmpty || x > a.Left + 40 * e && x < a.Right - 40 * e; }
    double EsperaTroca() { return Calmo ? 1e9 : 2.5 + sorte.NextDouble() * 2; }
    void Arrastar(double dt, double mx, double my, bool segura, double e)
    {
        if (double.IsNaN(amx)) { amx = descX = mx; amy = descY = my; }
        dmx = mx - amx; dmy = my - amy; amx = mx; amy = my;
        if (!segura) { Leva = false; descX = mx; descY = my; mvx = mvy = 0; return; }
        double k = Perto(dt, 14), z = Math.Max(dt, .001); mvx += (dmx / z - mvx) * k; mvy += (dmy / z - mvy) * k;
        double ax = mx - descX, ay = my - descY;
        if (!Leva && ax * ax + ay * ay > 256 * e * e && (Acao == Acao.Sentado || Acao == Acao.Andando || Acao == Acao.Correndo || Acao == Acao.Patada || Acao == Acao.Bocejo || Acao == Acao.Tocaia))
        {
            Leva = true; rumoM = Math.Abs(ax) > 6 * e ? Math.Sign(ax) : lado; lado = rumoM; laser = cansa = 0; freia = Vai = false; troca = EsperaTroca();
        }
        if (!Leva) return;
        if (Math.Abs(mvx) > 40 * e) { rumoM = Math.Sign(mvx); if (Acao == Acao.Arrasto) troca -= dt; }
        if (CabeAoLado(mx, -lado, e) && (troca < 0 || !CabeAoLado(mx, lado, e))) { lado = -lado; troca = EsperaTroca(); if (Acao == Acao.Arrasto) Mudar(Acao.Andando); }
        Puxando = lado != rumoM;
    }

    void Prender(ref double x, ref double y, double e)
    {
        if (Area.IsEmpty) return;
        x = Math.Max(Area.Left + 55 * e, Math.Min(Area.Right - 55 * e, x)); y = Math.Max(Area.Top + 100 * e, Math.Min(Area.Bottom - 16 * e, y));
    }
    // Ao aparecer, ele já nasce dentro da área, e não vem correndo por cima de outra janela.
    public void Entrar(double e) { Prender(ref X, ref Y, e); }

    double Longe(double mx, double my) { return Math.Sqrt((mx - X) * (mx - X) + (my - Y) * (my - Y)); }
    void Mouse(double dt, double mx, double my, double e)
    {
        if (double.IsNaN(antX)) { antX = pontoX = mx; antY = pontoY = my; }
        rapidez += (Math.Sqrt((mx - antX) * (mx - antX) + (my - antY) * (my - antY)) / e / Math.Max(dt, .001) - rapidez) * Perto(dt, 10); antX = mx; antY = my;
        double px = mx - pontoX, py = my - pontoY;
        if (px * px + py * py > 144 * e * e)
        {
            // Ida e volta em linha reta não conta como giro.
            double an = Math.Atan2(py, px), di = double.IsNaN(rumo) ? 0 : Volta(an - rumo); giros = Math.Abs(di) < 2.2 ? giros + di : giros * .5; rumo = an; pontoX = mx; pontoY = my;
        }
        giros *= Longe(mx, my) < 320 * e ? Math.Exp(-dt * .35) : 0;
        if (Math.Abs(giros) > 14.5 && !Leva && Acao != Acao.Tonto && Acao != Acao.Dormindo && Acao != Acao.Acordando && Acao != Acao.Bote && Acao != Acao.Caixa) { Mudar(Acao.Tonto); giros = laser = cansa = 0; }
        bool afaga = (Acao == Acao.Sentado || Acao == Acao.Bocejo || Acao == Acao.Dormindo) && Math.Abs(mx - X) < 34 * e && my > Y - 95 * e && my < Y + 4 * e && rapidez > 15 && rapidez < 450;
        afago = Lim(afago + (afaga ? dt : -dt * .9), 0, 1.6); amado = afago > (amado ? .15 : .8);
        if (amado) { parado = 0; if (Acao == Acao.Bocejo) Mudar(Acao.Sentado); }
    }

    // Começa uma série de tapas. O primeiro é com a pata do lado de quem olha; a altura varia.
    void Bater(int n, bool emPe)
    {
        Acao = Acao.Patada; T = emPe ? -.16 : 0; tapas = n; empe = emPe; dur = n > 1 ? .19 : .46; Mao = Math.Cos(Giro) > 0 ? 1 : 0;
        Alto = n > 1 ? .3 : Calmo || sorte.NextDouble() < .5 ? 1 : .35;
    }

    // A caixinha de areia aparece do lado de lá do mouse. Se não cabe na tela, vai para o outro lado; se não cabe em nenhum, fica para depois.
    const double Distancia = 60;
    bool Cabe(double s, double e) { double x = X + s * Distancia * e; var a = Area.IsEmpty ? Tela : Area; return a.IsEmpty || x > a.Left + 56 * e && x < a.Right - 56 * e; }
    void ChamarCaixa(double mx, double my, double e)
    {
        Vai = false; double s = Cabe(-lado, e) ? -lado : lado; if (!Cabe(s, e)) return;
        Acao = Acao.Caixa; T = Caixa = Feito = Coberto = 0; Etapa = 0; CaixaLado = (int)s; CaixaX = X + s * Distancia * e; origem = X; caixaMx = mx; caixaMy = my; Coco = sorte.NextDouble() >= .5; vontade = 300;
    }
    void Passar(int n) { Etapa = n; T = 0; }
    bool Ir(double x, double s, double dt, double e) { vx = s * 85 * e; X += vx * dt; if ((X - x) * s < 0) return false; X = x; vx = 0; return true; }
    void UsarCaixa(double dt, double mx, double my, double e)
    {
        vx = vy = 0; Caixa = Lim(Caixa + (Etapa == 5 ? -dt / .22 : dt / .3), 0, 1);
        // O mouse foi embora: ele larga tudo e vai atrás.
        if (Etapa < 5 && Math.Sqrt((mx - caixaMx) * (mx - caixaMx) + (my - caixaMy) * (my - caixaMy)) > 90 * e && Longe(mx, my) > 260 * e) Passar(5);
        if (Etapa == 0) { if (T > .5 && Ir(CaixaX, CaixaLado, dt, e)) Passar(1); }
        else if (Etapa == 1) { if (T > 1.3) Passar(2); }
        else if (Etapa == 2) { Feito = Lim((T - .6) / 1.9, 0, 1); if (T > 3.3) Passar(3); }
        else if (Etapa == 3) { Coberto = Suave((T - .4) / 1.2); if (T > 1.8) Passar(4); }
        else if (Etapa == 4) { if (Ir(origem, -CaixaLado, dt, e)) Passar(5); }
        else if (Caixa <= 0) { Mudar(Acao.Sentado); parado = 0; espera = 99; }
        Vel = Math.Abs(vx);
    }

    // e é a escala do desenho em pixels; dt em segundos.
    public void Passo(double dt, double mx, double my, bool clicou, double e, bool segura = false)
    {
        Tempo += dt; T += dt; Escala = e; vontade -= dt;
        // Ele segue um ponto preso à seta por uma cordinha: a tremida da mão não passa para o corpo. A cabeça segue a seta de verdade.
        if (double.IsNaN(fioX)) { fioX = mx; fioY = my; }
        double tx = mx - fioX, ty = my - fioY, corda = Math.Sqrt(tx * tx + ty * ty); if (corda > 4 * e) { fioX += tx * (1 - 4 * e / corda); fioY += ty * (1 - 4 * e / corda); }
        Arrastar(dt, mx, my, segura, e);
        // Ele para ao lado do mouse, com a cabeça na altura da seta, sem cobrir o que está embaixo dela.
        bool mov = Acao == Acao.Andando || Acao == Acao.Correndo;
        // Se o mouse passa por cima dele, ele para primeiro. Só anda de novo se o mouse for para longe.
        // Com o mouse em cima, ele fica sentado e só a cabeça acompanha.
        bool sobre = !mov && Math.Abs(mx - X) < 60 * e && my > Y - 105 * e && my < Y + 25 * e;
        if (!Leva && Math.Abs(mx - X) > (sobre ? 40 : 14) * e) { double l = mx >= X ? 1 : -1; if (l != lado) { lado = l; freia = mov && !(laser > 0); } }
        // No laser, o alvo é a própria seta, na ponta das patas. Levando algo, as patas ficam na seta.
        bool luz = laser > 0 || Leva; double ax = Leva ? mx - lado * 46 * e : fioX - lado * (luz ? 34 : 50) * e, ay = Leva ? my + 20 * e : fioY + (luz ? 8 : 38) * e; Prender(ref ax, ref ay, e);
        double dx = ax - X, dy = ay - Y, d = Math.Sqrt(dx * dx + dy * dy);
        if (d > 44 * e && cansa <= 0 || !mov) freia = false;
        // O laser acaba sozinho. Aí ele freia, senta e descansa um pouco antes de voltar a seguir.
        if (luz && !Leva && (laser -= dt) <= 0) { laser = 0; cansa = 2; freia = mov; }
        if (Acao == Acao.Sentado) cansa = Math.Max(0, cansa - dt);
        bool caca = laser > 0, longe = cansa <= 0 && (caca ? d > (mov ? 12 : 26) * e : !sobre && d > (mov && !freia ? 2 : 44) * e) || mov && Vel > (caca ? 260 : 60) * e;
        Mouse(dt, mx, my, e);
        bool ocupado = Acao == Acao.Tonto || Acao == Acao.Tocaia || Acao == Acao.Bote || Acao == Acao.Caixa || Leva;
        // Cada clique é um tapinha. Do terceiro clique seguido em diante, ele fica em pé e bate com as duas patas.
        clique += dt; if (clicou) { cliques = clique < .7 ? cliques + 1 : 1; clique = 0; }
        if (clicou && !mov && !ocupado && Acao != Acao.Acordando)
        {
            parado = 0;
            if (Acao == Acao.Dormindo) Mudar(Acao.Acordando);
            else if (Acao == Acao.Patada) { tapas = Math.Min(8, tapas + 1); empe |= cliques > 2; }
            else { bool varios = cliques > 2 || !Calmo && sorte.NextDouble() < .25; Bater(varios ? cliques > 2 ? 2 : 5 : 1, varios); }
        }
        if (Leva) { parado = 0; atacou = false; if (Acao == Acao.Arrasto ? d <= 70 * e : d <= 14 * e) Mudar(Acao.Arrasto); else Mudar(Vel > (Acao == Acao.Correndo ? 230 : 280) * e ? Acao.Correndo : Acao.Andando); }
        else if (Acao == Acao.Arrasto) { Mudar(Acao.Sentado); parado = 0; }
        else if (Acao == Acao.Tonto) { if (T > 2.6) { Mudar(Acao.Sentado); parado = 0; } }
        else if (Acao == Acao.Tocaia)
        {
            // Ele recua um pouco, rebola e pula em cima do mouse. Se o mouse foge para longe, ele desiste e corre atrás.
            if (Longe(mx, my) > 420 * e) Mudar(Acao.Andando);
            else if (T > 1.3) { Mudar(Acao.Bote); atacou = true; lado = mx >= X ? 1 : -1; deX = X; deY = Y; ateX = mx - lado * 36 * e; ateY = my + 8 * e; Prender(ref ateX, ref ateY, e); }
            else if (T < .8) { X -= lado * 34 * e * dt; Prender(ref X, ref Y, e); }
        }
        else if (Acao == Acao.Bote)
        {
            double u = Lim(T / .38, 0, 1); X = deX + (ateX - deX) * u; Y = deY + (ateY - deY) * u;
            if (T > 1) { Mudar(Acao.Sentado); parado = 0; }
        }
        else if (Acao == Acao.Caixa) UsarCaixa(dt, mx, my, e);
        // Dormiu bastante: ele acorda com vontade de ir à caixinha. No máximo uma vez a cada 5 minutos.
        else if (Acao == Acao.Dormindo) { if (longe) Mudar(Acao.Acordando); else if (T > 25 && vontade <= 0 && !Calmo) { Mudar(Acao.Acordando); Vai = true; } }
        else if (Acao == Acao.Acordando) { if (T > .95) { Mudar(Acao.Sentado); parado = 0; } }
        else if (Vai && Acao == Acao.Sentado) { if (longe) Vai = false; else ChamarCaixa(mx, my, e); }
        // Duas marcas de velocidade, para não trocar de nome toda hora no limite.
        else if (longe) { if (!mov && !luz && !Calmo && sorte.NextDouble() < .2) laser = 2.5 + sorte.NextDouble() * 2; if (!mov) { atacou = false; espera = sorte.NextDouble() < .6 ? 3.5 + sorte.NextDouble() * 3 : 99; } Mudar(Vel > (Acao == Acao.Correndo ? 230 : 280) * e ? Acao.Correndo : Acao.Andando); parado = 0; }
        else if (mov && caca) Bater(2, false);     // pegou a luzinha: dois tapas rápidos no chão
        else if (Acao == Acao.Patada)
        {
            if (T > dur && tapas > 1) { tapas--; Mao = 1 - Mao; T = 0; dur = .19; }
            else if (T > dur + (empe ? .3 : .04)) Mudar(Acao.Sentado);
        }
        else if (Acao == Acao.Bocejo) { if (T > 1.7) Mudar(Acao.Dormindo); }
        else { Mudar(Acao.Sentado); parado += dt; if (parado > espera && !atacou && !Calmo && !luz) Mudar(Acao.Tocaia); else if (parado > 9) { Mudar(Acao.Bocejo); parado = 0; } }
        bool caixa = Acao == Acao.Caixa, cava = caixa && (Etapa == 1 || Etapa == 3), faz = caixa && Etapa == 2, passeia = caixa && (Etapa == 0 || Etapa == 4) && vx != 0;
        mov = Acao == Acao.Andando || Acao == Acao.Correndo; if (Acao != Acao.Patada) empe = false;

        // Para que lado o corpo aponta. Parado, ele fica de três quartos, virado para o lado do mouse.
        double alvoG = Giro;
        if (caixa) { bool dir = CaixaLado > 0 == Etapa < 3; double a = passeia ? .15 : .5; alvoG = dir ? a : Math.PI - a; }
        else if (Acao == Acao.Tocaia || Acao == Acao.Bote) alvoG = (lado > 0 ? .3 : Math.PI - .3) + (Acao == Acao.Tocaia && T > .5 ? .5 * Math.Sin(T * 22) : 0);
        else if (Acao == Acao.Arrasto) alvoG = lado > 0 ? .22 : Math.PI - .22;
        else if (Acao == Acao.Tonto) alvoG = Math.PI / 2 + .5 * Math.Sin(T * 5);
        else if (!mov) alvoG = lado > 0 ? .95 : Math.PI - .95; else if (d > 8 * e && !freia) alvoG = Math.Atan2(dy, dx);
        double vira = Volta(alvoG - Giro);
        // Meia-volta: pela frente, mostrando o rosto. O lado escolhido vale até o fim: escolher de novo a cada quadro fazia ele tremer com o mouse logo acima.
        if (Math.Abs(vira) < (sentido != 0 ? 2.1 : 2.4)) sentido = 0;
        else { int s = Math.Sign(vira); if (sentido == 0) sentido = Math.Sin(Giro + vira / 2) < 0 ? -s : s; if (s != sentido) vira += sentido * 2 * Math.PI; }
        // O giro ganha e perde velocidade aos poucos. Correndo muito, a curva é mais aberta.
        double maxW = mov ? Math.Min(luz ? 16 : 10, (luz ? 16000 : 6500) * e / Math.Max(Vel, 1)) : 10;
        giroV += (Lim(vira * (mov ? luz ? 18 : 12 : 8), -maxW, maxW) - giroV) * Perto(dt, luz || Acao == Acao.Tocaia ? 60 : 22); Giro = Volta(Giro + giroV * dt);

        // Freia antes de chegar: a velocidade cai com a distância que falta.
        double alvoV = mov && !freia ? luz ? Math.Min(1800 * e, Math.Sqrt(2 * 4200 * e * d) * .8 + 60 * e) : Math.Min(1300 * e, Math.Sqrt(2 * 1500 * e * d) * .8 + 12 * e) : 0;
        if (caixa) { }
        else if (mov)
        {
            // Ele anda para onde o corpo aponta: a troca de direção vira uma curva, mais devagar no meio dela. Bem perto do alvo, vai direto até ele.
            double reto = Math.Atan2(dy, dx), falta = Volta(reto - Giro), curva = Suave((d - 8 * e) / (40 * e)), rumoV = freia ? Giro : reto - falta * curva, quer = alvoV * Math.Max(.3, Math.Cos(falta * curva));
            double ex = quer * Math.Cos(rumoV) + (Leva ? mvx : 0) - vx, ey = quer * Math.Sin(rumoV) + (Leva ? mvy : 0) - vy, dif = Math.Sqrt(ex * ex + ey * ey), forca = (quer > Vel ? luz ? 4200 : 1700 : luz ? 9000 : 5000) * e * dt, parte = dif > forca ? forca / dif : 1;
            vx += ex * parte; vy += ey * parte; Vel = Math.Sqrt(vx * vx + vy * vy);
        }
        else if (Acao == Acao.Arrasto)
        {
            // Agarrado: ele anda junto com a seta, e a diferença que falta some aos poucos.
            double kd = Perto(dt, 12), kv = Perto(dt, 15), z = Math.Max(dt, .001), ix = dmx + (dx - dmx) * kd, iy = dmy + (dy - dmy) * kd;
            X += ix; Y += iy; vx += (ix / z - vx) * kv; vy += (iy / z - vy) * kv; Vel = Math.Sqrt(vx * vx + vy * vy);
        }
        else { double f = Acao == Acao.Tonto ? Math.Exp(-dt * 6) : 0; vx *= f; vy *= f; Vel = Math.Sqrt(vx * vx + vy * vy); }   // tonto, ele escorrega até parar
        if (caixa || Acao == Acao.Arrasto) { } else if (d > 0 && mov && Vel < 150 * e && Vel * dt >= d) { X += dx; Y += dy; } else { X += vx * dt; Y += vy * dt; }
        Prender(ref X, ref Y, e); Pulo = Acao == Acao.Bote ? Math.Sin(Math.PI * Lim(T / .38, 0, 1)) * 34 : 0;
        // Ele passa por cima da beira com um pulinho e fica no nível da areia.
        if (caixa) { double b = Math.Abs(X - CaixaX) / e; Pulo = b < 22 ? 5 : b < 60 ? 5 * (60 - b) / 38 + 12 * Math.Sin(Math.PI * (60 - b) / 38) : 0; mov = passeia; }

        // O peso de cada pose anda até o alvo. Correr e andar se misturam conforme a velocidade.
        double vr = Vel / e, r = Suave((vr - 170) / 200), m = Suave(vr / 45), soma = 0;
        // As patas só vão para a coisa quando ele já virou para ela.
        bool pega = Acao == Acao.Arrasto && Math.Abs(Volta(alvoG - Giro)) < .7; alvo[10] = pega && !Puxando ? 1 : 0; alvo[11] = pega && Puxando ? 1 : 0;
        alvo[1] = mov ? 1 - m : cava || Acao == Acao.Arrasto && !pega ? 1 : 0; alvo[2] = mov ? m * (1 - r) : 0; alvo[3] = mov ? m * r : 0;
        alvo[4] = Acao == Acao.Dormindo ? 1 : 0; alvo[5] = Acao == Acao.Acordando && T < .62 || Acao == Acao.Bote && T >= .38 ? 1 : 0;
        alvo[6] = Acao == Acao.Tocaia ? 1 : 0; alvo[7] = Acao == Acao.Bote && T < .38 ? 1 : 0; alvo[8] = empe ? 1 : 0; alvo[9] = faz ? 1 : 0;
        alvo[0] = mov || alvo[1] + alvo[9] + alvo[4] + alvo[5] + alvo[6] + alvo[7] + alvo[8] + alvo[10] + alvo[11] > 0 ? 0 : 1;
        double k = Perto(dt, Acao == Acao.Dormindo ? 5 : Acao == Acao.Bote ? 20 : 12);
        for (int i = 0; i < 12; i++) { pesos[i] += (alvo[i] - pesos[i]) * k; soma += pesos[i]; }
        // O passo acompanha o chão que ele anda.
        // Puxando, ele anda de ré.
        fase = (fase + (pega && Puxando ? -1 : 1) * dt * Math.Min(3.4, vr / (34 + 56 * r)) + 1) % 1;
        Passada(poses[2], fase, false); Passada(poses[3], fase, true); Esforco(poses[10], Empurra, m); Esforco(poses[11], Puxa, m);
        for (int j = 0; j < N; j++) { double v = 0; for (int i = 0; i < 12; i++) v += poses[i][j] * pesos[i]; P[j] = v / soma; }
        if (faz && T > .5 && T < 2.6) { double f = .45 * Math.Sin(T * 42); P[1] += f; }     // a força: só o quadril treme, o rosto fica parado

        // A cabeça segue o mouse, mesmo numa mexida pequena.
        double hx = mx - X, hz = Y - 48 * e - my, dorme = pesos[4] / soma, kc = Perto(dt, 11);
        double rumoC = Math.Atan2(80 * e, hx), sobe = Math.Atan2(hz, Math.Sqrt(hx * hx + 6400 * e * e)) * .75;
        // Na caixinha: cavando, ele olha para a areia; fazendo, fica parado, olhando para cima, com cara de bocó.
        if (cava) { rumoC = Giro; sobe = -.55; } else if (faz) { rumoC = Math.PI / 2; sobe = .32; } else if (passeia) { rumoC = Giro; sobe = 0; }
        Boco += ((faz && T > .4 ? 1 : 0) - Boco) * Perto(dt, 10);
        // Tonto, a cabeça roda. Com carinho, ela sobe.
        if (Acao == Acao.Tonto) { rumoC = Giro + .5 * Math.Cos(T * 7); sobe = .3 * Math.Sin(T * 7); }
        Amor += ((amado ? 1 : 0) - Amor) * Perto(dt, 6); Zonzo += ((Acao == Acao.Tonto ? 1 : 0) - Zonzo) * Perto(dt, 12); sobe += (.35 + .1 * Math.Sin(Tempo * 5)) * Amor;
        double rel = Volta(rumoC - Giro) * (1 - dorme) * (mov ? .45 : 1);
        CabecaGiro += (Lim(rel, -1.25, 1.25) - CabecaGiro) * kc; CabecaSobe += (sobe * (1 - dorme) - CabecaSobe) * kc;

        // O balãozinho só aparece com ele sentado. O tempo só conta enquanto o balãozinho está à vista.
        bool fala = Avisar > 0 && Acao == Acao.Sentado; if (fala) Avisar -= dt; Aviso += ((fala ? 1 : 0) - Aviso) * Perto(dt, 9);
        double boceja = Acao == Acao.Bocejo ? Suave(T / .45) * Suave((1.6 - T) / .4) : 0;
        Boca += (boceja - Boca) * Perto(dt, 16);
        if (cava) { double n = T / .17; Pata = T > .25 ? Math.Sin(Math.PI * (n % 1)) : 0; Mao = (int)n % 2; Alto = .22; }
        else Pata = Acao == Acao.Patada ? Math.Sin(Math.PI * Lim(T / dur, 0, 1)) : Pata * Math.Exp(-dt * 16);
        // O rabo troca de lado balançando, e só quando ele já virou de verdade. As duas marcas são para não piscar quando ele corre bem de lado.
        double cr = Math.Cos(Giro), sr = Math.Sin(Giro); if (Math.Abs(cr) > .2) ladoAlvo = Math.Sign(cr); LadoRabo += (ladoAlvo - LadoRabo) * Perto(dt, 7); RaboNaFrente = sr < -.3 || sr < -.1 && RaboNaFrente;
        pisca -= dt; if (pisca < -.13) pisca = 2.5 + sorte.NextDouble() * 4;
        // De vez em quando, o siamês fica vesgo por um segundo e meio. Os outros não usam este número.
        envesga -= dt; if (envesga < -1.5) envesga = 5 + sorte.NextDouble() * 6;
        Vesgo += ((envesga < 0 ? 1 : 0) - Vesgo) * Perto(dt, 9);
        bool fechado = Acao == Acao.Dormindo || Acao == Acao.Acordando && T < .6 || boceja > .5 || Amor > .5 || pisca < 0 && Zonzo < .5 && !faz;
        Olho += ((fechado ? 0 : pega && Puxando ? .72 : 1) - Olho) * Perto(dt, 22);
        double pup = faz ? .3 : Acao == Acao.Patada || Acao == Acao.Tocaia || Acao == Acao.Bote || luz || r > .5 && mov ? 1 : mov ? .6 : d < 60 * e && parado < .8 ? .55 : .22;
        Pupila += (pup - Pupila) * Perto(dt, 7);
    }
}

// O desenho: círculos ligados formam uma silhueta só. Branco por fora, preto por dentro, e o rosto por cima.
public static class Desenho
{
    const double Cam = .38; static readonly double CS = Math.Sin(Cam), CC = Math.Cos(Cam);
    // A janela, em unidades do gato, com os pés em (Meio, Chao). Todos os movimentos cabem nela, em qualquer ângulo.
    const float Meio = 112, Chao = 136, Baixo = 36;
    public static Size Tela(float e) { return new Size(2 * (int)Math.Ceiling(Meio * e), (int)Math.Ceiling((Chao + Baixo) * e)); }
    public static Point Pes(float e) { return new Point((int)Math.Ceiling(Meio * e), (int)Math.Round(Chao * e)); }

    static PointF Ver(double x, double y, double z) { return new PointF((float)x, (float)(y * CS - z * CC)); }
    static double Vis(double y, double z) { return y * CC + z * CS; }
    // Uma parte em três tamanhos: ela mesma, a borda de fora e o risco fino entre as partes. Preencher a parte maior custa menos do que contornar.
    // Só as pontas (orelhas, topete, saia) usam caneta.
    const double Fora = 1.8, Meio2 = .9;
    class Forma : IDisposable
    {
        public GraphicsPath Cheia = new GraphicsPath(FillMode.Winding), Borda = new GraphicsPath(FillMode.Winding), Risco, Pontas = new GraphicsPath(FillMode.Winding);
        public int Camada; public Color Cor;
        public Forma(bool linha) { if (linha) Risco = new GraphicsPath(FillMode.Winding); }
        public void Contorno(Graphics g, Brush b, Pen c) { g.FillPath(b, Borda); if (Pontas.PointCount > 0) g.DrawPath(c, Pontas); }
        public void Pintar(Graphics g, Color cor)
        {
            if (Risco != null) { if (Risco.PointCount > 0) g.FillPath(TintaRisco, Risco); if (Pontas.PointCount > 0) g.DrawPath(CanetaRisco, Pontas); }
            using (var b = new SolidBrush(cor)) g.FillPath(b, Cheia);
        }
        public void Dispose() { Cheia.Dispose(); Borda.Dispose(); Pontas.Dispose(); if (Risco != null) Risco.Dispose(); }
    }
    static readonly SolidBrush TintaRisco = new SolidBrush(Color.FromArgb(28, 26, 32));
    static readonly Pen CanetaRisco = new Pen(TintaRisco.Color, 1.8f) { LineJoin = LineJoin.Round };
    static void Circulo(GraphicsPath p, PointF a, double r) { float q = (float)r; p.AddEllipse(a.X - q, a.Y - q, 2 * q, 2 * q); }
    static void Bola(Forma p, PointF a, double r) { Circulo(p.Cheia, a, r); Circulo(p.Borda, a, r + Fora); if (p.Risco != null) Circulo(p.Risco, a, r + Meio2); }
    static void Ponta(Forma p, params PointF[] l) { Poli(p.Cheia, l); Poli(p.Pontas, l); }
    // Todo polígono vai na mesma volta dos círculos. Ao contrário, um apagaria o outro e abriria um furo.
    static void Poli(GraphicsPath p, params PointF[] l)
    {
        float ar = 0; for (int i = 0; i < l.Length; i++) { var w = l[(i + 1) % l.Length]; ar += l[i].X * w.Y - w.X * l[i].Y; }
        if (ar < 0) Array.Reverse(l); p.AddPolygon(l);
    }
    static PointF Na(PointF o, double r, double g) { return new PointF(o.X + (float)(r * Math.Cos(g)), o.Y + (float)(r * Math.Sin(g))); }
    static void Liga(Forma p, PointF a, double ra, PointF b, double rb)
    {
        Bola(p, b, rb); double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy); if (d <= Math.Abs(ra - rb) + .01) return;
        double t = Math.Atan2(dy, dx), k = Math.Acos((ra - rb) / d);
        Faixa(p.Cheia, a, ra, b, rb, t, k); Faixa(p.Borda, a, ra + Fora, b, rb + Fora, t, k); if (p.Risco != null) Faixa(p.Risco, a, ra + Meio2, b, rb + Meio2, t, k);
    }
    static void Faixa(GraphicsPath p, PointF a, double ra, PointF b, double rb, double t, double k) { Poli(p, Na(a, ra, t - k), Na(b, rb, t - k), Na(b, rb, t + k), Na(a, ra, t + k)); }
    static void Oval(Graphics g, Color c, double x, double y, double rx, double ry) { using (var b = new SolidBrush(c)) Oval(g, b, x, y, rx, ry); }
    static void Oval(Graphics g, Brush b, double x, double y, double rx, double ry) { g.FillEllipse(b, (float)(x - rx), (float)(y - ry), (float)(2 * rx), (float)(2 * ry)); }

    static readonly SolidBrush Pupila = new SolidBrush(Color.FromArgb(11, 11, 13)), Boca = new SolidBrush(Color.FromArgb(125, 39, 52)), Lingua = new SolidBrush(Color.FromArgb(240, 138, 155));
    static Pen Redonda(Color c, float w) { return new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }; }

    // Desenha com os pés em (x, y).
    public static void Gato(Graphics g, Cerebro c, float x, float y, float e)
    {
        var pelo = Pelo.Turma[c.Veste.Gato]; bool ln = pelo.Linha; var p = c.P; double cg = Math.Cos(c.Giro), sg = Math.Sin(c.Giro), senta = c.Sentar, resp = Math.Sin(c.Tempo * (c.Acao == Acao.Dormindo ? 1.7 : 2.6)) * .5;
        Func<double, double, double, PointF> T = (f, s, u) => Ver(f * cg - s * sg, f * sg + s * cg, u);
        using (Forma P = new Forma(ln), R = new Forma(ln), C = new Forma(ln))
        using (var pontas = new GraphicsPath(FillMode.Winding))
        {
            // Corpo
            PointF q = T(p[0], 0, p[1]), t = T(p[2], 0, p[3] + resp); double rq = 14.5 + resp * .6, rt = 12.5;
            Bola(P, q, rq); Liga(P, q, rq, t, rt);
            // Patas: ombro ou quadril, joelho, pé. As de trás do corpo são pintadas antes dele.
            var patas = new List<Membro>();
            for (int i = 0; i < 4; i++)
            {
                int k = 6 + i * 3, s = i % 2 == 1 ? -1 : 1; bool frente = i < 2; double f = p[k], ps = p[k + 1], u = p[k + 2] + 4.5;
                if (c.Pata > .01 && i == c.Mao) { double em = c.EmPeso; f += (20 + 8 * em) * c.Pata; u += (34 * c.Alto * (1 - em) + 12 * em) * c.Pata; ps += s * (17 * c.Alto * (1 - em) - 4 * em) * c.Pata; }
                double bf = frente ? p[2] : p[0], bu = (frente ? p[3] : p[1]) - 2, bs = s * (frente ? 5.5 : 6.5 + 2.5 * senta), df = f - bf, du = u - bu, dd = Math.Sqrt(df * df + du * du);
                double dobra = Math.Sqrt(Math.Max(0, 729 - dd * dd)) * .3 * (frente ? -1 : 1), v = dd > 0 ? dd : 1;
                PointF jo = T((bf + f) / 2 - du / v * dobra, (bs + ps) / 2, Math.Max(5, (bu + u) / 2 + df / v * dobra)), a = T(bf, bs, bu), b = T(f, ps, u);
                double ra = frente ? 7.5 : 9.5 + 2.5 * senta, rj = frente ? 6 : 7;
                var dedo = T(f + 3, ps, u); var w = new Membro { Frente = frente, Pata = new Forma(ln), Alto = new PointF((jo.X + b.X * 1.6f) / 2.6f, (jo.Y + b.Y * 1.6f) / 2.6f), Pe = b, Dedo = dedo, Ombro = new PointF(a.X, a.Y - 1), Junta = jo, Lado = i, Raio = ra + 1.2, Fundo = (bf - (p[0] + p[2]) / 2) * sg * .6 + bs * cg };
                Bola(w.Pata, a, ra); Liga(w.Pata, a, ra, jo, rj); Liga(w.Pata, jo, rj, b, 5); Liga(w.Pata, b, 5, dedo, 5); patas.Add(w);
            }
            patas.Sort((a, b) => a.Fundo.CompareTo(b.Fundo));
            var junta = new PointF[11];
            // Rabo: dez juntas, cada uma vira um pouco mais que a anterior
            {
                double f = p[0] - 11, s = 0, u = p[1] + 3, el = p[18], az = 0, on = Math.Sin(c.Tempo * 2.1), l = c.LadoRabo; var ant = T(f, s, u);
                Bola(R, ant, 5.4); junta[0] = ant;
                for (int i = 1; i <= 10; i++)
                {
                    az += p[20] * l + .05 * Math.Sin(c.Tempo * 2.1 - i * .5); el += p[19] + (i > 6 ? .07 * on : 0);
                    f -= Math.Cos(el) * Math.Cos(az) * 6.4; s += Math.Cos(el) * Math.Sin(az) * 6.4; u = Math.Max(4.6, u + Math.Sin(el) * 6.4);
                    var n = T(f, s, u); Liga(R, ant, 5.4 - (i - 1) * .1, n, 5.4 - i * .1); ant = n; junta[i] = n;
                }
            }
            // Cabeça: base própria (F à frente, S de lado, U para cima), que gira separada do corpo
            double hy = c.Giro + c.CabecaGiro, hp = c.CabecaSobe - p[21] + c.Boca * .35, ch = Math.Cos(hy), sh = Math.Sin(hy), cp = Math.Cos(hp), sp = Math.Sin(hp), hf = p[2] + p[4], hu = p[3] + p[5] + resp;
            double Fx = ch * cp, Fy = sh * cp, Fz = sp, Ux = -ch * sp, Uy = -sh * sp, Uz = cp;
            Func<double, double, double, PointF> D = (a, b, d) => Ver(a * Fx - b * sh + d * Ux, a * Fy + b * ch + d * Uy, a * Fz + d * Uz);
            var centro = T(hf, 0, hu);
            Func<double, double, double, PointF> H = (a, b, d) => { var w = D(a, b, d); return new PointF(centro.X + w.X, centro.Y + w.Y); };
            Liga(P, t, rt, H(-2, 0, -4), 11); Bola(C, H(0, 0, 1), 18.5); Bola(C, H(3, 6, -3), 14.5); Liga(C, H(3, 6, -3), 14.5, H(3, -6, -3), 14.5); Bola(C, H(14, 0, -7), 7);
            // As duas orelhas ficam quase na mesma altura, mesmo de lado. A perspectiva inteira deixava uma bem mais alta que a outra.
            Func<double, double, double, PointF> Or = (a, b, d) => { var w = H(a, b, d); w.Y -= (float)(.4 * b * ch * CS); return w; };
            for (int l = -1; l <= 1; l += 2)
            {
                // Orelha: quatro triângulos até a ponta, para aparecer de qualquer lado.
                PointF po = Or(-1, l * 15.5, 29.5), A = Or(1, l * 2, 16.5), B = Or(1, l * 18, 4), G = Or(-10, l * 10, 9), E = Or(9, l * 10, 11);
                Ponta(C, A, po, B); Ponta(C, G, po, E); Ponta(C, A, po, G); Ponta(C, B, po, G);
                Poli(pontas, A, po, B); Poli(pontas, G, po, E); Poli(pontas, A, po, G); Poli(pontas, B, po, G);
            }
            // Topetinho
            Ponta(C, H(2, -7, 16), H(-2, -3, 24), H(2, 0, 16)); Ponta(C, H(2, -2.5, 16), H(0, 1.5, 26), H(2, 4.5, 16)); Ponta(C, H(2, 1, 16), H(0, 5, 22.5), H(2, 8, 16));

            var pecas = Vestir(c, p, resp, T, H, (f, s, u) => Vis(f * sg + s * cg, u), (a, b, d) => Vis(a * Fy + b * ch + d * Uy, a * Fz + d * Uz), ln);

            Areia(g, c, x, y, e, pelo.Traco, false);
            var guarda = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; g.TranslateTransform(x, y - (float)c.Pulo * e); g.ScaleTransform(e, e);
            double vista = Vis(Fy, Fz); bool costas = Vis(sg, 0) < -.3;
            // Um disco preso na cabeça: a é o giro, b a altura, em radianos. faz desenha com o centro em 0,0.
            Action<double, double, double, Action> disco = (a, b, raio, faz) =>
            {
                double ca = Math.Cos(a), sa = Math.Sin(a), cb = Math.Cos(b), sb = Math.Sin(b), x0 = ca * cb, y0 = sa * cb;
                if (Vis(x0 * Fy + y0 * ch + sb * Uy, x0 * Fz + sb * Uz) < .08) return;
                var s = g.Save(); Preso(g, D(-sa, ca, 0), D(-ca * sb, -sa * sb, cb), H(raio * x0, raio * y0, raio * sb + 1)); faz(); g.Restore(s);
            };
            Action<GraphicsPath, Action> dentroDe = (q0, faz) => { var s = g.Save(); g.SetClip(q0, CombineMode.Intersect); faz(); g.Restore(s); };
            Action<Color, Action<GraphicsPath>> mancha = (w, faz) => { using (var q0 = new GraphicsPath(FillMode.Winding)) using (var b = new SolidBrush(w)) { faz(q0); g.FillPath(b, q0); } };

            Action pintaRabo = () =>
            {
                R.Pintar(g, pelo.Rabo.IsEmpty ? pelo.Cor : pelo.Rabo); if (pelo.Marca.IsEmpty) return;
                mancha(pelo.Marca, m => { for (int i = 0; i < 10; i++) if (pelo.Listras ? i % 3 == 1 || i == 9 : i > 7) Tubo(m, junta[i], 5.4 - i * .1, junta[i + 1], 5.3 - i * .1); });
            };
            Action<Membro, Color, Forma> pintaPata = (w, cor, manga) =>
            {
                w.Pata.Pintar(g, cor);
                if (!pelo.Pe.IsEmpty) mancha(pelo.Pe, m => { Tubo(m, w.Alto, 5.3, w.Pe, 5); Tubo(m, w.Pe, 5, w.Dedo, 5); });
                // Perto do ombro, a pata se junta ao corpo sem risco.
                if (ln && cor == pelo.Cor) dentroDe(P.Cheia, () => Oval(g, cor, w.Ombro.X, w.Ombro.Y, w.Raio, w.Raio));
                // As marcas da pata: listras em volta dela, ou uma mancha na coxa de um lado e no ombro do outro. Elas aparecem em qualquer pose.
                if (pelo.Listras || pelo.Manchas && (w.Lado == 1 || w.Lado == 2)) dentroDe(w.Pata.Cheia, () => mancha(pelo.Marca, m =>
                {
                    float ox = w.Ombro.X, oy = w.Ombro.Y + 1, qx = w.Junta.X - ox, qy = w.Junta.Y - oy; double n = Math.Max(.01, Math.Sqrt(qx * qx + qy * qy));
                    if (pelo.Manchas) { Circulo(m, new PointF(ox + qx / 3, oy + qy / 3), (w.Raio - 1.2) * .72); return; }
                    foreach (double z in Faixas)
                    {
                        double x0 = ox + qx * z, y0 = oy + qy * z, px = -qy / n * 14, py = qx / n * 14, gx = qx / n * 1.4, gy = qy / n * 1.4;
                        Poli(m, new PointF((float)(x0 + px - gx), (float)(y0 + py - gy)), new PointF((float)(x0 + px + gx), (float)(y0 + py + gy)), new PointF((float)(x0 - px + gx), (float)(y0 - py + gy)), new PointF((float)(x0 - px - gx), (float)(y0 - py - gy)));
                    }
                }));
                if (manga != null) dentroDe(manga.Cheia, () => Oval(g, manga.Cor, w.Ombro.X, w.Ombro.Y, w.Raio, w.Raio));
            };
            // Marcas do tronco: pontos na superfície, de cima para os lados. Só as que olham para quem vê.
            Action marcas = () => mancha(pelo.Marca, m =>
            {
                double xf = p[2], xu = p[3] + resp, df = p[0] - xf, du = p[1] - p[3], dd = Math.Sqrt(df * df + du * du), af = df / dd, au = du / dd;
                Action<double, double, double> lugar = (k, a, raio) =>
                {
                    double b = Math.Cos(a), n = Math.Sin(a), rr = 12.5 + 2 * k; if (Vis(-au * b * sg + n * cg, af * b) < 0) return;
                    Circulo(m, T(xf + df * k - au * b * rr, n * rr, xu + du * k + af * b * rr), raio);
                };
                // Uma faixa contínua: liga os pontos vizinhos que estão à vista.
                if (pelo.Listras) foreach (double k in Listras)
                {
                    PointF antes = PointF.Empty; double ra = 0;
                    for (int i = -8; i <= 8; i++)
                    {
                        double a = Math.PI + i * .24, b = Math.Cos(a), n = Math.Sin(a), rr = 12.5 + 2 * k, r1 = 2.4 - Math.Abs(i) * .16; if (Vis(-au * b * sg + n * cg, af * b) <= 0) { ra = 0; continue; }
                        var q1 = T(xf + df * k - au * b * rr, n * rr, xu + du * k + af * b * rr); if (ra > 0) Tubo(m, antes, ra, q1, r1); else Circulo(m, q1, r1); antes = q1; ra = r1;
                    }
                }
                if (pelo.Manchas) { lugar(.5, Math.PI - .5, 7); lugar(.95, Math.PI - 1.15, 4.6); lugar(.7, Math.PI + .8, 5.6); }
            });
            Action pintaCabeca = () =>
            {
                C.Pintar(g, pelo.Cor);
                // A parte de dentro da orelha fica presa na orelha, e a cabeça cobre a base dela. Sem isso, ela parece solta na testa.
                if (!pelo.Orelha.IsEmpty) using (var b = new SolidBrush(pelo.Orelha)) g.FillPath(b, pontas);
                if (vista > .05) dentroDe(pontas, () =>
                {
                    using (var b = new SolidBrush(Color.FromArgb((int)(255 * Cerebro.Suave(vista * 3)), pelo.Dentro)))
                        for (int l = -1; l <= 1; l += 2) g.FillPolygon(b, new[] { Or(5, l * 6, 16.5), Or(1, l * 14.6, 26), Or(5, l * 15.3, 10) });
                });
                var o = H(0, 0, 1); Oval(g, pelo.Cor, o.X, o.Y, 18.3, 18.3);
                if (!pelo.Mascara.IsEmpty || !pelo.Focinho.IsEmpty || pelo.Manchas || pelo.Listras) dentroDe(C.Cheia, () =>
                {
                    if (!pelo.Mascara.IsEmpty) disco(0, -.22, 18.6, () => Oval(g, pelo.Mascara, 0, 0, 12.5, 11.5));
                    if (!pelo.Focinho.IsEmpty) disco(0, -.55, 18.6, () => Oval(g, pelo.Focinho, 0, 0, 10, 7.5));
                    if (pelo.Manchas) disco(-.5, .16, 18.4, () => Oval(g, pelo.Marca, 0, 0, 9.6, 11));
                    if (pelo.Listras) for (int i = -1; i <= 1; i++) disco(i * .3, .95, 18.4, () => Oval(g, pelo.Marca, 0, 0, 1.5, 4));
                });
                // Olhos: vistos de lado, eles se achatam sozinhos.
                for (int k0 = -1; k0 <= 1; k0 += 2)
                {
                    int l = k0;
                    disco(l * .44, 0, 18.6, () =>
                    {
                        double ab = c.Olho; if (ab < .3) { using (var f = Redonda(pelo.Fecha, 1.7f)) g.DrawArc(f, -4.9f, -7.3f, 9.8f, 9.8f, 28.6f, 122.7f); return; }
                        if (ln) Oval(g, TintaRisco, 0, 0, 8.3, 8.8 * ab);
                        Oval(g, pelo.Olho, 0, 0, 7.3, 7.8 * ab); if (c.Zonzo > .5)
                        {
                            // Tonto: a pupila vira uma espiral que gira.
                            var esp = new PointF[26]; for (int k = 0; k < 26; k++) { double z = .4 + k * .24, an = k * .52 - c.Tempo * 9; esp[k] = new PointF((float)(Math.Cos(an) * z), (float)(Math.Sin(an) * z)); }
                            using (var f = Redonda(Pupila.Color, 1.5f)) g.DrawLines(f, esp); return;
                        }
                        double ve = pelo.Vesgo ? c.Vesgo : 0, desce = pelo.Tedio ? 2 : ve * 1.2, bc = c.Boco, px = -l * (.6 + 3.3 * ve), dy = 2.7 * bc;
                        Oval(g, Pupila, px, (-desce + dy) * ab, Math.Min((1.5 + 3.9 * c.Pupila) * (ln ? 1.12 : 1) + (ln ? .8 : 0), 7.4 - 3.9 * ve), Math.Min(4.6 + c.Pupila - ve, 7.6 - Math.Max(desce, Math.Abs(dy))) * ab);
                        Oval(g, Brushes.White, px + 1.2, (2.4 - desce * 1.6 + dy) * ab, 1.25, 1.25);
                        // Cara de tédio: a pálpebra cobre a metade de cima. Ela abre quando ele caça.
                        double alto = .8 + 5 * Math.Max(bc, Math.Min(1, c.Pupila * 1.6 - .6)), ry = 7.8 * ab;
                        if (pelo.Tedio && alto < ry)
                        {
                            double a0 = Math.Asin(alto / ry); var q0 = new PointF[13]; for (int i = 0; i < 13; i++) { double a = a0 + (Math.PI - 2 * a0) * i / 12; q0[i] = new PointF((float)(7.4 * Math.Cos(a)), (float)(ry * Math.Sin(a))); }
                            using (var b = new SolidBrush(pelo.Marca)) g.FillPolygon(b, q0); using (var f = Redonda(TintaRisco.Color, 1.1f)) g.DrawLine(f, q0[0], q0[12]);
                        }
                    });
                }
                if (vista < .15) return;
                var s = g.Save(); Preso(g, D(0, 1, 0), D(0, 0, 1), H(20, 0, -6.5)); Oval(g, pelo.Nariz, 0, 1.2, 1.7, 1.1); double bo = c.Boca;
                if (bo > .08)
                {
                    Oval(g, Boca, 0, -2 - 4 * bo, 4.6, 5.4 * bo); Oval(g, Lingua, 0, -2 - 6.2 * bo, 3.1, 2.7 * bo);
                    for (int l = -1; l <= 1; l += 2) g.FillPolygon(Brushes.White, new[] { new PointF(l * 1.2f, 0), new PointF(l * 3.4f, -.6f), new PointF(l * 2.3f, -3.2f) });
                }
                else if (pelo.Boca == "o" && c.Olho > .3) { Oval(g, pelo.Risco, 0, -3.4, 1.9, 2.5); Oval(g, Lingua, 0, -3.7, 1, 1.5); }
                else
                {
                    if (pelo.Boca == "lingua" && c.Olho > .3) { Oval(g, pelo.Risco, 0, -4.2, 2.5, 3.2); Oval(g, Lingua, 0, -4.1, 1.8, 2.6); }
                    using (var f = Redonda(pelo.Risco, .9f)) { g.DrawBezier(f, -3.4f, -1.6f, -2.2f, -3f, -1.1f, -2.8f, 0, -1.2f); g.DrawBezier(f, 0, -1.2f, 1.1f, -2.8f, 2.2f, -3f, 3.4f, -1.6f); }
                }
                g.Restore(s);
            };
            Action<int> veste = camada => { foreach (var z in pecas) if (z.Camada == camada) z.Pintar(g, z.Cor); };

            using (var tinta = new SolidBrush(pelo.Traco)) using (var caneta = new Pen(pelo.Traco, 3.6f) { LineJoin = LineJoin.Round })
            {
                foreach (var z in new[] { P, R, C }) z.Contorno(g, tinta, caneta);
                foreach (var z in patas) z.Pata.Contorno(g, tinta, caneta);
                foreach (var z in pecas) z.Contorno(g, tinta, caneta);
            }
            // Do mais longe para o mais perto. A cabeça fica por cima do corpo; só deitado ou esticado de costas ela fica atrás dele.
            bool atras = costas && p[3] + p[5] < 38;
            string saia = c.Veste.Corpo;
            if (atras) { veste(2); pintaCabeca(); } if (!c.RaboNaFrente) pintaRabo();
            veste(-1);
            foreach (var z in patas) if (z.Fundo < 0) pintaPata(z, pelo.Longe, null);
            P.Pintar(g, pelo.Cor); if (!pelo.Marca.IsEmpty) dentroDe(P.Cheia, marcas);
            foreach (var z in patas) if (z.Fundo >= 0 && !(z.Frente && saia != "")) pintaPata(z, pelo.Cor, null);
            if (atras && ln) { var o = H(0, 0, 1); Oval(g, pelo.Cor, o.X, o.Y, 17.7, 17.7); }   // tira o risco do pescoço de cima da cabeça
            veste(3); if (saia != "") foreach (var z in patas) if (z.Fundo >= 0 && z.Frente) pintaPata(z, pelo.Cor, saia == "vestido" ? pecas[0] : null);
            veste(0); if (!atras) { veste(2); pintaCabeca(); } veste(1); if (c.RaboNaFrente) pintaRabo(); Soltos(g, c, H(0, 0, 0)); Balao(g, c, H(0, 0, 0));
            foreach (var z in patas) z.Pata.Dispose(); foreach (var z in pecas) z.Dispose();
            g.Restore(guarda); Areia(g, c, x, y, e, pelo.Traco, true);
        }
    }
    // A caixinha: o fundo e a areia ficam atrás dele; a parede da frente e a areia que voa, na frente.
    static Color Cor(int x) { return Color.FromArgb(255, Color.FromArgb(x)); }
    static readonly Color CorAreia = Cor(0xecd9ab), CorAreia2 = Cor(0xd3b97f);
    static void Chapa(Graphics g, Color cor, params float[] v)
    {
        var q = new PointF[v.Length / 2]; for (int i = 0; i < q.Length; i++) q[i] = new PointF(v[2 * i], v[2 * i + 1]); using (var b = new SolidBrush(cor)) g.FillPolygon(b, q);
    }
    static void Areia(Graphics g, Cerebro c, float x, float y, float e, Color traco, bool frente)
    {
        if (c.Caixa <= 0) return;
        // A janela anda de pixel em pixel. O arredondamento aqui é o mesmo dela: assim, a caixinha não treme enquanto ele anda.
        float k = (float)(e * Cerebro.Suave(c.Caixa) * (1 + .1 * Math.Sin(Math.PI * c.Caixa))); if (k < .01) return;
        var guarda = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; g.TranslateTransform(x + (float)((c.CaixaX - Math.Round(c.X)) * e / c.Escala), y); g.ScaleTransform(k, k);
        double ox = -c.CaixaLado * 32, n = c.Feito, co = c.Coberto;
        if (!frente)
        {
            using (var f = new Pen(traco, 3.6f) { LineJoin = LineJoin.Round }) g.DrawPolygon(f, new[] { new PointF(-43, -21), new PointF(43, -21), new PointF(45, -3), new PointF(39, 8), new PointF(-39, 8), new PointF(-45, -3) });
            Chapa(g, Cor(0x2f78b7), -43, -21, 43, -21, 45, -3, 39, 8, -39, 8, -45, -3); Chapa(g, CorAreia, -40, -15.5f, 40, -15.5f, 42, 0, -42, 0);
            for (int i = 0; i < 14; i++) Oval(g, CorAreia2, -36 + i * 5.6, -12.5 + i * 7 % 9, 1, .7);
            if (!c.Coco) { if (n > 0) Oval(g, Cor(0xe8c22e), ox, -7.5, 9.5 * Math.Sqrt(n), 4 * Math.Sqrt(n)); }
            else for (int i = 0; i < 3; i++)
            {
                // Três bolinhas, uma de cada vez. Cada uma cai e fica empilhada.
                double q = Math.Min(1, (n - i * .32) / .14); if (q <= 0) continue; double wx = ox + (i == 0 ? -3.6 : i == 1 ? 3.2 : -.2), by = -22 + ((i == 0 ? -7.6 : i == 1 ? -7.2 : -12) + 22) * q * q;
                Oval(g, Cor(0x4a2b18), wx, by, 5, 4.2); Oval(g, Cor(0x80502f), wx, by, 3.9, 3.1); Oval(g, Cor(0xb98556), wx - 1.2, by - 1.2, 1.1, .7);
            }
            if (co > 0) { Oval(g, CorAreia2, ox, -8.5, 12.5 * co, 7.2 * co); Oval(g, CorAreia, ox, -9.3, 11.5 * co, 6.4 * co); }
        }
        else
        {
            Chapa(g, Cor(0x5aa9e6), -44.5f, -3, 44.5f, -3, 38.5f, 7.5f, -38.5f, 7.5f); using (var f = Redonda(Cor(0xa9d6f7), 2)) g.DrawLine(f, -43.5f, -2.6f, 43.5f, -2.6f);
            // A areia que voa quando ele cava e quando cobre.
            if (c.Acao == Acao.Caixa && (c.Etapa == 1 || c.Etapa == 3) && c.T > .3) for (int i = 0; i < 7; i++)
            {
                double f = (c.T * 2.3 + i / 7.0) % 1, s = c.Etapa == 1 ? -c.CaixaLado : c.CaixaLado, gx = s * (24 + (i % 3 * 5 + 5) * f), gy = -8 - (22 + i % 4 * 5) * 4 * f * (1 - f);
                Oval(g, TintaRisco, gx, gy, 2.2, 2); Oval(g, CorAreia, gx, gy, 1.5, 1.3);
            }
        }
        g.Restore(guarda);
    }
    // Corações do carinho e estrelas da tontura, em volta da cabeça.
    static void Soltos(Graphics g, Cerebro c, PointF t)
    {
        if (c.Amor > .05) for (int i = 0; i < 3; i++)
        {
            double f = (c.Tempo * .55 + i / 3.0) % 1; float x = t.X + (i - 1) * 14 + (float)Math.Sin(f * 6) * 3, y = t.Y - 22 - (float)f * 22, z = 3 + 2 * (float)f;
            using (var p = new GraphicsPath()) { p.AddBezier(x, y + z, x - 2 * z, y - z * .4f, x - z * .9f, y - z * 1.7f, x, y - z * .5f); p.AddBezier(x, y - z * .5f, x + z * .9f, y - z * 1.7f, x + 2 * z, y - z * .4f, x, y + z); p.CloseFigure(); Solto(g, p, Color.FromArgb(255, 111, 145), c.Amor * Math.Sin(Math.PI * f)); }
        }
        if (c.Zonzo > .05) for (int i = 0; i < 3; i++)
        {
            double an = c.Tempo * 5 + i * 2 * Math.PI / 3, x = t.X + Math.Cos(an) * 21, y = t.Y - 25 + Math.Sin(an) * 6; var q = new PointF[10];
            for (int k = 0; k < 10; k++) { double b = k * Math.PI / 5 - Math.PI / 2, z = k % 2 == 1 ? 2.1 : 4.8; q[k] = new PointF((float)(x + Math.Cos(b) * z), (float)(y + Math.Sin(b) * z)); }
            using (var p = new GraphicsPath()) { p.AddPolygon(q); Solto(g, p, Color.FromArgb(255, 212, 77), c.Zonzo); }
        }
    }
    static void Balao(Graphics g, Cerebro c, PointF t)
    {
        if (c.Aviso < .03) return; int a = (int)(255 * Math.Min(1, c.Aviso)); float k = (float)(.7 + .3 * c.Aviso); var guarda = g.Save(); g.TranslateTransform(t.X, t.Y - 32); g.ScaleTransform(k, k);
        using (var p = new GraphicsPath()) using (var letra = new GraphicsPath()) using (var f = new FontFamily("Segoe UI"))
        {
            p.AddArc(-32, -21, 17, 17, 90, 180); p.AddArc(15, -21, 17, 17, 270, 180); p.AddLine(4, -4, 0, 1); p.AddLine(0, 1, -4, -4); p.CloseFigure();
            using (var l = new Pen(Color.FromArgb(a, TintaRisco.Color), 2.4f) { LineJoin = LineJoin.Round }) g.DrawPath(l, p); using (var b = new SolidBrush(Color.FromArgb(a, Color.White))) g.FillPath(b, p);
            letra.AddString("versão nova", f, (int)FontStyle.Bold, 9.5f, PointF.Empty, StringFormat.GenericTypographic); var r = letra.GetBounds();
            g.TranslateTransform(-r.X - r.Width / 2, -12.5f - r.Y - r.Height / 2); using (var b = new SolidBrush(Color.FromArgb(a, 31, 111, 196))) g.FillPath(b, letra);
        }
        g.Restore(guarda);
    }
    static void Solto(Graphics g, GraphicsPath p, Color cor, double alfa)
    {
        int a = (int)(255 * Math.Max(0, Math.Min(1, alfa)));
        using (var f = new Pen(Color.FromArgb(a, TintaRisco.Color), 2) { LineJoin = LineJoin.Round }) g.DrawPath(f, p); using (var b = new SolidBrush(Color.FromArgb(a, cor))) g.FillPath(b, p);
    }
    class Membro { public bool Frente; public Forma Pata; public PointF Alto, Pe, Dedo, Ombro, Junta; public int Lado; public double Raio, Fundo; }
    static readonly double[] Listras = { .22, .55, .9 }, Faixas = { .5, .95 };
    static void Tubo(GraphicsPath m, PointF a, double ra, PointF b, double rb)
    {
        Circulo(m, a, ra); Circulo(m, b, rb); double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy); if (d > Math.Abs(ra - rb) + .01) Faixa(m, a, ra, b, rb, Math.Atan2(dy, dx), Math.Acos((ra - rb) / d));
    }

    // Casco: o contorno que abraça todos os pontos.
    static PointF[] Casco(List<PointF> l)
    {
        l.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y)); var tudo = new List<PointF>();
        for (int v = 0; v < 2; v++)
        {
            var h = new List<PointF>();
            foreach (var q in l) { while (h.Count > 1 && Cruz(h[h.Count - 2], h[h.Count - 1], q) <= 0) h.RemoveAt(h.Count - 1); h.Add(q); }
            h.RemoveAt(h.Count - 1); tudo.AddRange(h); l.Reverse();
        }
        return tudo.ToArray();
    }
    static float Cruz(PointF a, PointF b, PointF q) { return (b.X - a.X) * (q.Y - a.Y) - (b.Y - a.Y) * (q.X - a.X); }

    // Os adereços, presos aos ossos. Camadas: -1 atrás do corpo, 3 sobre o corpo e sob as patas da frente, 0 sobre o corpo, 2 atrás da cabeça, 1 sobre a cabeça. T e H dão o ponto na tela a partir do corpo e da cabeça; V e VC dizem quanto uma direção do corpo e da cabeça aponta para quem olha.
    static List<Forma> Vestir(Cerebro c, double[] p, double resp, Func<double, double, double, PointF> T, Func<double, double, double, PointF> H, Func<double, double, double, double> V, Func<double, double, double, double> VC, bool linha)
    {
        var l = new List<Forma>(); var v = c.Veste; var cor = Veste.Cores[v.Cor];
        Func<int, int, Forma> nova = (camada, tom) => { var f = new Forma(linha) { Camada = camada, Cor = cor[tom] }; l.Add(f); return f; };
        double vento = Math.Min(1, c.Vel / Math.Max(.1, c.Escala) / 420), bal = Math.Sin(c.Tempo * 3) * .6 + Math.Sin(c.Fase * 4 * Math.PI) * 1.5 * Math.Min(1, vento * 3), xf = p[2], xu = p[3] + resp;
        if (v.Corpo != "")
        {
            // Saia: um cone entre dois anéis em volta do tronco, com babado na barra.
            double df = p[0] - p[2], du = p[1] - p[3], dd = Math.Sqrt(df * df + du * du), af = df / dd, au = du / dd;
            Func<double, double, int, List<PointF>> anel = (k, raio, n) =>
            {
                var q = new List<PointF>();
                for (int i = 0; i < n; i++) { double a = i * 2 * Math.PI / n, b = Math.Cos(a) * raio; q.Add(T(xf + df * k - au * b, Math.Sin(a) * raio, Math.Max(2, xu + du * k + af * b))); }
                return q;
            };
            var cinto = anel(.52, 13.6, 16); double k1 = 1 + (5 + 3 * c.Sentar) / dd, r1 = 17 + 7 * c.Sentar; var barra = anel(k1, r1 + bal * .4, 14);
            // A saia fica no quadril, atrás das patas da frente. O corpete do vestido vira manga no ombro.
            if (v.Corpo == "vestido") { var f = nova(3, 0); var a = T(xf + 1, 0, xu + 1); Bola(f, a, 13.6); Liga(f, a, 13.6, T(xf + df * .6, 0, xu + du * .6), 14); }
            var babado = nova(3, 1); foreach (var q in barra) Bola(babado, q, 4.2);
            var todos = new List<PointF>(cinto); todos.AddRange(barra); Ponta(nova(3, 0), Casco(todos));
            // Uma conta aparece quando o pedaço da saia embaixo dela olha para quem vê. De costas, a própria saia esconde a cintura.
            var conta = nova(3, 2); double eixo = V(af, 0, au) * (r1 - 13.6) / (dd * (k1 - .52));
            for (int i = 0; i < 16; i++) { double a = i * Math.PI / 8; if (V(-au * Math.Cos(a), Math.Sin(a), af * Math.Cos(a)) > eixo + .02) Bola(conta, cinto[i], 1.7); }
        }
        if (v.Pescoco != "")
        {
            // O pescoço: eixo do peito para a cabeça. O nó fica na frente dele.
            bool grosso = v.Pescoco == "cachecol"; double nf = p[4], nu = p[5], nd = Math.Sqrt(nf * nf + nu * nu), af = nf / nd, au = nu / nd, sobe = grosso ? .06 : .2, kf = xf + nf * sobe, ku = xu + nu * sobe, w = grosso ? 5.4 : 1.5;
            var volta = nova(0, 0); PointF ant = PointF.Empty; bool antes = false;
            for (int i = 0; i <= 20; i++)
            {
                double a = i * Math.PI / 10, b = Math.Cos(a), m = Math.Sin(a); var q = T(kf + au * b * 12.6, m * 12.6, ku - af * b * 12.6); bool ve = V(au * b, m, -af * b) > -.25;
                if (ve && antes) { Bola(volta, ant, w); Liga(volta, ant, w, q, w); }
                ant = q; antes = ve;
            }
            double frente = V(1, 0, 0);
            if (grosso)
            {
                // O nó fica preso na frente do pescoço e vira junto com o corpo. As duas pontas caem no peito.
                // Correndo, cada ponta voa para trás pelo seu lado: assim, sempre há uma à vista.
                double sopra = Math.Min(1, vento * 1.7); Func<double, double, double> mix = (a, b) => a + (b - a) * sopra;
                for (int s = -1; s <= 1; s += 2)
                {
                    int n = s > 0 ? 4 : 3, cam = V(1 - sopra, s * (.25 + .75 * sopra), 0) > 0 ? 0 : -1; var pt = new PointF[n + 1];
                    for (int i = 0; i <= n; i++) pt[i] = T(kf + mix(12.8 + i * .4, 10 - 7.5 * i) - (i > 1 ? bal * .3 : 0), s * mix(1.5 + 1.9 * i, Math.Min(13.5, 5 + 6 * i)) + (i > 1 ? bal * .3 : 0), Math.Max(4, ku - 4 - mix(5.2 * i, .9 * i - sopra * bal * .4 * i)));
                    var cai = nova(cam, 0); for (int i = 0; i < n; i++) { Bola(cai, pt[i], 3.6); Liga(cai, pt[i], 3.6, pt[i + 1], 4); }
                    var fim = nova(cam, 2); Bola(fim, pt[n], 4); Liga(fim, pt[n], 4, new PointF((pt[n].X + pt[n - 1].X) / 2, (pt[n].Y + pt[n - 1].Y) / 2), 3.9);
                }
                Bola(nova(frente > -.12 ? 0 : -1, 1), T(kf + 12.8, 0, ku - 4), 4.9);
            }
            else
            {
                // De perfil, a peça sai para a frente do peito. Deitado, ela encolhe até sumir embaixo dele.
                double k = 1 - Cerebro.Suave((c.Deitado - .1) / .5), of = xf + 11.5 + 5.5 * (1 - Math.Min(1, Math.Abs(frente) * 1.6)), ou = xu - 5; int camada = frente > -.12 ? 0 : -1;
                if (k > .03)
                {
                    var no = T(of, 0, ou);
                    if (v.Pescoco == "borboleta") { for (int s = -1; s <= 1; s += 2) Liga(nova(V(1, s * .6, 0) > 0 ? 0 : -1, 0), no, 1.6 * k, T(of - 1, s * 8.5 * k, ou + bal * .3), 4.8 * k); Bola(nova(camada, 1), no, 2.7 * k); }
                    else
                    {
                        var f = nova(camada, 0); var m = T(of + (1.5 - vento * 6) * k, bal * .4, ou - (11 - vento * 4) * k); Liga(f, no, 1.9 * k, m, 3.9 * k);
                        Liga(f, m, 3.9 * k, T(of + (1 - vento * 10) * k, bal * .8, Math.Max(3, ou - (16 - vento * 6) * k)), .8 * k); Bola(nova(camada, 1), no, 3 * k);
                    }
                }
            }
        }
        if (v.Cabeca != "")
        {
            // Lacinho: preso ao lado da orelha. Cada pedaço passa para trás da cabeça na sua vez, quando chega na beira dela.
            PointF no = H(5, 9.5, 19); Func<double, double, double, int> cam = (a, b, d) => VC(a, b, d) > 0 ? 1 : 2;
            Liga(nova(cam(9.5, 2.5, 23), 0), no, 1.4, H(9.5, 2.5, 23), 4.7); Liga(nova(cam(0, 17, 16.5), 0), no, 1.4, H(0, 17, 16.5), 4.7); Bola(nova(cam(5, 9.5, 19), 1), no, 2.8);
        }
        return l;
    }

    // Prende o papel do desenho a um plano da cabeça.
    static void Preso(Graphics g, PointF i, PointF j, PointF o) { using (var m = new Matrix(i.X, i.Y, j.X, j.Y, o.X, o.Y)) g.MultiplyTransform(m); }
}
