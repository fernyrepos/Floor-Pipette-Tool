using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace FloorPipetteTool
{
	[StaticConstructorOnStartup]
	public class Designator_FloorEyedropper : Designator
	{
		private static readonly Texture2D EyedropperTex = ContentFinder<Texture2D>.Get("UI/FloorPipetteGizmo");

		public Designator_FloorEyedropper()
		{
			defaultLabel = "FPT_SelectFloor".Translate();
			defaultDesc = "FPT_SelectFloorDesc".Translate();
			icon = EyedropperTex;
			useMouseIcon = true;
			hotKey = KeyBindingDefOf.Designator_Cancel;
		}

		public override AcceptanceReport CanDesignateCell(IntVec3 c)
		{
			if (!c.InBounds(Map) || c.Fogged(Map))
			{
				return false;
			}
			var terrain = c.GetTerrain(Map);
			if (terrain == null || terrain.designationCategory != DesignationCategoryDefOf.Floors)
			{
				return false;
			}
			var designator = BuildCopyCommandUtility.FindAllowedDesignator(terrain);
			return designator != null;
		}

		public override void DesignateSingleCell(IntVec3 c)
		{
			var terrain = c.GetTerrain(Map);
			if (terrain == null)
			{
				return;
			}
			var designator = BuildCopyCommandUtility.FindAllowedDesignator(terrain);
			if (designator != null)
			{
				soundSucceeded.PlayOneShotOnCamera();
				Find.DesignatorManager.Select(designator);
			}
		}

		public override void DrawMouseAttachments()
		{
			if (useMouseIcon)
			{
				string text = string.Empty;
				var cell = UI.MouseCell();
				if (cell.InBounds(Map))
				{
					var terrain = cell.GetTerrain(Map);
					if (terrain != null && terrain.designationCategory == DesignationCategoryDefOf.Floors)
					{
						text = "FPT_Grab".Translate() + ": " + terrain.label;
					}
					else
					{
						text = "FPT_MustSelectFloor".Translate();
					}
				}
				GenUI.DrawMouseAttachment(icon, text, iconAngle, iconOffset);
			}
		}

		public override void SelectedUpdate()
		{
			GenUI.RenderMouseoverBracket();
		}

		public override void RenderHighlight(List<IntVec3> dragCells)
		{
			DesignatorUtility.RenderHighlightOverSelectableThings(this, dragCells);
		}
	}
}
