namespace LimbusWeapons
{
	public class HediffComp_EyeOfOdinOverheated : HediffComp
	{
		public HediffCompProperties_EyeOfOdinOverheated Props => (HediffCompProperties_EyeOfOdinOverheated)props;

		public override void CompPostPostRemoved()
		{
			base.CompPostPostRemoved();
			Hediff eye = HediffMaker.MakeHediff(Props.cooledHediff, Pawn, parent.Part);
			Pawn.health.AddHediff(eye);
		}
	}
}
