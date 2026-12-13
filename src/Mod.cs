using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

// The title of your mod, as displayed in menus
[assembly: AssemblyTitle("Sloopo's Content Mod")]
// The author of the mod
[assembly: AssemblyCompany("Sloopo Games")]
// The description of the mod
[assembly: AssemblyDescription("This is a content mod with a bunch of things I thought would make Duck Game even better than it is!")]
// The mod's version
[assembly: AssemblyVersion("1.0.0.0")]

namespace DuckGame.SlooposContentMod
{
    public class SlooposContentMod : Mod
    {
		// The mod's priority; this property controls the load order of the mod.
		public override Priority priority
		{
			get { return base.priority; }
		}

		// This function is run before all mods are finished loading.
		protected override void OnPreInitialize()
		{
			base.OnPreInitialize();
		}

		// This function is run after all mods are loaded.
		protected override void OnPostInitialize()
		{
			base.OnPostInitialize();
		}
	}
}
