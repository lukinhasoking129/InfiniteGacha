using UnityEngine;

// New current BEFORE reference, copied from the authorized snapshot0.121.1.
// Not a recovered historical golden or a replacement for campaign expectations.
public static class V1211ProfileReference
{
    public static CharacterVisualProfile Create(int seed,HeroGender gender,HeroRole role,int stars)
    {
        var p=new CharacterVisualProfile{seed=seed,female=gender==HeroGender.Feminino};
        var r=new DeterministicRandom(seed==0?0x13579BDF:seed);
        p.skinIndex=r.Range(0,6);p.hairIndex=r.Range(0,8);int cloth=r.Range(0,1000);r.Range(0,2);p.eyeIndex=r.Range(0,6);
        p.hair=r.Range(0,4)%2;p.outfit=stars>=3?2:r.Range(0,2);
        p.height=.96f+r.Range(0,100)*.001f;p.width=.92f+r.Range(0,100)*.0016f;
        var variety=new DeterministicRandom(unchecked(seed^0x4427613));p.face=variety.Range(0,6);p.bodyShape=variety.Range(0,3);p.hair=variety.Range(0,10);
        var wardrobe=new DeterministicRandom(unchecked(seed^0x4509821));p.top=(stars>=3?6:0)+wardrobe.Range(0,6);p.bottom=wardrobe.Range(0,6);p.boots=wardrobe.Range(0,3);
        Color[] skins={new Color(.82f,.63f,.51f),new Color(.70f,.47f,.28f),new Color(.52f,.30f,.19f),new Color(.29f,.15f,.11f),new Color(.89f,.65f,.54f),new Color(.61f,.37f,.24f)};
        Color[] hairs={new Color(.026f,.024f,.036f),new Color(.13f,.065f,.035f),new Color(.55f,.35f,.14f),new Color(.60f,.64f,.70f),new Color(.045f,.08f,.17f),new Color(.23f,.045f,.075f),new Color(.03f,.18f,.18f),new Color(.14f,.075f,.23f)};
        Color[] eyes={new Color(.16f,.38f,.60f),new Color(.22f,.42f,.25f),new Color(.43f,.23f,.61f),new Color(.65f,.39f,.13f),new Color(.08f,.52f,.55f),new Color(.55f,.12f,.14f)};
        Color[] cloths={new Color(.10f,.22f,.27f),new Color(.20f,.22f,.32f),new Color(.31f,.14f,.15f),new Color(.14f,.26f,.21f),new Color(.18f,.13f,.30f),new Color(.27f,.23f,.15f)};
        p.skin=skins[p.skinIndex];p.hairColor=hairs[p.hairIndex];p.eyes=eyes[p.eyeIndex];p.cloth=cloths[(int)role%cloths.Length]*Mathf.Lerp(.88f,1.15f,cloth/999f);
        return p;
    }
    public static string Signature(CharacterVisualProfile p)=>p.female+":"+p.hair+":"+p.outfit+":"+p.skinIndex+":"+p.hairIndex+":"+p.eyeIndex+":"+p.face+":"+p.bodyShape+":"+p.top+":"+p.bottom+":"+p.boots+":"+p.height.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+":"+p.width.ToString("F3",System.Globalization.CultureInfo.InvariantCulture);
}
