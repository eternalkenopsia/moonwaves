using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public static class Moonwaves
{
    static readonly string[] names = { "lagoon", "violet", "ember", "mint", "mono" };
    static readonly string[] palettes = {
        "060b1b 101e40 17376a 155297 1078ad 0fa6c3 40dcd7 98fff0 e8fff9",
        "0d081f 241546 432779 693fa9 9456d1 c773e5 f19cd8 ffcdde fff5f0",
        "140915 351329 652039 9c3041 d44a3a f47839 ffa954 ffdb8b fff6dc",
        "03110e 09271f 104733 146443 21945a 44bc72 87e691 c7ffaf f2ffdf",
        "090b10 1c2028 333842 50555f 717884 969ca6 bbc1cb dce0e6 ffffff"
    };
    public static string[] Colors(int index) { return palettes[index].Split(' '); }
    static string Escape(string hex, int channel)
    {
        int n = Convert.ToInt32(hex,16);
        return "\x1b[" + channel + ";2;" + (n >> 16) + ";" + ((n >> 8)&255) + ";" + (n&255) + "m";
    }

    const double Tau = Math.PI * 2;
    static double Sin(double cycles) { return Math.Sin(Tau * cycles); }
    static double Noise(int x, int y)
    {
        unchecked {
            uint a = (uint)x*2654435761u + (uint)y*2246822519u;
            a ^= a >> 16; a *= 0x7feb352du; a ^= a >> 15;
            return a / 4294967296.0;
        }
    }

    // One byte of intensity per cell, independent of the output device.
    public static void Draw(char[] glyph, byte[] ink, int w, int h, double t, double swell, bool sky)
    {
        double scale = Math.Min(h, Math.Max(10,w*.48));
        double moon = w*.734, radius = scale*.091;
        for (int x=0; x<w; x++) {
            double u = x / (scale*2);
            double dx = (x-moon)*.5;
            for (int y=0; y<h; y++) {
                int i=y*w+x;
                glyph[i]=' '; ink[i]=0;
                if (!sky || y>h*.55) continue;
                double dy=y-h*.165;
                double r=Math.Sqrt(dx*dx+dy*dy);
                double seed=Noise(x,y);
                if (r<radius && Math.Pow(dx-radius*.51,2)+Math.Pow(dy+radius*.32,2)>radius*radius*.82) {
                    glyph[i]=r<radius*.84 ? '@' : 'o'; ink[i]=8;
                } else if (r>radius*1.35 && seed>.98) {
                    double shine=Sin(t*.19+seed*400);
                    glyph[i]=seed>.998 && shine>.2 ? '+' : '.';
                    ink[i]=(byte)(4+shine*2);
                }
            }

            // Far swells are shorter and slower. Phase modulation leans the crests forward.
            for (int k=0;k<5;k++) {
                double p=u*(1.94-.235*k)-t*(.092+.015*k)+k*.376;
                double q=u*.63+t*.047+k*.28;
                double a=p+.115*Sin(p-.18)+.105*Sin(q);
                double ridge=.76*Sin(a)+.21*Sin(2*p+.12)+.19*Sin(q)+.054*Sin(4*p+t*.09);
                double amp=scale*(.056+.017*k)*swell*(sky ? 1 : 1.24);
                double top=h*(sky ? .41+.126*k : .17+.18*k)-amp*ridge;
                int baseInk=2+k/2;
                for(int y=Math.Max(0,(int)Math.Floor(top)); y<h; y++) {
                    int i=y*w+x;
                    double d=(y+.5-top)*32/scale;
                    double ripple=Sin(3.1*p+d*.71+t*.29+.27*Sin(q+d*.21));
                    double glint=sky ? Math.Max(0,1-Math.Abs(dx+scale*.044*ripple)/(scale*(.048+.017*k))) : 0;
                    double fleck=Noise(x-(int)(t*4),y+k*100);
                    if (y==(int)Math.Floor(top)) {
                        double frac=top-Math.Floor(top);
                        glyph[i]=frac>.68 ? '_' : frac<.32 ? (char)39 : '~';
                        ink[i]=(byte)Math.Min(8,4+k+Math.Max(0,ridge*2)+glint);
                    } else {
                        double light=5.65-d*1.14+ridge*1.1+.77*ripple+glint*2.7+fleck*.55;
                        int level=Math.Max(0,Math.Min(8,(int)(light+1)));
                        glyph[i]="  .:~=+*#"[level];
                        ink[i]=(byte)Math.Min(8,baseInk+level/2-1);
                        if (level<2 && ripple>.64) {
                            glyph[i]=ripple>.92 ? '-' : '.';
                            ink[i]=(byte)(baseInk-1);
                        }
                    }
                }
            }
        }
    }

    [DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int id);
    [DllImport("kernel32.dll")] static extern bool GetConsoleMode(IntPtr handle,out uint mode);
    [DllImport("kernel32.dll")] static extern bool SetConsoleMode(IntPtr handle,uint mode);
    static volatile bool done;
    public static int Main(string[] args)
    {
        int theme=0;
        bool sky=true, paused=false, still=false;
        foreach(string arg in args) {
            if (arg=="--plain") sky=false;
            else if (arg=="--still") still=true;
            else if (Array.IndexOf(names,arg)>=0) theme=Array.IndexOf(names,arg);
            else {
                Console.WriteLine("tide [lagoon|violet|ember|mint|mono] [--plain] [--still]\nC colors   S sky   +/- speed   Up/Down height   Space pause   Q quit");
                return arg=="--help" ? 0 : 1;
            }
        }
        if(still || Console.IsOutputRedirected) {
            char[] frame=new char[96*28];
            Draw(frame,new byte[frame.Length],96,28,0,1,sky);
            for(int y=0;y<28;y++) Console.WriteLine(new string(frame,y*96,96));
            return 0;
        }
        IntPtr handle=IntPtr.Zero;
        uint mode=0;
        if(Environment.OSVersion.Platform==PlatformID.Win32NT) {
            handle=GetStdHandle(-11);
            if(!GetConsoleMode(handle,out mode) || !SetConsoleMode(handle,mode|4)) {
                Console.Error.WriteLine("ANSI support required. Try Windows Terminal.");
                return 1;
            }
        }
        Console.CancelKeyPress += delegate(object sender, ConsoleCancelEventArgs e) { e.Cancel=true; done=true; };
        try {
            Console.Write("\x1b[?1049h\x1b[?25l");
            var clock=Stopwatch.StartNew();
            double last=0, time=0, speed=1, swell=1;
            int width=0,height=0, previous=-1;
            char[] chars=null; byte[] ink=null;
            string[] colors=null;
            var output=new StringBuilder();
            while(!done) {
                double start=clock.Elapsed.TotalSeconds;
                bool dirty=false;
                while(!Console.IsInputRedirected && Console.KeyAvailable) {
                    var key=Console.ReadKey(true);
                    dirty=true;
                    switch(key.Key) {
                        case ConsoleKey.Escape: case ConsoleKey.Q: done=true; break;
                        case ConsoleKey.Spacebar: paused=!paused; break;
                        case ConsoleKey.C: theme=(theme+1)%names.Length; break;
                        case ConsoleKey.S: sky=!sky; break;
                        case ConsoleKey.UpArrow: swell=Math.Min(1.7,swell+.1); break;
                        case ConsoleKey.DownArrow: swell=Math.Max(.2,swell-.1); break;
                    }
                    if(key.KeyChar=='+' || key.KeyChar=='=') speed=Math.Min(4,speed*1.25);
                    if(key.KeyChar=='-') speed=Math.Max(.125,speed/1.25);
                }
                if(!paused) time+=(start-last)*speed;
                last=start;
                int w=Console.WindowWidth-1, h=Console.WindowHeight;
                if(w<2 || h<2) { Thread.Sleep(100); continue; }
                output.Clear();
                if(previous!=theme || width!=w || height!=h) {
                    previous=theme; width=w; height=h;
                    chars=new char[w*h]; ink=new byte[w*h];
                    colors=Colors(theme);
                    output.Append(Escape(colors[0],48)).Append("\x1b[2J");
                    for(int i=0;i<colors.Length;i++) colors[i]=Escape(colors[i],38);
                    dirty=true;
                }
                if(paused && !dirty) { Thread.Sleep(40); continue; }
                Draw(chars,ink,w,h,time,swell,sky);
                int active=-1;
                for(int y=0;y<h;y++) {
                    output.Append("\x1b[").Append(y+1).Append(";1H");
                    for(int i=y*w;i<(y+1)*w;i++) {
                        if(chars[i]!=' ' && ink[i]!=active) output.Append(colors[active=ink[i]]);
                        output.Append(chars[i]);
                    }
                }
                Console.Write(output.ToString());
                Thread.Sleep(Math.Max(1,33-(int)((clock.Elapsed.TotalSeconds-start)*1000)));
            }
        } finally {
            Console.Write("\x1b[0m\x1b[?25h\x1b[?1049l");
            if(handle!=IntPtr.Zero) SetConsoleMode(handle,mode);
        }
        return 0;
    }
}
