using Godot;
using System;

public partial class Piece : Area2D
{
	[Signal]
	public delegate void SelectedEventHandler(Piece piece);

	static int CURRENT_ID = 1;
	public int id;

	public override void _Ready()
	{
		id = CURRENT_ID;
		CURRENT_ID++;
	}
	
	public void _on_piece_input_event(
		Viewport viewport, InputEvent @event, int shapeIdx
	)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			switch (mouseEvent.ButtonIndex)
			{
				case MouseButton.Left:
					EmitSignal(SignalName.Selected, this);
					//EmitSignal(nameof(SelectedEventHandler));
					break;
				case MouseButton.WheelUp:
					GD.Print("Wheel up");
					break;
			}
		}
	}
	
	public bool isAMatch(Piece p) {
		return GetChild<ColorRect>(0).Color == p.GetChild<ColorRect>(0).Color;
	}
}
