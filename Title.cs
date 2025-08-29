using Godot;
using System;

public partial class Title : Node
{
	[Export]
	private Button startButton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startButton.Pressed += OnStartButtonPressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnStartButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://main.tscn");
	}

	public void OnAboutButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://main.tscn");
	}
}
