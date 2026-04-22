using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.ComponentModel.Design.Serialization;


namespace RawInput.Touchpad
{
    public partial class MainWindow : Window
    {
        HwndSource _inputSource;
        DispatcherTimer timer = new DispatcherTimer();
        Stopwatch sw = new System.Diagnostics.Stopwatch();
        Stopwatch sw2 = new System.Diagnostics.Stopwatch();
        Stopwatch sw3 = new System.Diagnostics.Stopwatch();
        Stopwatch Time = new System.Diagnostics.Stopwatch();
        static bool Flag = true;
        static bool Flag2 = true;
        static bool Flag3 = true;
        static bool tiptap = true;
        static bool ShiftFlag = true;
        static bool SpaceFlag = true;
        static int[] Count=new int[10];
        static int countmax = 0;
        static int[] dxmax = new int[10];
        static int[] dymax = new int[10];
        static int[] x = new int[20];
        static int[] y = new int[20];
        static int[] id = new int[20];
        static int[] Width = new int[20];
        static int[] Height = new int[20];
        static int[] dx = new int[10];
        static int[] dy = new int[10];
        static DispatcherTimer doubleTapTimer = new DispatcherTimer();
        static DispatcherTimer doubleTapTimer3 = new DispatcherTimer();
        static bool isFirstTap = false;
        static bool isFirstTap3 = false;
        const int DOUBLE_TAP_TIME = 200; // ダブルタップ判定時間
        static string activename = "";
        const int TOUCH_TIME = 500;
        const int DELTA = 30;


        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        public bool TouchpadExists
        {
            get { return (bool)GetValue(TouchpadExistsProperty); }
            set { SetValue(TouchpadExistsProperty, value); }
        }
        public static readonly DependencyProperty TouchpadExistsProperty =
            DependencyProperty.Register("TouchpadExists", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

        public string TouchpadContacts
        {
            get { return (string)GetValue(TouchpadContactsProperty); }
            set { SetValue(TouchpadContactsProperty, value); }
        }
        public static readonly DependencyProperty TouchpadContactsProperty =
            DependencyProperty.Register("TouchpadContacts", typeof(string), typeof(MainWindow), new PropertyMetadata(null));

        public MainWindow()
        {
            InitializeComponent();
            int frameCount = 0;
            doubleTapTimer.Interval = TimeSpan.FromMilliseconds(DOUBLE_TAP_TIME);
            doubleTapTimer3.Interval = TimeSpan.FromMilliseconds(300);
            doubleTapTimer.Tick += DoubleTapTimer_Tick; // シングルタップ処理
            doubleTapTimer3.Tick += DoubleTapTimer_Tick3; // シングルタップ処理
            timer.Interval = TimeSpan.FromMilliseconds(16); // 約60FPS
            timer.Tick += (s, e) => {
                
                frameCount++;
                if (frameCount%6 == 0)
                {
                    IntPtr handle = GetForegroundWindow();
                    GetWindowThreadProcessId(handle, out uint pid);
                    var process = Process.GetProcessById((int)pid);
                    activename=process.ProcessName;
                    frameCount = 0;
                }
                //クリスタ限定処理
                if (Count[0] == 1 && activename=="CLIPStudioPaint"&&SpaceFlag) 
                {
                    //Debug.WriteLine("Spacemode");
                    keybd_event(0x20, 0x2A, 0, 0);//Spacedown
                    mouse_event(0x02, 0,0,0,0); //MouseLeftdown
                    SpaceFlag = false;
                }
                //blender限定処理

                if ((x[0] >= 3806 && y[0] >= 3566)  && Count[0] == 1 && ShiftFlag && activename == "blender")
                {
                    //Debug.WriteLine("Shiftmode");
                    keybd_event(0x10, 0x2A, 0, 0);//shiftdown
                    ShiftFlag = false;

                }

                if (x[0] <= 1500 && y[0] <= 1500 && countmax == 1 && activename == "blender")
                {
                    System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        SendCtrlTab();
                    }));
                }
                // ここが毎フレーム的な処理

