using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class Micio : Form {
    enum Phase { Home, Sleep, Go, Early, Score }
    Phase phase;
    readonly Timer timer = new Timer();
    readonly Random random = new Random();
    readonly Stopwatch watch = new Stopwatch();
    int best = int.MaxValue, score;
    bool held;
    static readonly Color Ink = Color.FromArgb(36,29,66);
    static readonly Color Mint = Color.FromArgb(119,249,199);

    public Micio() {
        Text = "Micio Lampo";
        ClientSize = new Size(520,510);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        timer.Tick += Wake;
        MouseDown += (s,e) => { if(e.Button == MouseButtons.Left) Hit(); };
        KeyDown += (s,e) => { if(e.KeyCode == Keys.Space && !held) { held=true; Hit(); } };
        KeyUp += (s,e) => { if(e.KeyCode == Keys.Space) held=false; };
        Deactivate += (s,e) => {
            held=false;
            if(phase==Phase.Sleep || phase==Phase.Go) {
                timer.Stop(); phase=Phase.Home; Invalidate();
            }
        };
        FormClosed += (s,e) => timer.Dispose();
    }

    void Wake(object sender, EventArgs e) {
        timer.Stop();
        if(phase!=Phase.Sleep) return;
        phase=Phase.Go;
        Refresh();
        watch.Restart();
    }

    void Hit() {
        if(phase==Phase.Sleep) {
            timer.Stop();
            phase=Phase.Early;
        } else if(phase==Phase.Go) {
            score=(int)watch.ElapsedMilliseconds;
            best=Math.Min(best,score);
            phase=Phase.Score;
        } else {
            phase=Phase.Sleep;
            timer.Interval=random.Next(1400,4501);
            timer.Start();
        }
        Refresh();
    }

    static void LabelAt(Graphics g,string value,int y,int size,Brush brush) {
        using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var format=new StringFormat { Alignment=StringAlignment.Center })
            g.DrawString(value,f,brush,260,y,format);
    }

    protected override void OnPaint(PaintEventArgs e) {
        Graphics g=e.Graphics;
        g.ScaleTransform(ClientSize.Width/520f,ClientSize.Height/510f);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        bool go=phase==Phase.Go, asleep=phase==Phase.Sleep;
        g.Clear(go ? Mint : Ink);
        using(var dark=new SolidBrush(Ink))
        using(var accent=new SolidBrush(Mint))
        using(var line=new Pen(Ink,6) { StartCap=LineCap.Round, EndCap=LineCap.Round }) {
            Brush fg=go ? dark : Brushes.White;
            LabelAt(g,"M I C I O   L A M P O",24,18,go ? dark : accent);
            LabelAt(g,best==int.MaxValue ? "Record   —" : "Record   "+best+" ms",56,15,fg);
            Brush fur=Brushes.SandyBrown;
            for(int i=-1;i<=1;i+=2) {
                int x=260+i*76;
                g.FillPolygon(fur,new[]{new Point(x+i*18,106),new Point(x-i*52,163),new Point(x+i*23,200)});
                g.FillPolygon(Brushes.LightPink,new[]{new Point(x+i*10,129),new Point(x-i*23,161),new Point(x+i*14,183)});
            }
            g.FillEllipse(fur,151,140,218,162);
            for(int i=-1;i<=1;i+=2) {
                int x=260+i*46;
                if(asleep) g.DrawArc(line,x-17,186,34,25,10,160);
                else {
                    int r=go?30:19;
                    g.FillEllipse(dark,x-r,206-r,2*r,2*r);
                    g.FillEllipse(Brushes.White,x-10,194,10,10);
                }
                g.FillEllipse(Brushes.LightPink,244+i*70,235,32,14);
                g.FillEllipse(Brushes.PapayaWhip,232+i*21,224,56,48);
                g.DrawArc(line,249+i*11,236,22,18,0,180);
                for(int j=0;j<2;j++) g.DrawLine(line,260+i*93,236+j*14,260+i*130,229+j*30);
            }
            g.FillEllipse(dark,251,232,18,12);
            string title=asleep?"Zzz…":go?"ORA!":phase==Phase.Early?"Troppo presto!":phase==Phase.Score?score+" ms":"Riflessi da gatto?";
            string hint=asleep?"Aspetta che apra gli occhi…":go?"Clicca o premi Spazio!":phase==Phase.Early?"Hai svegliato il micio.":phase==Phase.Score?(score<250?"Più veloce di un laser!":score<400?"Bel colpo, felino!":"Pausa croccantini?"):"Quando apre gli occhi, scatta!";
            LabelAt(g,title,315,39,fg);
            LabelAt(g,hint,372,19,fg);
            if(!go && !asleep) {
                g.FillRectangle(accent,83,425,354,55);
                LabelAt(g,(phase==Phase.Home?"Inizia":"Riprova")+"   ·   Clic o Spazio",439,19,dark);
            }
        }
    }

    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        using(var game=new Micio()) {
            if(args.Length==1 && args[0]=="--test") {
                game.Hit(); game.Hit();
                if(game.phase!=Phase.Early || game.timer.Enabled) throw new Exception();
                game.Hit(); game.Wake(null,EventArgs.Empty);
                System.Threading.Thread.Sleep(35);
                game.Hit();
                if(game.phase!=Phase.Score || game.best<25 || game.best!=game.score) throw new Exception();
                using(var b=new Bitmap(game.Width,game.Height)) game.DrawToBitmap(b,game.ClientRectangle);
                return;
            }
            Application.Run(game);
        }
    }
}