using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using IOComm;

namespace DXLog.net
{
	/// Created by YO3HEX for HAM RADIO Community 
    /// Hold the configured keyboard key to transmit and release it to return to RX.
    /// Add this file in Tools > Scripts Manager and assign any suitable key there.
    /// The script reads that assignment directly from DXLog.

    public class HoldToTalkPtt : ScriptClass
    {
        private const string ScriptFileName = "HoldToTalkPtt.cs";
        private const int KeyPollIntervalMilliseconds = 15;

        private Timer _releaseTimer;
        private FrmMain _main;
        private ContestData _contestData;
        private COMMain _comMain;
        private int _keyedRadio;
        private bool _pttActive;
        private Keys _assignedKey = Keys.None;

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        public void Initialize(FrmMain main)
        {
            _main = main;
            _assignedKey = FindAssignedKey(main);
            _releaseTimer = new Timer();
            _releaseTimer.Interval = KeyPollIntervalMilliseconds;
            _releaseTimer.Tick += ReleaseTimerTick;
        }

        public void Deinitialize()
        {
            ReleasePtt("PTT script unloaded");
            if (_releaseTimer != null)
            {
                _releaseTimer.Stop();
                _releaseTimer.Tick -= ReleaseTimerTick;
                _releaseTimer.Dispose();
                _releaseTimer = null;
            }
            _main = null;
            _contestData = null;
            _comMain = null;
        }

        public void Main(FrmMain main, ContestData cdata, COMMain comMain)
        {
            if (_pttActive || main == null || cdata == null || comMain == null)
                return;

            _main = main;
            _contestData = cdata;
            _comMain = comMain;
            _assignedKey = FindAssignedKey(main);
            if (_assignedKey == Keys.None)
            {
                main.SetMainStatusText(
                    "Keyboard PTT: assign a key to HoldToTalkPtt.cs in Scripts Manager.");
                return;
            }

            int radio = GetTargetRadio(main, cdata);
            if (radio != 1 && radio != 2)
            {
                main.SetMainStatusText("Keyboard PTT: unable to determine the target radio.");
                return;
            }

            bool alreadyTransmitting = radio == 1
                ? cdata.Radio1_TXStatus
                : cdata.Radio2_TXStatus;
            if (alreadyTransmitting)
            {
                // Do not take ownership of PTT that was started by a pedal, DVK,
                // CAT command or another control; this script must never release it.
                main.SetMainStatusText(String.Format(
                    "Keyboard PTT: Radio {0} is already transmitting.", radio));
                return;
            }

            try
            {
                // Use DXLog's manual-TX path so SO2R selection, same-band protection,
                // antenna switching and network interlocking remain effective.
                main.HandleTXRequestChange(true, true, radio, false);

                bool transmitting = radio == 1
                    ? cdata.Radio1_TXStatus
                    : cdata.Radio2_TXStatus;
                if (!transmitting)
                {
                    main.SetMainStatusText(String.Format(
                        "Keyboard PTT: transmit request for Radio {0} was blocked.", radio));
                    return;
                }

                _keyedRadio = radio;
                _pttActive = true;
                _releaseTimer.Start();
                main.SetMainStatusText(String.Format(
                    "Keyboard PTT: Radio {0} TX - release {1} for RX.", radio, _assignedKey));
            }
            catch (Exception ex)
            {
                ReleasePtt("Keyboard PTT error");
                main.SetMainStatusText("Keyboard PTT failed: " + ex.Message);
            }
        }

        private void ReleaseTimerTick(object sender, EventArgs e)
        {
            if (!_pttActive) return;
            bool keyDown = IsAssignedKeyDown();
            if (!keyDown) ReleasePtt("Keyboard PTT released");
        }

        private bool IsAssignedKeyDown()
        {
            Keys keyCode = _assignedKey & Keys.KeyCode;
            if (keyCode == Keys.None || !IsKeyDown(keyCode)) return false;
            if ((_assignedKey & Keys.Control) == Keys.Control && !IsKeyDown(Keys.ControlKey)) return false;
            if ((_assignedKey & Keys.Shift) == Keys.Shift && !IsKeyDown(Keys.ShiftKey)) return false;
            if ((_assignedKey & Keys.Alt) == Keys.Alt && !IsKeyDown(Keys.Menu)) return false;
            return true;
        }

        private static bool IsKeyDown(Keys key)
        {
            return (GetAsyncKeyState((int)key) & 0x8000) != 0;
        }

        private static Keys FindAssignedKey(FrmMain main)
        {
            if (main == null || main.ScriptDefList == null) return Keys.None;
            ScriptDefinition definition = main.ScriptDefList.Find(item =>
                item != null && item.ScriptEnabled &&
                String.Equals(Path.GetFileName(item.ScriptPath), ScriptFileName,
                    StringComparison.OrdinalIgnoreCase));
            return definition == null ? Keys.None : definition.ScriptKey;
        }

        private void ReleasePtt(string status)
        {
            _releaseTimer?.Stop();
            if (!_pttActive) return;

            int radio = _keyedRadio;
            _pttActive = false;
            _keyedRadio = 0;
            try
            {
                // Return through DXLog's manual-TX path as well. TXOnRadio was set
                // when this script keyed the transmitter and is not changed merely
                // by moving keyboard focus.
                if (_main != null && !_main.IsDisposed)
                    _main.HandleTXRequestChange(false, true, radio, false);
                else
                    _comMain?.SetPTTOff(radio);
                _main?.SetMainStatusText(String.Format(
                    "{0}: Radio {1} RX.", status, radio));
            }
            catch (Exception ex)
            {
                // Best-effort fail-safe release if the higher-level DXLog path is
                // unavailable while closing or reconfiguring interfaces.
                try { _comMain?.SetPTTOff(radio); } catch { }
                _main?.SetMainStatusText("Keyboard PTT release failed: " + ex.Message);
            }
        }

        private static int GetTargetRadio(FrmMain main, ContestData cdata)
        {
            if (main.Modifiers != null && main.Modifiers.TwoKeyboards)
            {
                if (main.Modifiers.IsKeyboard1) return 1;
                if (main.Modifiers.IsKeyboard2) return 2;
            }
            return cdata.FocusedRadio;
        }
    }
}
