using Godot;
using System;

[GlobalClass]
public partial class EnemyResource : Resource
{
    [Export]
    public int enemySpawnValue = 1;

    [Export]
    public PackedScene enemyScene;
}
