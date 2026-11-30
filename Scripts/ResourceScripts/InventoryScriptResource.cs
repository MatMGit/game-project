using Godot;
using System;

[GlobalClass] public partial class InventoryScriptResource : Resource
{
    [Export] public CardStatResource[] Inventory { get; set; } = null;
}
