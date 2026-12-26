using System;
using IOComm;

namespace DXLog.net
{
	/// Created by YO3HEX for HAM RADIO Community 
    /// In a two-keyboard SO2R/2BSIQ setup, sends F1 on the radio opposite to
    /// the keyboard which invoked this script.
    ///
    /// Keyboard 1 -> Radio 2 F1
    /// Keyboard 2 -> Radio 1 F1
	/// Sent key can be changed from line 76
    public class OppositeRadioF1 : ScriptClass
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
                    "Opposite Fkey: DXLog two-keyboard mode is not active.");
                return;
            }

            if (cdata.OPTechnique != ContestData.Technique.SO2R &&
                cdata.OPTechnique != ContestData.Technique.SO2R_ADV)
            {
                main.SetMainStatusText(
                    "Opposite Fkey: available only in SO2R or Advanced SO2R mode.");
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
                    "Opposite Fkey: unable to identify the invoking keyboard.");
                return;
            }

            int targetRadio = sourceRadio == 1 ? 2 : 1;

            if (IsTransmitting(cdata, sourceRadio))
            {
                main.SetMainStatusText(String.Format(
                    "Opposite Fkey: Radio {0} is transmitting; request ignored.",
                    sourceRadio));
                return;
            }

            if (IsTransmitting(cdata, targetRadio))
            {
                main.SetMainStatusText(String.Format(
                    "Opposite Fkey: Radio {0} is already transmitting.",
                    targetRadio));
                return;
            }

            int originalFocusedRadio = cdata.FocusedRadio;
            try
            {
				//Change F1 with other valid F function if desired
                cdata.FocusedRadio = targetRadio;
                main.SendMessage("F1", false, null);
            }
            catch (Exception ex)
            {
                main.SetMainStatusText("Opposite Fkey failed: " + ex.Message);
            }
            finally
            {
                cdata.FocusedRadio = originalFocusedRadio;
            }
        }

        private static bool IsTransmitting(ContestData cdata, int radio)
        {
            return radio == 1 ? cdata.Radio1_TXStatus : cdata.Radio2_TXStatus;
        }
    }
}
