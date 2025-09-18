using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;

namespace FingerprintIdentification
{
    [CreateAssetMenu( fileName = "TheoryConfig", menuName = "AFIS/Theory Config")]
    public class TheoryConfig : SingletonScriptableObject<TheoryConfig>
    {
        [SerializeField] private List<TheoryData> TheoryData;

        public string GetTheoryText( eTheoryItems i_Item )
        {
            return TheoryData.Find( x => x.TheoryItem == i_Item ).Description;
        }
    }


    [Serializable]
    public class TheoryData
    {
        public eTheoryItems TheoryItem;
        [TextArea(7,10)] public string Description;
    }
}