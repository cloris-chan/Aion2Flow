namespace Cloris.Aion2Flow.Resources.Catalog;

public enum SkillClientSkillType : byte
{
    Active = 1,
    Item = 2,
    Passive = 3,
    System = 4
}

public enum SkillClientSkillSubType : byte
{
    None = 0,
    Evade = 1,
    ForwardAttack = 2,
    Instant = 3,
    Toggle = 4
}

public enum SkillClientOverlapSkillType : byte
{
    None = 0,
    Parallel = 1
}

public enum SkillClientSkillDispositionType : byte
{
    Negative = 1,
    Positive = 2
}

public enum SkillClientSkillDamageType : byte
{
    None = 0,
    Magic = 1,
    Physic = 2
}

[System.Flags]
public enum SkillClientNeedMainWeaponType : int
{
    None = 0,
    Bow = 1,
    Dagger = 2,
    Gauntlet = 4,
    Greatsword = 8,
    Mace = 16,
    Magicbook = 32,
    Orb = 64,
    Shield = 128,
    Staff = 256,
    Sword = 512
}

public enum SkillClientTargetProcessType : byte
{
    Ground = 1,
    MainSelf = 2,
    MainTarget = 3,
    Self = 4
}

public enum SkillClientRotateType : byte
{
    None = 0,
    All = 1,
    Casting = 2,
    SkillStart = 3
}

public enum SkillClientAutoLoadType : byte
{
    None = 0,
    Stack = 1,
    Time = 2
}

public enum SkillClientProjectileTargetLocationType : byte
{
    None = 0,
    Casting = 1,
    ProjectileFire = 2,
    SkillStart = 3
}

public enum SkillClientHideSkillGauge : byte
{
    None = 0,
    All = 1
}

public enum SkillClientAttributeType : byte
{
    None = 0,
    Earth = 1,
    Fire = 2,
    Water = 3,
    Wind = 4
}

[System.Flags]
public enum SkillClientSkillCategoryType : int
{
    None = 0,
    Attack = 1,
    Buff = 2,
    Debuff = 4,
    Heal = 8,
    Spawn = 16
}

[System.Flags]
public enum SkillClientElementalSummonGroupType : int
{
    None = 0,
    Ancient = 1,
    Earth = 2,
    Fire = 4,
    Water = 8,
    Wind = 16
}

public enum SkillClientGroundType : byte
{
    None = 0,
    Direction = 1,
    Location = 2
}

public enum SkillClientGroundShapeType : byte
{
    None = 0,
    Circle = 1,
    Rectangle = 2
}

public enum SkillClientSkillAutoType : byte
{
    None = 0,
    Off = 1,
    On = 2
}

public enum SkillClientContextSkillSlotRegisterType : byte
{
    All = 1,
    FixSlot = 2
}
