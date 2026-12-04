using Godot;
using System;

[GlobalClass] public partial class CardInventoryScriptResource : Resource
{
    [Export] public CardStatResource[] CardInventory { get; set; } = null;
}