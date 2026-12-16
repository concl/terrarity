using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrarityMod.Content.Items.Weapons
{
	public class SampleSword : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.DamageType = DamageClass.Melee;
			Item.damage = 1000;
			Item.knockBack = 8f;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = 0;
		}

		public override void AddRecipes()
		{
			// A cheap, station-free recipe makes this sample easy to test.
			CreateRecipe()
				.AddIngredient(ItemID.DirtBlock)
				.Register();
		}
	}
}
