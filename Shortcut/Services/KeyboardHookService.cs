using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace Shortcut.Services
{
    public class KeyboardHookService : IDisposable
    {
        private User32.LowLevelKeyboardProc _proc;
        private IntPtr _hookID = IntPtr.Zero;

        public event EventHandler<HookKeyEventArgs>? KeyDown;
        public event EventHandler<HookKeyEventArgs>? KeyUp;

        public KeyboardHookService()
        {
            _proc = HookCallback;
        }

        public void Start()
        {
            if (_hookID == IntPtr.Zero)
            {
                _hookID = SetHook(_proc);
            }
        }

        public void Stop()
        {
            if (_hookID != IntPtr.Zero)
            {
                User32.UnhookWindowsHookEx(_hookID);
                _hookID = IntPtr.Zero;
            }
        }

        private IntPtr SetHook(User32.LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule? curModule = curProcess.MainModule)
            {
                if (curModule?.ModuleName == null) return IntPtr.Zero;
                return User32.SetWindowsHookEx(User32.WH_KEYBOARD_LL, proc,
                    User32.GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam == (IntPtr)User32.WM_KEYDOWN || wParam == (IntPtr)User32.WM_SYSKEYDOWN || wParam == (IntPtr)User32.WM_KEYUP || wParam == (IntPtr)User32.WM_SYSKEYUP))
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Key key = KeyInterop.KeyFromVirtualKey(vkCode);
                
                // Determine event type
                bool isKeyDown = (wParam == (IntPtr)User32.WM_KEYDOWN || wParam == (IntPtr)User32.WM_SYSKEYDOWN);
                
                // Create args
                // Note: We need a custom args class usually to handle 'Handled' property effectively without WPF dependecy injection confusion, 
                // but for now we can use a custom event or reuse simple args. 
                // Let's use a custom lightweight behavior: verify if processed.
                
                var args = new HookKeyEventArgs(key, isKeyDown);
                
                if (isKeyDown)
                    KeyDown?.Invoke(this, args);
                else
                    KeyUp?.Invoke(this, args);

                if (args.Handled)
                {
                    return (IntPtr)1; // Swallow key
                }
            }
            return User32.CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        public void SimulateKeyPress(Key key)
        {
             // Basic simulation
             int vk = KeyInterop.VirtualKeyFromKey(key);
             SimulateKey((ushort)vk);
        }

        private void SimulateKey(ushort wVk)
        {
             var inputs = new User32.INPUT[2];
             
             // Down
             inputs[0].type = User32.INPUT_KEYBOARD;
             inputs[0].u.ki.wVk = wVk;
             inputs[0].u.ki.dwFlags = 0; // KeyDown

             // Up
             inputs[1].type = User32.INPUT_KEYBOARD;
             inputs[1].u.ki.wVk = wVk;
             inputs[1].u.ki.dwFlags = User32.KEYEVENTF_KEYUP;

             User32.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(User32.INPUT)));
        }

         public void SimulateCombination(Key[] keys)
        {
            if (keys == null || keys.Length == 0) return;

             var inputs = new System.Collections.Generic.List<User32.INPUT>();

             // All Down
             foreach (var k in keys)
             {
                 int vk = KeyInterop.VirtualKeyFromKey(k);
                 inputs.Add(new User32.INPUT
                 {
                     type = User32.INPUT_KEYBOARD,
                     u = new User32.INPUTUNION { ki = new User32.KEYBDINPUT { wVk = (ushort)vk, dwFlags = 0 } }
                 });
             }

             // All Up (reverse order is polite but not strictly required usually, but let's do LIFO)
             for (int i = keys.Length - 1; i >= 0; i--)
             {
                 int vk = KeyInterop.VirtualKeyFromKey(keys[i]);
                 inputs.Add(new User32.INPUT
                 {
                     type = User32.INPUT_KEYBOARD,
                     u = new User32.INPUTUNION { ki = new User32.KEYBDINPUT { wVk = (ushort)vk, dwFlags = User32.KEYEVENTF_KEYUP } }
                 });
             }

             User32.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(User32.INPUT)));
        }

        public void Dispose()
        {
            Stop();
        }
    }

    public class HookKeyEventArgs : EventArgs
    {
        public Key Key { get; }
        public bool IsKeyDown { get; }
        public bool Handled { get; set; }

        public HookKeyEventArgs(Key key, bool isKeyDown)
        {
            Key = key;
            IsKeyDown = isKeyDown;
            Handled = false;
        }
    }
}
