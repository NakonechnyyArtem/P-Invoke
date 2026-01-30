using System;
using System.Runtime.InteropServices;

class Program1
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Привет, мир!", "Сообщение", 0);
    }
}