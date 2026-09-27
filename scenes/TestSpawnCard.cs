using Godot;

public partial class CardSpawnerButton : Button
{
    [Export] public PackedScene CardScene { get; set; }
    [Export] public NodePath CardParentPath { get; set; }

    public override void _Ready()
    {
        Pressed += OnButtonPressed;
    }

    private void OnButtonPressed()
    {

        var card = CardScene.Instantiate();

        if (CardParentPath != null)
        {
            GetNode(CardParentPath).AddChild(card);
        }
        else
        {
            GetTree().CurrentScene.AddChild(card);
        }
    }
}