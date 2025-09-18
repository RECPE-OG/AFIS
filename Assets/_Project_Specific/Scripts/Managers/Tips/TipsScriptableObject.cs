using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Tips", menuName = "ScriptableObjects/Tips", order = 1)]

public class TipsScriptableObject : ScriptableObject
{
    public TipType TipToShow;
    [TextArea(5,10), Space]
    public List<string> AfisTips = new List<string>();
    [TextArea(5, 10), Space]
    public List<string> ArFirearmsTips = new List<string>();
    [TextArea(5, 10), Space]
    public List<string> BulletMicroscopeTips = new List<string>();
    [TextArea(5, 10), Space]
    public List<string> CsiTips = new List<string>();
}

public enum TipType
{
    All,
    Afis,
    ArFirearms,
    BulletMicroscope,
    Csi
}