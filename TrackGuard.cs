using System;
using System.IO;


using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;

class TrackGuard {
    const int Next = 176, Prev = 177;
    static int last, delay = 300;
    static uint stamp;
    static bool[] blocked = new bool[2];
    static IntPtr hook;
    delegate IntPtr Handler(int code, IntPtr message, IntPtr data);
    static readonly Handler callback = Filter;
    [DllImport("user32.dll", SetLastError=true)]
    static extern IntPtr SetWindowsHookEx(int id, Handler proc, IntPtr module, uint thread);
    [DllImport("kernel32.dll", CharSet=CharSet.Auto)]
    static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")]
    static extern bool UnhookWindowsHookEx(IntPtr h);
    [DllImport("user32.dll")]
    static extern IntPtr CallNextHookEx(IntPtr h,int code,IntPtr msg,IntPtr data);

    static bool Suppress(int key, bool up, uint now) {
        if(key != Next && key != Prev) return false;
        int i = key - Next;
        if(up) {
            bool was = blocked[i];
            blocked[i] = false;
            return was;
        }
        blocked[i] = last == key && unchecked(now - stamp) < delay;
        last = key;
        stamp = now;
        return blocked[i];
    }
    static IntPtr Filter(int code, IntPtr message, IntPtr data) {
        if(code == 0) {
            int key = Marshal.ReadInt32(data);
            if(key == Next || key == Prev) {
                int msg = message.ToInt32();
                if(Suppress(key, msg == 257 || msg == 261, unchecked((uint)Marshal.ReadInt32(data,12))))
                    return (IntPtr)1;
            }
        }
        return CallNextHookEx(hook,code,message,data);
    }
    static int Test() {
        if(Suppress(Next,false,100) || Suppress(Next,true,101)) return 1;
        if(!Suppress(Next,false,170) || !Suppress(Next,true,171)) return 2;
        if(!Suppress(Next,false,430) || !Suppress(Next,true,431)) return 3;
        if(Suppress(Next,false,730) || Suppress(Next,true,731)) return 4;
        if(Suppress(Prev,false,740) || Suppress(Prev,true,741)) return 5;
        if(Suppress(179,false,750) || !Suppress(Prev,false,760)) return 6;
        if(Suppress(Prev,false,uint.MaxValue-5) || !Suppress(Prev,false,9)) return 7;
        return 0;
    }
    [STAThread]
    static int Main(string[] args) {
        if(args.Length > 0 && args[0]=="test") return Test();
        bool created;
        using(var mutex = new Mutex(true,@"Local\TrackGuardM6",out created)) {
            if(!created) return 0;
            
            string file = Path.Combine(Application.StartupPath,"delay.txt");
            int ms;
            if(File.Exists(file) && int.TryParse(File.ReadAllText(file),out ms) && ms>=0 && ms<=2000) delay=ms;
            hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);
            if(hook==IntPtr.Zero) return 10;
            try { Application.Run(); }
            finally { UnhookWindowsHookEx(hook); }
        }
        return 0;
    }
}
