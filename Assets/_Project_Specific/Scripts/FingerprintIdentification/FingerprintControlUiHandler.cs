using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using RGVA;
namespace FingerprintIdentification 
{
    public class FingerprintControlUiHandler : Singleton<FingerprintControlUiHandler>
    {
        [SerializeField] private Toggle ZoomIn;
        [SerializeField] private Toggle ZoomOut;
        [SerializeField] private Toggle Pan;

        public void SetButton(eInputModes i_InputModes)
        {
            switch (i_InputModes)
            {
                case eInputModes.AddPlot:
                    break;
                case eInputModes.RemovePlot:
                    break;
                case eInputModes.ZoomIn:
                    ZoomIn.isOn = true;
                    break;
                case eInputModes.ZoomOut:
                    ZoomOut.isOn = true;
                    break;
                case eInputModes.Pan:
                    Pan.isOn = true;
                    break;
            }
        }
    }
}


