using System;
using System.Collections.Generic;
using UnityEngine;
using RGVA;

namespace FingerprintIdentification
{
    [CreateAssetMenu( fileName = "TutorialConfig", menuName = "AFIS/Tutorial Config")]
    public class TutorialConfig : SingletonScriptableObject<TutorialConfig>
    {
        [SerializeField] private List<MinutiaData> MinutiaData;

        public string GetMinutiaDescription( ePlotNames i_Minutia )
        {
            return MinutiaData.Find( x => x.Minutia == i_Minutia ).Description;
        }

    }

    [Serializable]
    public class MinutiaData
    {
        public ePlotNames Minutia;
        public string Description;
    }
}