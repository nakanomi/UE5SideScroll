// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class SideScroll01 : ModuleRules
{
	public SideScroll01(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"SideScroll01",
			"SideScroll01/Variant_Platforming",
			"SideScroll01/Variant_Platforming/Animation",
			"SideScroll01/Variant_Combat",
			"SideScroll01/Variant_Combat/AI",
			"SideScroll01/Variant_Combat/Animation",
			"SideScroll01/Variant_Combat/Gameplay",
			"SideScroll01/Variant_Combat/Interfaces",
			"SideScroll01/Variant_Combat/UI",
			"SideScroll01/Variant_SideScrolling",
			"SideScroll01/Variant_SideScrolling/AI",
			"SideScroll01/Variant_SideScrolling/Gameplay",
			"SideScroll01/Variant_SideScrolling/Interfaces",
			"SideScroll01/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
