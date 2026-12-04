// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ObstacaleAssault : ModuleRules
{
	public ObstacaleAssault(ReadOnlyTargetRules Target) : base(Target)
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
			"ObstacaleAssault",
			"ObstacaleAssault/Variant_Platforming",
			"ObstacaleAssault/Variant_Platforming/Animation",
			"ObstacaleAssault/Variant_Combat",
			"ObstacaleAssault/Variant_Combat/AI",
			"ObstacaleAssault/Variant_Combat/Animation",
			"ObstacaleAssault/Variant_Combat/Gameplay",
			"ObstacaleAssault/Variant_Combat/Interfaces",
			"ObstacaleAssault/Variant_Combat/UI",
			"ObstacaleAssault/Variant_SideScrolling",
			"ObstacaleAssault/Variant_SideScrolling/AI",
			"ObstacaleAssault/Variant_SideScrolling/Gameplay",
			"ObstacaleAssault/Variant_SideScrolling/Interfaces",
			"ObstacaleAssault/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
