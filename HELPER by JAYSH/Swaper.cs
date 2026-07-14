using Gma.System.MouseKeyHook;
using InputSimulatorEx;
using InputSimulatorEx.Native;
using System;
using System.Collections.Generic;
using System.Text;

namespace HELPER_by_JAYSH
{
    internal class Swaper
    {
        private IKeyboardMouseEvents _globalHook = Hook.GlobalEvents();
        private InputSimulator _sim = new InputSimulator();

        private int primaryKey;
        private VirtualKeyCode _secondaryKey;
        private VirtualKeyCode _tertiaryKey;

        private bool _Active;

        public Swaper() 
        {
            Active = false;

            //_sim = new InputSimulator();
            //_globalHook = Hook.GlobalEvents();

            primaryKey = 0x51;
            _secondaryKey = VirtualKeyCode.VK_C;
            _tertiaryKey = VirtualKeyCode.VK_5;

            // Подписываемся на глобальное KeyDown
            //_globalHook.KeyDown += OnGlobalKeyDown;
        }

        public int PrimaryKey { get => primaryKey; set => primaryKey = value; }
        public VirtualKeyCode SecondaryKey { get => _secondaryKey; set => _secondaryKey = value; }
        public VirtualKeyCode TertiaryKey { get => _tertiaryKey; set => _tertiaryKey = value; }
        public bool Active
        {
            get => _Active;
            set
            {
                if (value) 
                {
                    _globalHook.KeyDown += OnGlobalKeyDown;
                }else if (!value)
                {
                    _globalHook.KeyDown -= OnGlobalKeyDown;
                }
                _Active = value;
            }
        }

        private void OnGlobalKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyValue == PrimaryKey)
            {
                Task.Run(() =>
                {
                    Thread.Sleep(50);
                    _sim.Keyboard.KeyDown(SecondaryKey);
                    Thread.Sleep(50);
                    _sim.Keyboard.KeyDown(TertiaryKey);
                    Thread.Sleep(50);
                    _sim.Keyboard.KeyUp(TertiaryKey);
                    Thread.Sleep(50);
                    _sim.Keyboard.KeyUp(SecondaryKey);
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
