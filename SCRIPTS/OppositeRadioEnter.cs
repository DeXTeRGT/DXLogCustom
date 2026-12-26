using System;
using IOComm;

namespace DXLog.net
{
    /// Created by YO3HEX for HAM RADIO Community
    /// In a two-keyboard SO2R/2BSIQ setup, presses Enter on the radio opposite
    /// to the keyboard which invoked this script.
    ///
    /// Keyboard 1 -> Radio 2 Enter
    /// Keyboard 2 -> Radio 1 Enter
    ///
    /// Enter acts on the field where the cursor was last placed on that radio:
    /// with ESM on it sends the next ESM message, with ESM off it logs the QSO.
    public class OppositeRadioEnter : ScriptClass
    {
        public void Initialize(FrmMain main)
        {
        }

        public void Deinitialize()
        {
        }

        public void Main(FrmMain main, ContestData cdata, COMMain comMain)
        {
            if (main == null || cdata == null)
                return;

            if (main.Modifiers == null || !main.Modifiers.TwoKeyboards)
            {
                main.SetMainStatusText(
                    "Opposite Enter: DXLog two-keyboard mode is not active.");
                return;
            }

            if (cdata.OPTechnique != ContestData.Technique.SO2R &&
                cdata.OPTechnique != ContestData.Technique.SO2R_ADV)
            {
                main.SetMainStatusText(
                    "Opposite Enter: available only in SO2R or Advanced SO2R mode.");
                return;
            }

            int sourceRadio;
            if (main.Modifiers.IsKeyboard1)
                sourceRadio = 1;
            else if (main.Modifiers.IsKeyboard2)
                sourceRadio = 2;
            else
            {
                main.SetMainStatusText(
                    "Opposite Enter: unable to identify the invoking keyboard.");
                return;
            }

            int targetRadio = sourceRadio == 1 ? 2 : 1;

            // Enter can transmit when ESM is on. To use this script only for
            // logging (ESM off), the two transmit checks below can be removed.
            if (IsTransmitting(cdata, sourceRadio))
            {
                main.SetMainStatusText(String.Format(
                    "Opposite Enter: Radio {0} is transmitting; request ignored.",
                    sourceRadio));
                return;
            }

            if (IsTransmitting(cdata, targetRadio))
            {
                main.SetMainStatusText(String.Format(
                    "Opposite Enter: Radio {0} is already transmitting.",
                    targetRadio));
                return;
            }

            // Lines 1-9 are logged QSOs, 10 and 11 are the entry lines.
            if (main.ActiveQSOLine < 10)
            {
                main.SetMainStatusText(
                    "Opposite Enter: finish editing the logged QSO first.");
                return;
            }

            int originalFocusedRadio = cdata.FocusedRadio;
            try
            {
                cdata.FocusedRadio = targetRadio;

                // Same command DXLog runs when Enter is pressed in an entry field.
                UCQSO line = main.CurrentNewEntryLine;
                string field = String.IsNullOrEmpty(line.FocusedControlName)
                    ? "txtCallSign"
                    : line.FocusedControlName;
                main.handleKeyCommand("SAVE_QSO", line.Name, field);
            }
            catch (Exception ex)
            {
                main.SetMainStatusText("Opposite Enter failed: " + ex.Message);
            }
            finally
            {
                // Returns the cursor to the operator's own radio.
                cdata.FocusedRadio = originalFocusedRadio;
            }
        }

        private static bool IsTransmitting(ContestData cdata, int radio)
        {
            return radio == 1 ? cdata.Radio1_TXStatus : cdata.Radio2_TXStatus;
        }
    }
}
