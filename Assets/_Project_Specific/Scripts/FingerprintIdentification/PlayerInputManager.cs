using RGVA;

namespace FingerprintIdentification
{
    public class PlayerInputManager : Singleton<PlayerInputManager>
    {
        public eInputModes InputMode = eInputModes.Pan;

        public void SetInputMode(eInputModes i_inputMode)
        {
            this.InputMode = i_inputMode;

            GameManager.Instance.SetPanning(i_inputMode == eInputModes.Pan);

            GameManager.Instance.SetInteractabilityOfPlots(i_inputMode == eInputModes.RemovePlot);
        }
    }
}