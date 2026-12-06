// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Unidentified1 : ModuleRules
{
	public Unidentified1(ReadOnlyTargetRules Target) : base(Target)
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
			"Unidentified1",
			"Unidentified1/Variant_Horror",
			"Unidentified1/Variant_Horror/UI",
			"Unidentified1/Variant_Shooter",
			"Unidentified1/Variant_Shooter/AI",
			"Unidentified1/Variant_Shooter/UI",
			"Unidentified1/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
