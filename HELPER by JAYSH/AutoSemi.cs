using Gma.System.MouseKeyHook;
using InputSimulatorEx;
using InputSimulatorEx.Native;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace HELPER_by_JAYSH
{
    internal class AutoSemi
    {

        private IKeyboardMouseEvents _globalHook = Hook.GlobalEvents();
        private InputSimulator _sim = new InputSimulator();

        private bool _leftMouseHeld = false;
        private System.Timers.Timer _autoClickTimer;

        private bool _ignoreMouseEvents = false;

        private bool _Active;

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

        public AutoSemi()
        {
            Active = false;

            //_globalHook.MouseDownExt += OnMouseDown;
            //_globalHook.MouseUpExt += OnMouseUp;

            _autoClickTimer = new System.Timers.Timer();
            _autoClickTimer.Interval = 120; // периодичность кликов
            _autoClickTimer.Elapsed += AutoClick;
            _autoClickTimer.AutoReset = true;
            _autoClickTimer.Enabled = false;
        }

        private void AutoClick(object? sender, ElapsedEventArgs e)
        {
            if (_leftMouseHeld)
            {
                _ignoreMouseEvents = true;
                _sim.Mouse.LeftButtonClick();
                _ignoreMouseEvents = false;
            }
        }

        private void OnMouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (_ignoreMouseEvents) return;

                if (!_leftMouseHeld)
                {
                    _leftMouseHeld = true;
                    _autoClickTimer.Start();
                }
            }
        }

        private void OnMouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (_ignoreMouseEvents) return;

                if (_leftMouseHeld)
                {
                    _leftMouseHeld = false;
                    _autoClickTimer.Stop();
                }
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
