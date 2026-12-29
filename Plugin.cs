using BepInEx;
using UCHPropLib;

namespace UCHFollowMine
{
    [BepInPlugin(Guid, "UCH Follow Mine", Version)]
    [BepInDependency(UCHPropLib.Plugin.Guid)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "tobias.uch.followmine";
        public const string Version = "1.0.0";

        private const float PixelsPerUnit = 256f;

        private void Awake()
        {
            FollowMine.IdleSprite = SpriteLoader.FromResource("mine_idle.png", PixelsPerUnit);
            FollowMine.ArmedSprite = SpriteLoader.FromResource("mine_armed.png", PixelsPerUnit);
            FollowMine.BlastSprite = SpriteLoader.FromResource("blast.png", PixelsPerUnit);

            PropLibrary.Register(new PropDefinition
            {
                Id = "tobias.followmine",
                Name = "Follow Mine",
                Template = "Spikey Ball",
                Behaviour = typeof(FollowMine),
                Sprite = FollowMine.IdleSprite,
                Rarity = Placeable.Rarity.Normal,
                ConfigurePrefab = FollowMine.Configure
            });
        }
    }
}
