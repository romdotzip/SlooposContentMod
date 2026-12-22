using System;
using System.IO;
using System.Reflection;
using HarmonyLib;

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
		private static string rootDir;

		// This function is run before all mods are finished loading.
		protected override void OnPreInitialize()
		{
			base.OnPreInitialize();
			rootDir = configuration.directory;
			AppDomain.CurrentDomain.AssemblyResolve += ResolveLocal;
		}

		// This function is run after all mods are loaded.
		protected override void OnPostInitialize()
		{
			Teams.core.teams.Add(new Team("Open-backs", GetPath("Hats/openbackheadphones/Open-back Headphones"), false, false, new Vec2()));
			
			Harmony h = new Harmony("slooposcontentmod");
			h.PatchAll(Assembly.GetExecutingAssembly());
		}
		
		private static Assembly ResolveLocal(object sender, ResolveEventArgs args)
		{
			string simpleName = new AssemblyName(args.Name).Name;
			string path = Path.Combine(rootDir, simpleName + ".dll");
			if (File.Exists(path)) return Assembly.LoadFrom(path);
				return null;
		}

		[HarmonyPatch(typeof(HatSelector), "ConfirmTeamSelection")]
		public static class ConfirmTeamSelectionPatch
		{
			private static void Postfix(HatSelector __instance)
			{
				Team team = __instance.profile.team;
				ProfileBox2 box = __instance.box;
			    if (team == Teams.GetTeam("Open-backs"))
			    {
			        Hat equipment = box.duck.GetEquipment(typeof (Hat)) as Hat;
			        Hat hat = new OpenbackHeadphonesTeamHat(0.0f, 0.0f, team, box.duck.profile);
			        Level.Add(hat);
			        box.duck.Equip(hat, false);
			        box.duck.Fondle(hat);
			        if (__instance.hat != null)
			          Level.Remove(__instance.hat);
			        __instance.hat = hat;
			        if (equipment != null)
			        {
			          Level.Remove(equipment);
			          if (Network.isActive)
			            Send.Message(new NMUnequip(box.duck, equipment), NetMessagePriority.ReliableOrdered);
			        }
			        if (Network.isActive)
			          Send.Message(new NMEquip(box.duck, __instance.hat), NetMessagePriority.ReliableOrdered);
			    }
			}
		}
	}
}
