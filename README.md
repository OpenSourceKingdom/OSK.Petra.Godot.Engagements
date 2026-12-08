# OSK.Petra.Godot.Engagements

This is an integration for the [Engagement System](https://github.com/OpenSourceKingdom/OSK.Petra.Engagements) within the Petra game framework. The primary extension point is `AddGodotEngagementSystem`, which adds dependencies required for both the Godot integration and the underlying core logic. As of now the focal points to this library are the Godot resource files along with the evaluator port implementation. 

To use this library:
- Add the `AddGodotEngagementSystem` extension to your dependency container. Need a dependency container for Godot? See OSK's [Godot Modules](https://github.com/OpenSourceKingdom/OSK.Petra.Godot.Modules)
- Add the [Damage Evaluator](https://github.com/OpenSourceKingdom/OSK.Petra.Godot.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Scripts/DamageEvaluator.cs) to your scene
- Add configuration for default effectiveness values
- If unique values are required per damage source and mitigator:
  - Create a unique resource object for [Damage Source Entry](https://github.com/OpenSourceKingdom/OSK.Petra.Godot.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Data/DamageSourceEffectivenessEntry.cs) and [Mitigator Effectivness](https://github.com/OpenSourceKingdom/OSK.Petra.Godot.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Data/DamageMitigatorEffectiveness.cs) scripts for your application. This is so that unique type ids can be configured however your application prefers to set them. You simply will need to ensure that your unique implementations will return the abstract type ids for the damage evaluator to work
  - Integrate your unique resources, inheriting this library's abstractions, into the Damage Evaluator configuration during editing within the inspector
