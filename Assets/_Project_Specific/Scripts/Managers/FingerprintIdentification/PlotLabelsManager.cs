using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;


namespace FingerprintIdentification
    { 
    public class PlotLabelsManager : Singleton<PlotLabelsManager>
    {
        public List<Plot>[] Plots;


        public override void Start()
        {
            Plots = new List<Plot>[ GameManager.Instance.NumberOfCandidates + 1 ];
        }

        public void AddPlot()
        {
            
        }
    }
}