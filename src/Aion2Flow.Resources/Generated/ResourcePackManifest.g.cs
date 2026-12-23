using Cloris.Aion2Flow.Resources.Catalog;

namespace Cloris.Aion2Flow.Resources.Generated;

internal static class ResourcePackManifest
{
    public static IReadOnlyList<ResourceSetDescriptor> Sets { get; } = Array.AsReadOnly<ResourceSetDescriptor>(
    [
        new("purple", "57b368d5de265efcb05e29b755f59fbac1f6fec8222331c36e19f9f2fbad4a22", "en-US", 29,
            new("Cloris.Aion2Flow.Resources.Packs.purple.shared.bin", 3056153, 5289781633087897462UL),
            [
                new("en-US", "Cloris.Aion2Flow.Resources.Packs.purple.en-US.bin", 718524, 12978031113931316392UL),
                new("ko-KR", "Cloris.Aion2Flow.Resources.Packs.purple.ko-KR.bin", 777250, 8930103185515767143UL),
                new("zh-TW", "Cloris.Aion2Flow.Resources.Packs.purple.zh-TW.bin", 726605, 5348495924077351186UL),
            ], SkillIconCatalog_purple.ResolveAssetName),
        new("steam", "353aca85e96232a1acf6d1019e664d5c16b07c69e6bba208f1b910eac44d571f", "en-US", 185,
            new("Cloris.Aion2Flow.Resources.Packs.steam.shared.bin", 2755116, 7958591566169001064UL),
            [
                new("de-DE", "Cloris.Aion2Flow.Resources.Packs.steam.de-DE.bin", 700591, 4623018964211078680UL),
                new("en-US", "Cloris.Aion2Flow.Resources.Packs.steam.en-US.bin", 641607, 18276772944277891233UL),
                new("es-ES", "Cloris.Aion2Flow.Resources.Packs.steam.es-ES.bin", 753400, 17490152788677203074UL),
                new("fr-FR", "Cloris.Aion2Flow.Resources.Packs.steam.fr-FR.bin", 744667, 1393853149843934645UL),
                new("ja-JP", "Cloris.Aion2Flow.Resources.Packs.steam.ja-JP.bin", 722863, 905790031470364618UL),
                new("ko-KR", "Cloris.Aion2Flow.Resources.Packs.steam.ko-KR.bin", 691266, 14644577293482927363UL),
                new("pt-BR", "Cloris.Aion2Flow.Resources.Packs.steam.pt-BR.bin", 743994, 16139040040960554363UL),
                new("ru-RU", "Cloris.Aion2Flow.Resources.Packs.steam.ru-RU.bin", 1078488, 3373304607000872360UL),
            ], SkillIconCatalog_steam.ResolveAssetName),
    ]);
}
