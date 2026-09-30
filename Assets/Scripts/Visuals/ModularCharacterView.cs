using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// Presentation only. Never writes campaign data, damage, navigation or RNG.
public sealed class ModularCharacterView : MonoBehaviour
{
    public CharacterVisualProfile Profile { get; private set; }
    public Transform Model { get; private set; }
    public string CurrentMotion { get; private set; }="Idle";
    public bool IsWalking { get; private set; }
    public int PoseUpdates { get; private set; }
    public HeroWeapon VisibleWeapon { get; private set; }
    public Transform MainGrip { get; private set; }
    public bool IsMounted { get; private set; }
    public bool BaseWorking { get; set; }
    ModularCharacterDefinition kit;
    HeroInstance hero;CombatUnit unit;
    readonly Dictionary<string,Transform> bones=new Dictionary<string,Transform>();
    readonly Dictionary<string,AnimationClip> clips=new Dictionary<string,AnimationClip>();
    Renderer[] modules;
    MaterialPropertyBlock palette;
    GameObject main,off;
    Transform mainMesh,offMesh;
    Transform rightGrip,leftGrip;
    Quaternion rightBind,leftBind;
    LODGroup lod;
    HeroWeapon previousWeapon,previousOffhand;HeroArmor previousArmor;bool previousCargo,hasEquipmentState;
    string previousEquipmentId;float previousRust;
    GameObject legacyCompatibility;
    Vector3 previous;float movedAt=-10,poseStarted,lastClock,refreshAt;
    int layer;
    HeroRace race;
    bool initialized;
    static readonly string[] FingerNames={"Index","Middle","Ring","Little"};
    readonly Transform[] rightFingers=new Transform[8],leftFingers=new Transform[8];
    Transform[] poseBones;
    Quaternion[] transitionRotations;
    Vector3[] transitionPositions;
    Quaternion rightEquipmentRotation,leftEquipmentRotation;
    float transitionClock=-10,locomotionClock,movementSpeed,attackUntil,hitUntil,lastAttackSignal,lastHitSignal;
    ModularFootPlacement feet;
    public void Initialize(ModularCharacterDefinition definition,CharacterVisualProfile profile,int renderLayer,HeroRace characterRace=HeroRace.Human,bool mounted=false)
    {
        kit=definition;Profile=profile;layer=renderLayer;race=characterRace;IsMounted=mounted;
        var prefab=mounted&&characterRace==HeroRace.Human?(profile.female?kit.riderFemale:kit.riderMale):
            characterRace==HeroRace.Dwarf?(profile.female?kit.dwarfFemale:kit.dwarfMale):
            characterRace==HeroRace.Fae?(profile.female?kit.faeFemale:kit.faeMale):
            characterRace==HeroRace.Sylvan?(profile.female?kit.sylvanFemale:kit.sylvanMale):
            characterRace==HeroRace.Beastkin?(profile.female?kit.beastkinFemale:kit.beastkinMale):
            characterRace==HeroRace.Draconid?(profile.female?kit.draconidFemale:kit.draconidMale):
            characterRace==HeroRace.Revenant?(profile.female?kit.revenantFemale:kit.revenantMale):
            characterRace==HeroRace.Demonkin?(profile.female?kit.demonkinFemale:kit.demonkinMale):
            (profile.female?kit.female:kit.male);
        Model=Instantiate(prefab,transform,false).transform;
        Model.name="Model";
        // FBX conversion mirrors Blender X and maps its -Y face to Unity +Z.
        Model.localRotation=Quaternion.Euler(0,180,0);
        Model.localScale=new Vector3(profile.width,profile.height,profile.width)*kit.worldScale;
        foreach(var t in Model.GetComponentsInChildren<Transform>(true)){t.gameObject.layer=layer;bones[t.name]=t;}
        if(mounted)
        {
            // Share the authored saddle anchor across all species and body sizes.
            float hipsHeight=transform.InverseTransformPoint(bones["Hips"].position).y;
            Model.localPosition+=Vector3.up*(1.29f-hipsHeight);
        }
        poseBones=Model.GetComponentsInChildren<Transform>(true);
        transitionRotations=new Quaternion[poseBones.Length];transitionPositions=new Vector3[poseBones.Length];
        for(int i=0;i<4;i++)
        {
            rightFingers[i*2]=bones["Right"+FingerNames[i]+"Proximal"];rightFingers[i*2+1]=bones["Right"+FingerNames[i]+"Distal"];
            leftFingers[i*2]=bones["Left"+FingerNames[i]+"Proximal"];leftFingers[i*2+1]=bones["Left"+FingerNames[i]+"Distal"];
        }
        foreach(var c in kit.motions)if(c!=null)clips[c.name]=c;
        modules=Model.GetComponentsInChildren<Renderer>(true);
        palette=new MaterialPropertyBlock();palette.SetColor("_Skin",profile.skin);palette.SetColor("_Hair",profile.hairColor);palette.SetColor("_Cloth",profile.cloth);palette.SetColor("_Eyes",profile.eyes);
        foreach(var r in modules)
        {
            r.enabled=true;r.sharedMaterial=kit.surface;r.SetPropertyBlock(palette);r.shadowCastingMode=ShadowCastingMode.On;
            if(r is SkinnedMeshRenderer skin){
                skin.forceMatrixRecalculationPerRender=true;skin.updateWhenOffscreen=true;
                for(int shape=0;shape<skin.sharedMesh.blendShapeCount;shape++){
                    string name=skin.sharedMesh.GetBlendShapeName(shape);
                    skin.SetBlendShapeWeight(shape,(profile.bodyShape==1&&name.EndsWith("Slender")||profile.bodyShape==2&&name.EndsWith("Powerful"))?100:0);
                }
            }
        }
        rightGrip=Socket("RightHand","Hand.R",new Vector3(-.357f,.900f,.095f));
        leftGrip=Socket("LeftHand","Hand.L",new Vector3(.357f,.900f,.095f));
        rightBind=rightGrip.localRotation;leftBind=leftGrip.localRotation;
        rightEquipmentRotation=rightBind;leftEquipmentRotation=leftBind;
        Socket("LeftLowerArm","Shield",new Vector3(.338f,1.03f,.09f));
        Socket("Chest","Back",new Vector3(0,1.31f,-.14f));Socket("Hips","Waist",new Vector3(.15f,1.03f,.01f));
        Socket("Hips","StoredWeapon",new Vector3(-.15f,1.05f,-.04f));Socket("Hips","Bag",new Vector3(-.16f,.98f,.04f));Socket("Hips","Consumables",new Vector3(.15f,.98f,.06f));
        Socket("Chest","Armor",new Vector3(0,1.35f,.12f));Socket("Head","Accessory",new Vector3(0,1.77f,0));
        lod=Model.GetComponent<LODGroup>();if(lod==null)lod=Model.gameObject.AddComponent<LODGroup>();lod.fadeMode=LODFadeMode.None;
        previous=transform.position;initialized=true;ConfigureModules(HeroArmor.None,false);
        if(!mounted)feet=new ModularFootPlacement(transform,Model,bones);
        Sample("Idle",0);
    }
    Transform Socket(string bone,string name,Vector3 modelPosition)
    {
        if(!bones.TryGetValue(bone,out var parent))throw new InvalidOperationException("Missing rig bone: "+bone);
        var t=new GameObject("Socket."+name).transform;t.gameObject.layer=layer;t.SetParent(parent,false);
        t.position=Model.TransformPoint(modelPosition);t.rotation=Model.rotation;return t;
    }
    public void Bind(HeroInstance person,CombatUnit combat){hero=person;unit=combat;RefreshEquipment(true);}
    public void RefreshEquipment(bool force=false)
    {
        if(!initialized)return;
        var weapon=hero!=null?hero.weapon:unit!=null?(unit.fightingUnarmed?HeroWeapon.None:unit.weaponBroken?HeroWeapon.Dagger:unit.usingRustyWeapon||unit.weapon==HeroWeapon.None?HeroWeapon.Sword:unit.weapon):HeroWeapon.None;
        var offhand=hero!=null?hero.offHandWeapon:unit!=null?unit.offHandWeapon:HeroWeapon.None;
        var armor=hero!=null?hero.armor:unit!=null?unit.armor:HeroArmor.None;
        bool cargo=hero!=null?!string.IsNullOrEmpty(hero.equippedCargoId)||!string.IsNullOrEmpty(hero.equippedConsumableId):unit!=null&&!string.IsNullOrEmpty(unit.consumableId);
        string equipmentId=hero!=null?hero.equippedMainHandId:unit!=null?unit.mainEquipmentId:"";
        float rust=unit!=null?(unit.usingRustyWeapon?.85f:unit.weaponRust/100f):0;
        if(hero!=null&&!string.IsNullOrEmpty(equipmentId)){var item=EquipmentGachaRules.Find(GameSaveService.Current,equipmentId);if(item!=null)rust=item.rust/100f;}
        if(!force&&hasEquipmentState&&previousWeapon==weapon&&previousOffhand==offhand&&previousArmor==armor&&previousCargo==cargo&&previousEquipmentId==equipmentId&&Mathf.Approximately(previousRust,rust))return;
        hasEquipmentState=true;previousWeapon=weapon;previousOffhand=offhand;previousArmor=armor;previousCargo=cargo;previousEquipmentId=equipmentId;previousRust=rust;
        DisposeVisual(legacyCompatibility);legacyCompatibility=null;
        bool supported=ModularCharacterFactory.Supports(race,weapon,offhand,IsMounted);
        Model.gameObject.SetActive(supported);
        if(IsMounted){var mount=GetComponentInChildren<ModularMountVisual>(true);if(mount!=null)mount.gameObject.SetActive(supported);}
        if(!supported)
        {
            bool prior=ModularCharacterFactory.UseLegacyForComparison;
            try {ModularCharacterFactory.UseLegacyForComparison=true;legacyCompatibility=hero!=null?ProceduralAvatarFactory.Build(hero,transform,layer):ProceduralAvatarFactory.Build(unit,transform,layer);}
            finally {ModularCharacterFactory.UseLegacyForComparison=prior;}
            return;
        }
        ConfigureModules(armor,cargo);
        DisposeVisual(main);DisposeVisual(off);
        rightEquipmentRotation=rightBind;leftEquipmentRotation=leftBind;
        VisibleWeapon=weapon;
        main=MakeWeapon(weapon,weapon==HeroWeapon.Bow||EquipmentTaxonomyRules.Family(weapon)==WeaponFamily.Bow?leftGrip:rightGrip);
        mainMesh=main!=null?main.GetComponentInChildren<MeshFilter>()?.transform:null;
        MainGrip=main==null?null:main.transform.parent;
        off=MakeWeapon(offhand,leftGrip);
        offMesh=off!=null?off.GetComponentInChildren<MeshFilter>()?.transform:null;
        palette.SetFloat("_Rust",0);palette.SetFloat("_Glow",unit!=null&&(int)unit.equipmentRank>=5?.7f:0);
        foreach(var r in modules)r.SetPropertyBlock(palette);
        palette.SetFloat("_Rust",rust);
        if(main!=null)foreach(var r in main.GetComponentsInChildren<Renderer>(true))r.SetPropertyBlock(palette);
    }
    static void DisposeVisual(GameObject go){if(go==null)return;go.SetActive(false);if(Application.isPlaying)Destroy(go);else DestroyImmediate(go);}
    GameObject MakeWeapon(HeroWeapon weapon,Transform grip)
    {
        if(weapon==HeroWeapon.None)return null;
        var family=EquipmentTaxonomyRules.Family(weapon);
        var prefab=weapon==HeroWeapon.Pistol?kit.pistol:weapon==HeroWeapon.Musket?kit.musket:weapon==HeroWeapon.Rifle?kit.rifle:weapon==HeroWeapon.Chakram?kit.chakram:
            family==WeaponFamily.Bow?kit.bow:family==WeaponFamily.Crossbow?kit.crossbow:family==WeaponFamily.Staff?kit.staff:family==WeaponFamily.Shield?kit.shield:family==WeaponFamily.Polearm?kit.spear:family==WeaponFamily.Axe?kit.axe:family==WeaponFamily.Impact?kit.hammer:kit.blade;
        var go=Instantiate(prefab,grip,false);go.name="Equipped."+weapon;
        // Socket rotates in bind space; the mesh's FBX correction stays intact.
        // A blade handle crosses the knuckles, with its guard/tip on the
        // index/thumb side. The opposite sign produced a reverse (icepick)
        // grip in every normal sword pose. Do not mirror the hand mesh.
        grip.localRotation=(grip==rightGrip?rightBind:leftBind)*Quaternion.Euler(0,0,
            IsCrossPalm(family)?(grip==rightGrip?-90:90):0);
        if(grip==rightGrip)rightEquipmentRotation=grip.localRotation;else leftEquipmentRotation=grip.localRotation;
        go.transform.localScale=Vector3.one*(family==WeaponFamily.Dagger?.52f:weapon==HeroWeapon.ShortSword?.73f:1);
        // FBX mesh origins are authoring origins, not always the center of the
        // physical handle. Align the handle to the palm, not the sword guard.
        Vector3 handle=family==WeaponFamily.Sword||family==WeaponFamily.Dagger?new Vector3(0,0,-.070f):
            family==WeaponFamily.Bow?new Vector3(0,-.08f,0):family==WeaponFamily.Crossbow?new Vector3(0,.05f,-.05f):
            family==WeaponFamily.Shield?new Vector3(0,.085f,0):Vector3.zero;
        go.transform.localPosition=-(go.transform.localRotation*Vector3.Scale(handle,go.transform.localScale));
        foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=layer;
        foreach(var r in go.GetComponentsInChildren<Renderer>(true)){r.sharedMaterial=kit.surface;r.SetPropertyBlock(palette);}
        return go;
    }
    void ConfigureModules(HeroArmor armor,bool cargo)
    {
        string armorSlot=ArmorSlot(armor);
        // Armor uses a fitted lining, avoiding apron/cowl/mantle intersections.
        string top=armorSlot==null?"Top"+Profile.top:"TopLining";
        int bottom=armorSlot=="ArmorMedium"||armorSlot=="ArmorHeavy"?0:Profile.bottom;
        int boots=armorSlot=="ArmorMedium"||armorSlot=="ArmorHeavy"?0:Profile.boots;
        var levels=new List<Renderer>[] {new List<Renderer>(),new List<Renderer>(),new List<Renderer>()};
        foreach(var r in modules)
        {
            string n=r.name;int index=n.EndsWith("LOD1")?1:n.EndsWith("LOD2")?2:0;
            bool on=n.StartsWith("Body")||n.StartsWith("Face"+Profile.face+"_")||n.StartsWith("Hair"+Profile.hair+"_")||n.StartsWith(top+"_")||n.StartsWith("Bottom"+bottom+"_")||n.StartsWith("Boots"+boots+"_")||n.StartsWith("Belt_")||armorSlot!=null&&n.StartsWith(armorSlot+"_")||n.StartsWith("Cargo")&&cargo||race==HeroRace.Dwarf&&n.StartsWith("DwarfHeadDetail_")||race==HeroRace.Fae&&n.StartsWith("FaeWings_")||race==HeroRace.Sylvan&&n.StartsWith("SylvanEars_")||race==HeroRace.Beastkin&&n.StartsWith("BeastkinTraits_")||race==HeroRace.Draconid&&n.StartsWith("DraconidTraits_")||race==HeroRace.Revenant&&n.StartsWith("RevenantTraits_")||race==HeroRace.Demonkin&&n.StartsWith("DemonkinTraits_")||IsMounted&&n.StartsWith("RiderGuards_");
            r.gameObject.SetActive(on);if(on)levels[index].Add(r);
        }
        lod.SetLODs(new[]{new LOD(.24f,levels[0].ToArray()),new LOD(.10f,levels[1].ToArray()),new LOD(.025f,levels[2].ToArray())});lod.RecalculateBounds();
    }
    public static string ArmorSlot(HeroArmor armor)
    {
        var f=EquipmentTaxonomyRules.Family(armor);
        if(f==ArmorFamily.None||f==ArmorFamily.Cloth||f==ArmorFamily.Arcane)return null;
        if(f==ArmorFamily.Leather||f==ArmorFamily.Padded)return "ArmorLight";
        if(f==ArmorFamily.Plate||f==ArmorFamily.Samurai)return "ArmorHeavy";
        return "ArmorMedium";
    }
    static bool IsCrossPalm(WeaponFamily f)=>f==WeaponFamily.Sword||f==WeaponFamily.Dagger||f==WeaponFamily.Axe||f==WeaponFamily.Impact||f==WeaponFamily.Polearm;
    public static string AttackMotion(WeaponFamily f)=>f==WeaponFamily.Bow?"Bow":f==WeaponFamily.Crossbow||f==WeaponFamily.Firearm?"Crossbow":f==WeaponFamily.Staff?"Cast":f==WeaponFamily.Polearm?"Thrust":f==WeaponFamily.Axe?"Chop":f==WeaponFamily.Impact?"Smash":"Slash";
    public void Apply(CombatUnit state,float clock)
    {
        if(!initialized)return;
        Vector3 delta=transform.position-previous;previous=transform.position;
        float elapsed=Mathf.Clamp(clock-lastClock,.001f,.1f);
        movementSpeed=Mathf.Lerp(movementSpeed,delta.magnitude/elapsed,1-Mathf.Exp(-elapsed*12));
        if(delta.sqrMagnitude>.00002f)movedAt=clock;
        IsWalking=clock-movedAt<.13f;
        if(clock>refreshAt){refreshAt=clock+.15f;RefreshEquipment();}
        if(legacyCompatibility!=null){legacyCompatibility.GetComponent<ProceduralAvatarMotion>()?.Apply(state,clock);lastClock=clock;return;}
        var f=EquipmentTaxonomyRules.Family(VisibleWeapon);
        if(state!=null){
            string attackMotion=AttackMotion(f);
            if(state.attackEffect>lastAttackSignal+.015f)attackUntil=clock+(clips.TryGetValue(attackMotion,out var attackClip)?attackClip.length:.70f);
            if(state.flash>lastHitSignal+.015f)hitUntil=clock+(clips.TryGetValue("Hit",out var hitClip)?hitClip.length:.28f);
            lastAttackSignal=state.attackEffect;lastHitSignal=state.flash;
        }
        string desired=state!=null&&state.hp<=0?"Death":clock<hitUntil?"Hit":clock<attackUntil?AttackMotion(f):state!=null&&state.guardTime>0?"Guard":IsWalking?(movementSpeed>3.3f?"Run":"Walk"):BaseWorking?"Work":"Idle";
        if(CurrentMotion!=desired){
            for(int i=0;i<poseBones.Length;i++){transitionRotations[i]=poseBones[i].localRotation;transitionPositions[i]=poseBones[i].localPosition;}
            transitionClock=clock;CurrentMotion=desired;poseStarted=clock;
        }
        bool locomotion=desired=="Walk"||desired=="Run";
        if(locomotion)locomotionClock+=elapsed*Mathf.Clamp(movementSpeed/(desired=="Run"?3.5f:1.8f),.65f,1.65f);
        Sample(desired,locomotion?locomotionClock:clock-poseStarted);
        float blend=Mathf.SmoothStep(0,1,Mathf.Clamp01((clock-transitionClock)/.16f));
        if(blend<1)for(int i=0;i<poseBones.Length;i++){
            poseBones[i].localRotation=Quaternion.Slerp(transitionRotations[i],poseBones[i].localRotation,blend);
            poseBones[i].localPosition=Vector3.Lerp(transitionPositions[i],poseBones[i].localPosition,blend);
        }
        if(IsMounted&&desired!="Death")SeatPose();
        // Reproject tool grips after the transition, otherwise the wrist can
        // point the axe poll into the strike while the body is blending.
        SolveToolGrip(desired,clock-poseStarted);
        feet?.Solve(desired);
        lastClock=clock;PoseUpdates++;
    }
    public void Sample(string motion,float seconds)
    {
        if(!clips.TryGetValue(motion,out var clip))return;
        float t=motion=="Death"?Mathf.Min(seconds,clip.length):Mathf.Repeat(seconds,Mathf.Max(.01f,clip.length));
        clip.SampleAnimation(Model.gameObject,t);CurrentMotion=motion;
        rightGrip.localRotation=rightEquipmentRotation;leftGrip.localRotation=leftEquipmentRotation;
        if(main!=null && motion!="Death" && motion!="Hit")
        {
            var family=EquipmentTaxonomyRules.Family(VisibleWeapon);
            if(motion=="Bow")
            {
                GripPose("Left",leftGrip,new Vector3(.11f,1.39f,.57f));
                GripPose("Right",rightGrip,new Vector3(.11f,1.39f,.35f));
                leftGrip.rotation=Model.rotation;
            }
            else if(motion=="Crossbow")
            {
                GripPose("Right",rightGrip,new Vector3(-.13f,1.31f,.30f));rightGrip.rotation=Model.rotation;
                GripPose("Left",leftGrip,new Vector3(-.13f,1.345f,.58f));
            }
            else if(family==WeaponFamily.Staff && motion=="Cast")
            {
                GripPose("Right",rightGrip,new Vector3(-.28f,1.21f,.24f));rightGrip.rotation=Model.rotation;
                GripPose("Left",leftGrip,new Vector3(-.26f,1.49f,.24f));
            }
        }
        // Close the hand around the grip, instead of leaving a weapon floating
        // through an open palm. Finger bones remain part of the common skeleton.
        bool bowGrip=main!=null&&EquipmentTaxonomyRules.Family(VisibleWeapon)==WeaponFamily.Bow;
        bool supportGrip=main!=null&&(motion=="Crossbow"||motion=="Cast"&&EquipmentTaxonomyRules.Family(VisibleWeapon)==WeaponFamily.Staff||EquipmentTaxonomyRules.Family(VisibleWeapon)==WeaponFamily.Polearm);
        CurlHand("Right",main!=null);CurlHand("Left",off!=null||bowGrip||supportGrip);
        if(main!=null&&EquipmentTaxonomyRules.Family(VisibleWeapon)==WeaponFamily.Polearm&&motion!="Death"&&motion!="Hit")
        {
            float thrust=motion=="Thrust"?Mathf.Sin(Mathf.Clamp01(t/clip.length)*Mathf.PI):0;
            Vector3 rearPalm=new Vector3(-.06f,1.36f,.15f+thrust*.08f);
            GripPose("Right",rightGrip,rearPalm);
            var hand=bones["RightHand"];
            var mesh=mainMesh;
            Vector3 shaft=mesh.TransformDirection(Vector3.forward);
            hand.rotation=Quaternion.FromToRotation(shaft,Model.TransformDirection(new Vector3(0,.12f,1)).normalized)*hand.rotation;
            MovePalm("Right",rightGrip,Model.TransformPoint(rearPalm));
            if(off==null){
                Vector3 support=mesh.TransformPoint(0,0,.18f);
                GripPose("Left",leftGrip,Model.InverseTransformPoint(support));
                var left=bones["LeftHand"];
                Vector3 knuckles=bones["LeftIndexProximal"].position-bones["LeftLittleProximal"].position;
                left.rotation=Quaternion.FromToRotation(knuckles,mesh.TransformDirection(Vector3.forward))*left.rotation;
                MovePalm("Left",leftGrip,support);
            }
        }
        SolveToolGrip(motion,seconds);
        if(IsMounted&&motion!="Death")SeatPose();
        feet?.Solve(motion);
    }
    void SeatPose()
    {
        // The upper body keeps the weapon clip; only legs reach the stirrups.
        for(int i=0;i<2;i++)
        {
            string side=i==0?"Left":"Right";float sign=i==0?1:-1;
            var upper=bones[side+"UpperLeg"];var lower=bones[side+"LowerLeg"];var foot=bones[side+"Foot"];
            Vector3 target=transform.TransformPoint(new Vector3(sign*.42f,.58f,.04f));
            Vector3 knee=transform.TransformPoint(new Vector3(sign*.39f,1.07f,.31f));
            TwoBone(upper,lower,foot,target,knee);
            foot.rotation=Model.rotation;
        }
    }
    void SolveToolGrip(string motion,float seconds)
    {
        if(motion=="Death"||motion=="Hit")return;
        SolveToolHand("Right",rightGrip,mainMesh,EquipmentTaxonomyRules.Family(VisibleWeapon),motion,seconds,true);
        SolveToolHand("Left",leftGrip,offMesh,EquipmentTaxonomyRules.Family(previousOffhand),motion,seconds,false);
    }
    void SolveToolHand(string side,Transform grip,Transform mesh,WeaponFamily family,string motion,float seconds,bool attacking)
    {
        if(mesh==null)return;
        if(family!=WeaponFamily.Axe&&family!=WeaponFamily.Impact)return;
        bool striking=attacking&&motion==AttackMotion(family);
        float phase=striking&&clips.TryGetValue(motion,out var clip)?Mathf.Repeat(seconds,clip.length)/clip.length:0;
        // An asymmetric axe must lead with its +X cutting edge, not its poll
        // or the broad face. Author the swing in the shaft/edge plane. Rotating
        // just the prefab 180 degrees would still leave a sideways hammering hit.
        float lift=ToolCurve(phase,0,.32f,.55f,.74f,1,0,1,.40f,-.18f,0);
        float reach=ToolCurve(phase,0,.32f,.55f,.74f,1,0,-.18f,1,.65f,0);
        float angle=ToolCurve(phase,0,.32f,.55f,.74f,1,18,-62,78,132,18)*Mathf.Deg2Rad;
        Vector3 palm=new Vector3(side=="Right"?-.29f:.29f,1.13f+lift*.59f,.22f+reach*.24f);
        GripPose(side,grip,palm);
        Vector3 shaft=new Vector3(0,Mathf.Cos(angle),Mathf.Sin(angle));
        Vector3 edge=new Vector3(0,-Mathf.Sin(angle),Mathf.Cos(angle));
        var desired=Quaternion.LookRotation(Model.TransformDirection(shaft),Model.TransformDirection(Vector3.Cross(shaft,edge)));
        var hand=bones[side+"Hand"];
        hand.rotation=desired*Quaternion.Inverse(mesh.rotation)*hand.rotation;
        MovePalm(side,grip,Model.TransformPoint(palm));
    }
    static float ToolCurve(float t,float a,float b,float c,float d,float e,float va,float vb,float vc,float vd,float ve)
    {
        if(t<b)return Mathf.Lerp(va,vb,Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t)));
        if(t<c)return Mathf.Lerp(vb,vc,Mathf.SmoothStep(0,1,Mathf.InverseLerp(b,c,t)));
        if(t<d)return Mathf.Lerp(vc,vd,Mathf.SmoothStep(0,1,Mathf.InverseLerp(c,d,t)));
        return Mathf.Lerp(vd,ve,Mathf.SmoothStep(0,1,Mathf.InverseLerp(d,e,t)));
    }
    void GripPose(string side,Transform grip,Vector3 target)
    {
        var hand=bones[side+"Hand"];
        // Restore bind-space wrist orientation before solving, so palm offset
        // is measured in the same space used by the weapon's physical grip.
        hand.rotation=Model.rotation*Quaternion.Inverse(side=="Right"?rightBind:leftBind);
        Vector3 handTarget=Model.TransformPoint(target)-(grip.position-hand.position);
        TwoBone(bones[side+"UpperArm"],bones[side+"LowerArm"],hand,handTarget,Model.TransformPoint(new Vector3(side=="Right"?-.7f:.7f,1.12f,.08f)));
        hand.rotation=Model.rotation*Quaternion.Inverse(side=="Right"?rightBind:leftBind);
    }
    void MovePalm(string side,Transform grip,Vector3 target)
    {
        var hand=bones[side+"Hand"];var rotation=hand.rotation;
        // Body width/height are non-uniform. Reproject the palm offset after
        // rotating the chain; a single world-space solve leaves a visible gap.
        for(int pass=0;pass<6;pass++){
            if((target-grip.position).sqrMagnitude<.000001f)break;
            TwoBone(bones[side+"UpperArm"],bones[side+"LowerArm"],hand,hand.position+target-grip.position,Model.TransformPoint(new Vector3(side=="Right"?-.7f:.7f,1.05f,.02f)));
            hand.rotation=rotation;
        }
    }
    public static void TwoBone(Transform upper,Transform lower,Transform end,Vector3 target,Vector3 pole)
    {
        float a=Vector3.Distance(upper.position,lower.position),b=Vector3.Distance(lower.position,end.position);
        Vector3 ray=target-upper.position;float d=Mathf.Clamp(ray.magnitude,.005f,a+b-.0001f);Vector3 axis=ray.normalized;
        Vector3 bend=Vector3.ProjectOnPlane(pole-upper.position,axis).normalized;
        float adjacent=Mathf.Clamp((a*a+d*d-b*b)/(2*d),-a,a);
        Vector3 elbow=upper.position+axis*adjacent+bend*Mathf.Sqrt(Mathf.Max(0,a*a-adjacent*adjacent));
        upper.rotation=Quaternion.FromToRotation(lower.position-upper.position,elbow-upper.position)*upper.rotation;
        lower.rotation=Quaternion.FromToRotation(end.position-lower.position,target-lower.position)*lower.rotation;
    }
    void CurlHand(string side,bool holding)
    {
        var fingers=side=="Right"?rightFingers:leftFingers;
        var family=EquipmentTaxonomyRules.Family(side=="Right"?VisibleWeapon:previousOffhand);
        if(holding&&IsCrossPalm(family))
            // Neutral sword wrist: point along the character's forward axis,
            // not inward across the torso after correcting the reverse grip.
            bones[side+"Hand"].localRotation*=Quaternion.Euler(0,side=="Right"?90:-90,0);
        // Imported joint X is mirrored relative to the apparent palm normal:
        // negative flexion wraps around the handle; positive hyperextends it.
        bool thick=family==WeaponFamily.Axe||family==WeaponFamily.Impact||family==WeaponFamily.Polearm;
        for(int i=0;i<fingers.Length;i++)fingers[i].localRotation*=Quaternion.Euler(holding?(i%2==0?(thick?-65:-60):(thick?-82:-78)):(i%2==0?-8-i*.7f:-12),0,0);
        bones[side+"ThumbProximal"].localRotation*=Quaternion.Euler(holding?-24:-3,0,(side=="Right"?1:-1)*(holding?18:3));
        bones[side+"ThumbDistal"].localRotation*=Quaternion.Euler(holding?-24:0,0,0);
    }
    void Update(){if(initialized&&Time.unscaledTime-lastClock>.15f)Apply(unit,Time.unscaledTime);}
}
