# Throw-Knife-Battle

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Throw-Knife-Battle/)**
3D one-tap knife throwing game built in Unity (C#) for Android. Features rotating targets, collision-based hit and fail logic, fruit slicing, key rewards and level progression. Built on an older Unity version, so newer versions may show dependency resolution errors until it is updated.
Knife Throw: technical overview

Knife Throw is a 3D casual arcade game developed in Unity with C# for Android. It uses a one-tap control scheme built around timing and collision detection.

Core loop
Each level starts with a rotating target and a limited set of knives. A tap launches the active knife toward the target, and the next one is then readied. The level is cleared when all required knives land safely.

Rotation system
The target rotates during play, with speed and pattern varying by level. This controls difficulty, since the player must time each throw against the moving gaps.

Collision handling
Trigger or physics collisions determine the result of each throw:

Target: the knife stops and is parented to the target, so both rotate together.
Stuck knife or obstacle: the throw fails and the level ends.
Fruit: the fruit is sliced and the reward is recorded.
Key: the key is added to the player's collection.

Game state and progression
The game tracks remaining knives, collected rewards and the current level. State changes drive the win and fail screens, level loading and the increase in difficulty.
