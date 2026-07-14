using Gma.System.MouseKeyHook;
using InputSimulatorEx;
using InputSimulatorEx.Native;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace HELPER_by_JAYSH
{
    internal class AntiUI
    {
        private IKeyboardMouseEvents _globalHook = Hook.GlobalEvents();
        private InputSimulator _sim = new InputSimulator();

        
        private bool _Active;

        public AntiUI()
        {
            
            Active = false;

            //_globalHook.MouseDownExt += OnMouseDown;
            //_globalHook.MouseUpExt += OnMouseUp;

        }

        public bool Active
        {
            get => _Active;
            set
            {
                if (value)
                {
                    _globalHook.MouseDownExt += OnMouseDown;
                    _globalHook.MouseUpExt += OnMouseUp;
                }
                else if (!value)
                {
                    _globalHook.MouseDownExt -= OnMouseDown;
                    _globalHook.MouseUpExt -= OnMouseUp;

                }
                _Active = value;
            }
        }

        

        private void OnMouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                _sim.Keyboard.KeyDown(VirtualKeyCode.LCONTROL);
                _sim.Keyboard.KeyDown(VirtualKeyCode.F1);
                _sim.Keyboard.KeyUp(VirtualKeyCode.F1);
                _sim.Keyboard.KeyUp(VirtualKeyCode.LCONTROL);
            }
        }

        private void OnMouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                _sim.Keyboard.KeyDown(VirtualKeyCode.LCONTROL);
                _sim.Keyboard.KeyDown(VirtualKeyCode.F1);
                _sim.Keyboard.KeyUp(VirtualKeyCode.F1);
                _sim.Keyboard.KeyUp(VirtualKeyCode.LCONTROL);
            }
        }

        public void SWOff()
        {
            _globalHook.MouseDownExt -= OnMouseDown;
            _globalHook.MouseUpExt -= OnMouseUp;

            _globalHook.Dispose();
        }

    }
}
