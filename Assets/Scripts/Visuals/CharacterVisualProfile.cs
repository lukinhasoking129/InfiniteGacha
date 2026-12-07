using UnityEngine;

/// Visual-only deterministic stream. Does not consume campaign RNG or change stats.
public struct CharacterVisualProfile
{
    public int seed, hair, outfit, skinIndex, hairIndex, eyeIndex, face, bodyShape;
    public int top, bottom, boots;
    // Explicit presentation selection, never generated/persisted by campaign RNG.
    public string bodyVariantId;
    public ModularAppearancePreset appearancePreset;
    public bool female;
    public float height, width;
    public Color skin, hairColor, cloth, eyes;
    public string Signature => female + ":" + hair + ":" + outfit + ":" + skinIndex + ":" + hairIndex + ":" + eyeIndex + ":" + face + ":" + bodyShape + ":" + top + ":" + bottom + ":" + boots + ":" + height.ToString("F3",System.Globalization.CultureInfo.InvariantCulture) + ":" + width.ToString("F3",System.Globalization.CultureInfo.InvariantCulture) + (string.IsNullOrEmpty(bodyVariantId)?"":":body="+bodyVariantId);
    public static CharacterVisualProfile Create(int seed, HeroGender gender, HeroRole role, int stars)
    {
        var p = new CharacterVisualProfile { seed = seed, female = gender == HeroGender.Feminino };
        var r = new DeterministicRandom(seed == 0 ? 0x13579BDF : seed);
        p.skinIndex=r.Range(0,6); p.hairIndex=r.Range(0,8); int cloth=r.Range(0,1000); r.Range(0,2); p.eyeIndex=r.Range(0,6);
        p.hair=r.Range(0,4)%2; p.outfit=stars>=3?2:r.Range(0,2);
        p.height=.96f+r.Range(0,100)*.001f; p.width=.92f+r.Range(0,100)*.0016f;
        // Extension stream does not reshuffle existing skin/eye/cloth colors,
        // proportions or equipment. No campaign RNG and no save writes.
        var variety=new DeterministicRandom(unchecked(seed^0x4427613));
        p.face=variety.Range(0,6);p.bodyShape=variety.Range(0,3);
        p.hair=variety.Range(0,10);
        var wardrobe=new DeterministicRandom(unchecked(seed^0x4509821));
        p.top=(stars>=3?6:0)+wardrobe.Range(0,6);p.bottom=wardrobe.Range(0,6);p.boots=wardrobe.Range(0,3);
        Color[] skins={new Color(.82f,.63f,.51f),new Color(.70f,.47f,.28f),new Color(.52f,.30f,.19f),new Color(.29f,.15f,.11f),new Color(.89f,.65f,.54f),new Color(.61f,.37f,.24f)};
        Color[] hairs={new Color(.026f,.024f,.036f),new Color(.13f,.065f,.035f),new Color(.55f,.35f,.14f),new Color(.60f,.64f,.70f),new Color(.045f,.08f,.17f),new Color(.23f,.045f,.075f),new Color(.03f,.18f,.18f),new Color(.14f,.075f,.23f)};
        Color[] eyes={new Color(.16f,.38f,.60f),new Color(.22f,.42f,.25f),new Color(.43f,.23f,.61f),new Color(.65f,.39f,.13f),new Color(.08f,.52f,.55f),new Color(.55f,.12f,.14f)};
        Color[] cloths={new Color(.10f,.22f,.27f),new Color(.20f,.22f,.32f),new Color(.31f,.14f,.15f),new Color(.14f,.26f,.21f),new Color(.18f,.13f,.30f),new Color(.27f,.23f,.15f)};
        p.skin=skins[p.skinIndex];p.hairColor=hairs[p.hairIndex];p.eyes=eyes[p.eyeIndex];p.cloth=cloths[(int)role%cloths.Length]*Mathf.Lerp(.88f,1.15f,cloth/999f);
        return p;
    }
    public string Describe(HeroArmor armor=HeroArmor.None)
    {
        string[] skins={"clara","dourada","morena","escura","pêssego","bronzeada"};
        string[] hairs={"preto","castanho","loiro","prateado","azul-escuro","vinho","verde-azulado","violeta"};
        string[] eyeNames={"azuis","verdes","violetas","âmbar","ciano","rubros"};
        string[] styles={"curto em mechas",female?"em mechas até os ombros":"em corte médio assimétrico","curto com topete lateral","médio e volumoso","preso em cauda","preso em coque alto","com trança lateral","em duas caudas curtas","curto arrepiado","longo em camadas"};
        string[] faces={"oval","estreito","quadrado","de maçãs largas","anguloso","arredondado"};
        string[] builds={"equilibrado","esguio","musculoso"};
        string shell=ModularCharacterView.ArmorSlot(armor);
        string torso=shell=="ArmorLight"?"proteção leve de couro sobre camisa":shell=="ArmorMedium"?"proteção média de lâminas metálicas e couro":shell=="ArmorHeavy"?"armadura pesada de placas":top>=0&&top<TopNames.Length?TopNames[top]:"traje adicional "+top;
        bool fittedLegs=shell=="ArmorMedium"||shell=="ArmorHeavy";
        string hairStyle=hair>=0&&hair<styles.Length?styles[hair]:"em estilo adicional "+hair;
        string faceStyle=face>=0&&face<faces.Length?faces[face]:"adicional "+face;
        string lower=fittedLegs?BottomNames[0]:bottom>=0&&bottom<BottomNames.Length?BottomNames[bottom]:"inferior adicional "+bottom;
        string footwear=fittedLegs?BootNames[0]:boots>=0&&boots<BootNames.Length?BootNames[boots]:"botas adicionais "+boots;
        var authored=appearancePreset;
        if(authored!=null){
            if(hair==authored.hair)hairStyle=authored.hairName;
            if(face==authored.faceEven)faceStyle=authored.faceEvenName;
            if(face==authored.faceOdd)faceStyle=authored.faceOddName;
            if(shell==null&&top==authored.top)torso=authored.topName;
            if(shell=="ArmorLight")torso=authored.armorLightName;
            if(!fittedLegs&&bottom==authored.bottom)lower=authored.bottomName;
            if(!fittedLegs&&boots==authored.boots)footwear=authored.bootsName;
        }
        return "Pele "+skins[skinIndex]+", cabelo "+hairs[hairIndex]+" "+hairStyle+", olhos "+eyeNames[eyeIndex]+". Rosto "+faceStyle+"; porte "+builds[bodyShape]+"; "+torso+", "+lower+" e "+footwear+".";
    }
    public static readonly string[] TopNames={"camisa e colete","túnica partida","sobreveste civil","avental de linho","avental de couro","gola de viajante","gibão de batedor","túnica com manto","sobreveste militar","gibão com capuz recolhido","casaco de expedição","sobreveste com manto"};
    public static readonly string[] BottomNames={"calças ajustadas","calças com cintas","calças com joelheiras","calções amplos","calções com cintas","calças reforçadas"};
    public static readonly string[] BootNames={"botas curtas","botas de cano alto","botas com biqueira"};
}
