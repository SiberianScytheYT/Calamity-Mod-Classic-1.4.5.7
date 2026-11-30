using CalRD.Items.Placeables.FurnitureOccult;
using Terraria;
using Terraria.ModLoader;
using WallTiles = CalRD.Walls;
using Terraria.ID;
namespace CalRD.Items.Placeables.Walls
{
    public class OccultStoneWall : ModItem
    {
        public override void SetStaticDefaults()
        {
        }

        public override void SetDefaults()
        {
            // Item.SetNameOverride("Otherworldly Stone Wall");
            Item.width = 12;
            Item.height = 12;
            Item.maxStack = 999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 7;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createWall = ModContent.WallType<WallTiles.OccultStoneWall>();
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(4);
            recipe.AddIngredient(ModContent.ItemType<OccultStone>());
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
