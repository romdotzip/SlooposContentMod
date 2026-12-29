using System;
using System.IO;
using System.Reflection;
using HarmonyLib;

[assembly: AssemblyTitle("Sloopo's Content Mod")]
[assembly: AssemblyCompany("Sloopo Games")]
[assembly: AssemblyDescription("This is a content mod with a bunch of things I thought would make Duck Game even better than it is!")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace DuckGame.SlooposContentMod
{
	public class SlooposContentMod : Mod
	{
		public static string _rootDir;
		private MusicManager _musicManager;
		private HatManager _hatManager;
		private ArcadeManager _arcadeManager;

		// This function is run before all mods are finished loading.
		protected override void OnPreInitialize()
		{
			base.OnPreInitialize();
			_rootDir = configuration.directory;
			AppDomain.CurrentDomain.AssemblyResolve += ResolveLocal;
		}

		// This function is run after all mods are loaded.
		protected override void OnPostInitialize()
		{
			Logger.Log("Initialized SlooposContentMod", Logger.CallerInfo(GetType().Name, MethodBase.GetCurrentMethod().Name));
			
			_musicManager = new MusicManager(GetPath("music/"));
			_hatManager = new HatManager(GetPath("hats/"));
			_arcadeManager = new ArcadeManager(GetPath("arcade/"));
			
			Teams.core.teams.Add(new Team("Open-backs", GetPath("Hats/openbackheadphones/Open-back Headphones"), false, false, new Vec2()));
			
			// Init harmony patcher for overriding duck game functions
			Harmony h = new Harmony("slooposcontentmod");
			h.PatchAll(Assembly.GetExecutingAssembly());
		}
		
		// Update the in game assembly so it actually finds the mod references when loading
		private static Assembly ResolveLocal(object sender, ResolveEventArgs args)
		{
			string simpleName = new AssemblyName(args.Name).Name;
			string path = Path.Combine(_rootDir, simpleName + ".dll");
			if (File.Exists(path)) return Assembly.LoadFrom(path);
				return null;
		}

		
	}
}