                if (sw.ElapsedMilliseconds >= 30 && !Flag)
                {   
                    if (Time.ElapsedMilliseconds <= TOUCH_TIME && x[0] <= 1500 && y[0] >= 3566 && countmax == 1)
                    {
                        //Debug.WriteLine("左下tap!!!!");
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            SendCtrlZ();
                        }));
                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && ((x[0] <= 1500 && y[0] >= 3566) || (x[2] <= 1500 && y[2] >= 3566)) && countmax == 2)
                    {
                        //Debug.WriteLine("左下2fingertap!!!!");
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            keybd_event(0x11, 0x2A, 0, 0);//Ctrldown
                            keybd_event(0x10, 0x2A, 0, 0);//shiftdown
                            keybd_event(0x5A, 0x2A, 0, 0);//Z down
                            System.Threading.Thread.Sleep(30);
                            keybd_event(0x11, 0x2A, 0x0002, 0);//Ctrldown
                            keybd_event(0x10, 0x2A, 0x0002, 0);//shiftdown
                            keybd_event(0x5A, 0x2A, 0x0002, 0);//Z down
                        }));
                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && x[0] >= 6112 && y[0] <= 1500 && countmax == 1)
                    {
                        ////Debug.WriteLine("右上tap!!!!");
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            SendCtrlS();
                        }));
                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && x[0] <= 1500 && y[0] <= 1500 && countmax == 1)
                    {
                        //Debug.WriteLine("左上tap!!!!");
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            SendCtrlA();
                        }));
                    }
                    
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && x[0] >= 6112 && y[0] >= 3566 && countmax == 1)
                    {
                        //Debug.WriteLine("右下tap!!!!");

                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && countmax == 1 )//1本指タップ
                    {
                        if (isFirstTap)
                        {
                            // ★ ダブルタップ
                            //Debug.WriteLine("Double Tap!");

                            SendMouseLeftClick();
                            System.Threading.Thread.Sleep(30); // ← 重要（短い間隔）
                            SendMouseLeftClick();

                            isFirstTap = false;
                            doubleTapTimer.Stop();
                        }
                        else
                        {
                            // ★ 1回目タップ
                            isFirstTap = true;
                            doubleTapTimer.Start();
                        }
                        
                        
                        //Debug.WriteLine(process.ProcessName);

                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && countmax == 2 && (Math.Abs(dxmax[0]) < DELTA) && (Math.Abs(dymax[0]) < DELTA) && (Math.Abs(dxmax[1]) < DELTA) && (Math.Abs(dymax[1]) < DELTA))//2本指タップ
                    {
                        SendMouseRightClick();

                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && countmax == 3 && (Math.Abs(dxmax[0])<DELTA) && (Math.Abs(dymax[0]) < DELTA) && (Math.Abs(dxmax[1]) < DELTA) && (Math.Abs(dymax[1]) < DELTA) && (Math.Abs(dxmax[2]) < DELTA) && (Math.Abs(dymax[2]) < DELTA))//3本指タップ
                    {
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            INPUT[] inputs = new INPUT[2];

                            // num1
                            inputs[0].type = 1;
                            inputs[0].U.ki.wVk = 0x61;

                            // num1
                            inputs[1].type = 1;
                            inputs[1].U.ki.wVk = 0x61;
                            inputs[1].U.ki.dwFlags = KEYEVENTF_KEYUP;

                            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
                        }));
                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && countmax == 4)//4本指タップ
                    {

                        INPUT[] inputs = new INPUT[4];

                        // Ctrl down
                        inputs[0].type = INPUT_KEYBOARD;
                        inputs[0].U.ki.wVk = 0x11;


                        // num1 down
                        inputs[1].type = INPUT_KEYBOARD;
                        inputs[1].U.ki.wVk = 0x61;

                        // num1 up
                        inputs[2].type = INPUT_KEYBOARD;
                        inputs[2].U.ki.wVk = 0x61;
                        inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

                        // Ctrl up
                        inputs[3].type = INPUT_KEYBOARD;
                        inputs[3].U.ki.wVk = 0x11;
                        inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

                        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
                    }
                    else if (Time.ElapsedMilliseconds <= TOUCH_TIME && countmax == 5)//5本指タップ
                    {
                        keybd_event(0x10, 0x2A, 0, 0);//shiftdown
                        keybd_event(0x20, 0x2A, 0, 0);//Spacedown
                    }
                    //Debug.WriteLine("touchout");
                    Flag = true;
                    Flag2 = true;
                    Flag3 = true;
                    Count[0] = 0;
                    sw.Stop();
                    sw2.Stop();
                    sw3.Stop();
                    _log.Clear();
                    _log.TrimExcess();
                    keybd_event(0x20, 0x2A, 0x0002, 0);//Spaceup
                    keybd_event(0x10, 0x2A, 0x0002, 0);//shiftup
                    mouse_event(0x04, 0, 0, 0, 0); //MouseLeftup
                    if (!ShiftFlag) {
                        
                        ShiftFlag = true;
                    }
                    if (!SpaceFlag)
                    {
                        
                        SpaceFlag = true;
                    }
                }
            };
            timer.Start();
        }

        private void DoubleTapTimer_Tick(object sender, EventArgs e)
        {
            doubleTapTimer.Stop();
            //Debug.WriteLine("tap!!!!");
            SendMouseLeftClick();
            isFirstTap = false;
        }
        private void DoubleTapTimer_Tick3(object sender, EventArgs e)
        {
            doubleTapTimer3.Stop();
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                INPUT[] inputs = new INPUT[2];

            // num1
            inputs[0].type = 1; 
            inputs[0].U.ki.wVk = 0x61; 

            // num1
            inputs[1].type = 1; 
            inputs[1].U.ki.wVk = 0x61;
            inputs[1].U.ki.dwFlags = KEYEVENTF_KEYUP;

                SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
            }));
            isFirstTap3 = false;
        }
        private HwndSource _targetSource;
        static  List<string> _log = new();

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            _targetSource = PresentationSource.FromVisual(this) as HwndSource;
            _targetSource?.AddHook(WndProc);

            TouchpadExists = TouchpadHelper.Exists();

            _log.Add($"Precision touchpad exists: {TouchpadExists}");

            if (TouchpadExists)
            {
                var success = TouchpadHelper.RegisterInput(_targetSource.Handle);

                _log.Add($"Precision touchpad registered: {success}");
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            var contacts = TouchpadHelper.ParseInput(lParam);
            switch (msg)
            {
                case TouchpadHelper.WM_INPUT:

                    sw.Restart();
                    
                    int i = 0;
                    foreach (var contact in contacts)
                    {
                        id[2*i] = contact.ContactId;
                        x[2*i] = contact.X;
                        y[2*i] = contact.Y;
                        Width[2*i]= contact.Width;
                        Height[2*i]= contact.Height;
                        if (contact.Count != 0) {
                            Count[i]=contact.Count;
                        }
                        // ここで自由に使える
                        //Debug.WriteLine($"ID:{id[i]} X:{x[i]} Y:{y[i]}Count:{Count}");
                        i++;
                    }
                    if (Flag == false)
                    {
                        for (int j = 0; j < i; j++)
                        {
                            if (id[2 * j] == id[2 * j + 1])
                            {

                                dx[j] = x[2 * j] - x[2 * j + 1];
                                dy[j] = y[2 * j] - y[2 * j + 1];
                                if (Math.Abs(dx[j]) > Math.Abs(dxmax[j])) { 
                                    dxmax[j] = dx[j];
                                }
                                if (Math.Abs(dy[j]) > Math.Abs(dymax[j]))
                                {
                                    dymax[j] = dy[j];
                                }

                                //Debug.WriteLine($" dX:{dx[j]} dY:{dy[j]}");
                                //Debug.WriteLine($" dXmax:{dxmax[j]} dYmax:{dymax[j]}");
                            }
                        }
                    }
                    for (int j = 0; j < i; j++)
                    {
                        id[2 * j + 1] = id[2 * j];
                        x[2 * j + 1] = x[2 * j];
                        y[2 * j + 1] = y[2 * j];
                    }
 
                    if (i > countmax) { 
                    countmax = i;
                    }

                    if (Flag == true && Count[0] >0)
                    {
                        Time.Restart();
                        Flag = false;
                        countmax = 0;
                        Array.Clear(dxmax, 0, dxmax.Length);
                        Array.Clear(dymax, 0, dymax.Length);
                    }
                    TouchpadContacts = string.Join(Environment.NewLine, contacts.Select(x => x.ToString()));
                    _log.Add("---");
                    _log.Add(TouchpadContacts);
                    break;

            }
            return IntPtr.Zero;
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Clipboard.SetText(string.Join(Environment.NewLine, _log));
        }

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        [DllImport("user32.dll", SetLastError = true)]
        static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public int type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        struct InputUnion
        {
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)] public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public int mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        const int INPUT_KEYBOARD = 1;
        const uint KEYEVENTF_KEYUP = 0x0002;

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);
        static void SendCtrlZ()
        {
            INPUT[] inputs = new INPUT[4];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0x11;


            // Z down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0x5A;

            // Z up
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = 0x5A;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = 0x11;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        static void SendCtrlShiftZ()
        {
            INPUT[] inputs = new INPUT[6];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0x11;

            // Shift down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0x10;

            // Z down
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = 0x5A;



            // Z up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = 0x5A;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Shift up
            inputs[4].type = INPUT_KEYBOARD;
            inputs[4].U.ki.wVk = 0x10;
            inputs[4].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[5].type = INPUT_KEYBOARD;
            inputs[5].U.ki.wVk = 0x11;
            inputs[5].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        static void SendCtrlA()
        {
            INPUT[] inputs = new INPUT[4];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0x11;


            // Z down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0x41;

            // Z up
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = 0x41;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = 0x11;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        static void SendCtrlS()
        {
            INPUT[] inputs = new INPUT[4];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0x11;


            // Z down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0x53;

            // Z up
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = 0x53;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = 0x11;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        static void SendCtrlTab()
        {
            INPUT[] inputs = new INPUT[4];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0x11;


            // Z down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0x09;

            // Z up
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = 0x09;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = 0x11;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

       
        static void SendMouseLeftClick()
        {
            INPUT[] inputs = new INPUT[2];

            // 左ボタン押し下げ
            inputs[0].type = 0; // INPUT_MOUSE
            inputs[0].U.mi.dwFlags = 0x0002; // MOUSEEVENTF_LEFTDOWN

            // 左ボタン離す
            inputs[1].type = 0; // INPUT_MOUSE
            inputs[1].U.mi.dwFlags = 0x0004; // MOUSEEVENTF_LEFTUP

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
        static void SendMouseRightClick()
        {
            INPUT[] inputs = new INPUT[2];

            // 右ボタン押し下げ
            inputs[0].type = 0; // INPUT_MOUSE
            inputs[0].U.mi.dwFlags = 0x0008; // MOUSEEVENTF_RIGHTDOWN

            // 右ボタン離す
            inputs[1].type = 0; // INPUT_MOUSE
            inputs[1].U.mi.dwFlags = 0x0010; // MOUSEEVENTF_RIGHTUP

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
    }

}