using System;
using System.IO;

namespace CopyTool
{
	internal class Program
	{
		static void Main(string[] args)
		{
			string GameDirectory = "D:/SteamLibrary/steamapps/common/RedDeadRedemption2";

			string GameScriptDirectory = $"{GameDirectory}/RDR2Trainer";

			string ProjectBasePath = "../..";

			if (!Directory.Exists(GameScriptDirectory))
			{
				Directory.CreateDirectory(GameScriptDirectory);
			}

			bool gameRunning = false;

			if (!gameRunning)
			{
				try
				{
					File.Copy($"{ProjectBasePath}/Asi/bin/RDR2Trainer.asi", $"{GameDirectory}/RDR2Trainer.asi", true);
					Console.WriteLine("Copy RDR2Trainer.asi Success");
				}
				catch (Exception e)
				{
					Console.WriteLine(e.Message);
					Console.WriteLine(e.StackTrace);
				}


				try
				{
					File.Copy($"{ProjectBasePath}/Bridge/bin/RDR2TrainerBridge.dll", $"{GameDirectory}/RDR2TrainerBridge.dll", true);
					Console.WriteLine("Copy RDR2TrainerBridge.dll Success");
				}
				catch (Exception e)
				{
					Console.WriteLine(e.Message);
					Console.WriteLine(e.StackTrace);
				}
			}


			try
			{
				File.Copy($"{ProjectBasePath}/Bridge/bin/RDR2TrainerBridge.dll", $"{GameDirectory}/RDR2Trainer/RDR2TrainerBridge.dll", true);
				Console.WriteLine("Copy RDR2Trainer/RDR2TrainerBridge.dll Success");
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine(e.StackTrace);
			}

			try
			{
				File.Copy($"{ProjectBasePath}/ScriptUI/bin/RDR2TrainerScriptUI.dll", $"{GameDirectory}/RDR2Trainer/RDR2TrainerScriptUI.dll", true);
				Console.WriteLine("Copy RDR2Trainer/RDR2TrainerScriptUI.dll Success");
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine(e.StackTrace);
			}

			string[] scripts = [
				//"Player",
				//"Vehicle",
				//"Weapon",
				//"Time",
				//"Weather",
				//"Other",
			];

			try
			{
				for (int i = 0; i < scripts.Length; i++)
				{
					var script = scripts[i];
					File.Copy($"{ProjectBasePath}/{script}/bin/{script}.dll", $"{GameScriptDirectory}/Script{i}_{script}.TrainerScript", true);
					Console.WriteLine($"Copy RDR2Trainer/Script{i}_{script}.TrainerScript Success");
				}
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine(e.StackTrace);
			}
		}
	}
}
