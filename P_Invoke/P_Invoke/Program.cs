using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    [DllImport("NativeMath64.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int Add(int a, int b);

    [DllImport("NativeMath64.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int Subtract(int a, int b);

    [DllImport("NativeMath64.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int Multiply(int a, int b);

    [DllImport("NativeMath64.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int Divide(int a, int b);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Привет, мир!", "Сообщение", 0);

        Console.WriteLine("64-битный процесс: " + Environment.Is64BitProcess);

        try
        {
            Console.WriteLine("Сложение: " + Add(4, 2));
            Console.WriteLine("Вычитание: " + Subtract(4, 2));
            Console.WriteLine("Умножение: " + Multiply(4, 2));
            Console.WriteLine("Деление: " + Divide(4, 2));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }

        Console.ReadLine();
    }
}