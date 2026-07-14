using Gma.System.MouseKeyHook;
using InputSimulatorEx;
using InputSimulatorEx.Native;
using System;
using System.Collections.Generic;
using System.Text;

namespace HELPER_by_JAYSH
{
    internal class Manager
    {
        private IKeyboardMouseEvents _globalHook = Hook.GlobalEvents();
        private InputSimulator _sim = new InputSimulator();

        private int primaryKey;
        private VirtualKeyCode _secondaryKey;
        private VirtualKeyCode _tertiaryKey;
        private VirtualKeyCode _fourKey;

        private bool status;

        private bool _Active;

        public Manager()
        {
            Active = false;

            status  = false;

            //_sim = new InputSimulator();
            //_globalHook = Hook.GlobalEvents();

            primaryKey = 0x46;
            _secondaryKey = VirtualKeyCode.VK_C;
            _tertiaryKey = VirtualKeyCode.VK_2;
            _fourKey = VirtualKeyCode.VK_6;

            // Подписываемся на глобальное KeyDown
            //_globalHook.KeyDown += OnGlobalKeyDown;
        }

        public int PrimaryKey { get => primaryKey; set => primaryKey = value; }
        public VirtualKeyCode SecondaryKey { get => _secondaryKey; set => _secondaryKey = value; }
        public VirtualKeyCode TertiaryKey { get => _tertiaryKey; set => _tertiaryKey = value; }
        public VirtualKeyCode FourKey { get => _fourKey; set => _fourKey = value; }

        public bool Active
        {
            get => _Active;
            set
            {
                if (value)
                {
                    _globalHook.KeyDown += OnGlobalKeyDown;
                }
                else if (!value)
                {
                    _globalHook.KeyDown -= OnGlobalKeyDown;
                }
                _Active = value;
            }
        }

        private long _lastPressTime = 0;
        private const int CooldownMs = 1000;

        private void OnGlobalKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyValue == PrimaryKey)
            {
                long now = Environment.TickCount64;

                if (now - _lastPressTime < CooldownMs)
                    return;

                _lastPressTime = now;

                Task.Run(() =>
                {
                    if (status) 
                    {
                        status = false;
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyDown(SecondaryKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyDown(TertiaryKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyUp(TertiaryKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyUp(SecondaryKey);
                        
                    }
                    else
                    {
                        status = true;
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyDown(SecondaryKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyDown(FourKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyUp(FourKey);
                        Thread.Sleep(50);
                        _sim.Keyboard.KeyUp(SecondaryKey);
                        
                    }

                    
                });
            }

        }

        public void SWOff()
        {
            _globalHook.KeyDown -= OnGlobalKeyDown;
            _globalHook.Dispose();
        }
    }
}
