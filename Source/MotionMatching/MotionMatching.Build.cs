// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class MotionMatching : ModuleRules
{
	public MotionMatching(ReadOnlyTargetRules Target) : base(Target)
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
			"MotionMatching",
			"MotionMatching/Variant_Platforming",
			"MotionMatching/Variant_Platforming/Animation",
			"MotionMatching/Variant_Combat",
			"MotionMatching/Variant_Combat/AI",
			"MotionMatching/Variant_Combat/Animation",
			"MotionMatching/Variant_Combat/Gameplay",
			"MotionMatching/Variant_Combat/Interfaces",
			"MotionMatching/Variant_Combat/UI",
			"MotionMatching/Variant_SideScrolling",
			"MotionMatching/Variant_SideScrolling/AI",
			"MotionMatching/Variant_SideScrolling/Gameplay",
			"MotionMatching/Variant_SideScrolling/Interfaces",
			"MotionMatching/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
