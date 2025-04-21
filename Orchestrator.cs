using Godot;
using System;

public partial class Orchestrator : Node
{
	private int pieceCount = 0;
	private double time = 0;
	private double animateMax = 0.5;
	private double animateCurrent = 0;
	private bool isAnimating = false;
	private int rows = 5;
	private int columns = 5;
	private int SIZE = 75;
	private Piece[] pieces;
	private Piece[] posPieceMap;
	private Vector2[] positionDiffMap;
	private Piece selectedPiece;
	private Area2D cursor;
	[Export]
	private Button resetButton;
	[Export]
	private RichTextLabel status;
	[Export]
	private Node piecesNode;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		int row = 2;
		int column = 2;
		cursor = GD.Load<PackedScene>("./components/pieceCursor.tscn").Instantiate<Area2D>();
		var newPosition = cursor.Position;
		newPosition.Y = row * SIZE;
		newPosition.X = column * SIZE;
		cursor.Position = newPosition;
		cursor.ZIndex = 2000;
		AddChild(cursor); // Add it as a child of this node.
		status.Text = "Read Me!";
		resetButton.Pressed += OnResetButtonPressed;
		OnResetButtonPressed();
	}

	private void OnResetButtonPressed()
	{
		pieces = new Piece[5 * 5];
		posPieceMap = new Piece[5 * 5];
		positionDiffMap = new Vector2[5 * 5];
		foreach (Node piece in piecesNode.GetChildren()) {
			piecesNode.RemoveChild(piece);
		};
		for (int r = 0; r < rows; r++) {
			for (int c = 0; c < columns; c++) {
				addPiece(r, c, generateColor());
			}
		}
	}

	private Color generateColor()
	{
		Random rnd = new Random();
		Color color = new Color(1.0F, 0.0F, 1.0F, 1.0F);
		switch (rnd.Next(1,5)) {
			case 1:
				color = new Color(1.0F, 0.0F, 0.0F, 1.0F);
				break;
			case 2:
				color = new Color(0.0F, 1.0F, 0.0F, 1.0F);
				break;
			case 3:
				color = new Color(0.0F, 0.0F, 1.0F, 1.0F);
				break;
			case 4:
				color = new Color(1.0F, 0.0F, 1.0F, 1.0F);
				break;
			case 5:
				color = new Color(1.0F, 1.0F, 0.0F, 1.0F);
				break;
		}
		return color;
	}
	
	private void addPiece(int column, int row, Color color)
	{
		var piece2 = GD.Load<PackedScene>("./piece.tscn").Instantiate<Piece>();
		piece2.GetChild<ColorRect>(0).Color = color;
		var newPosition = piece2.Position;
		newPosition.Y = row * SIZE;
		newPosition.X = column * SIZE;
		piece2.Position = newPosition;
		piece2.Selected += OnPieceSelected;
		pieces[piece2.id] = piece2;
		posPieceMap[column * columns + row] = piece2;
		positionDiffMap[column * columns + row] = new Vector2(0, 0);;
		piecesNode.AddChild(piece2); // Add it as a child of this node.
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("ui_right"))
		{
			// Move right.
		}
		if (isAnimating) {
			if (animateCurrent > 0) {
				animateCurrent -= delta;
				var ratio = (float) animateCurrent / animateMax;
				for (int r = 0; r < rows; r++) {
					for (int c = 0; c < columns; c++) {
						var piece = posPieceMap[(int)(c * columns + r)];
						var diff = positionDiffMap[(int)(c * columns + r)];
						if (diff != null) {
							var newPosition = piece.Position;
							newPosition.Y = (r * SIZE)
								- (float) (positionDiffMap[(int)(c * columns + r)].Y * ratio * SIZE);
							newPosition.X = (c * SIZE)
								- (float) (positionDiffMap[(int)(c * columns + r)].X * ratio * SIZE);
							piece.Position = newPosition;
						}
					}
				}	
			}	else {
				isAnimating = false;
				animateCurrent = 0;
				positionDiffMap = new Vector2[5 * 5];
			}
		}
		return;
		time += delta;
		if (time / 10 > pieceCount) {
			var piece = GetNode<ColorRect>("../Templates/Piece");
			var piece2 = (ColorRect) piece.Duplicate();
			piece2.Color = new Color(1.0F, 0.0F, 0.0F, 1.0F);
			var newPosition = piece2.Position;
			newPosition.X = 0;
			newPosition.Y = 0;
			piece2.Position = newPosition;
			GD.Print("Piece added");
			pieceCount++;
			piecesNode.AddChild(piece2); // Add it as a child of this node.
		}
	}
	
	private void OnPieceSelected(Piece piece)
	{
		GD.Print( "Run check");
		var row = piece.Position.Y / SIZE;
		var column = piece.Position.X / SIZE;
		var newPosition = cursor.Position;
		var min = 3;
		GD.Print( "Run check {" + columns + " " + rows + "}");
		newPosition.Y = row * SIZE;
		newPosition.X = column * SIZE;
		cursor.Position = newPosition;
		if (selectedPiece == null) {
			selectedPiece = piece;
			status.Text = "Selected " + row + " " + column;
		} else {
			var tempPos = selectedPiece.Position;
			var selRow = selectedPiece.Position.Y / SIZE;
			var selColumn = selectedPiece.Position.X / SIZE;
			selectedPiece.Position = piece.Position;
			piece.Position = tempPos;
			posPieceMap[(int)(column * columns + row)] = selectedPiece;
			posPieceMap[(int)(selColumn * columns + selRow)] = piece;
			
			
			selectedPiece = null;
			status.Text = "Swapped {" + row + ", " + column + "}";
		}
		for (int r = 0; r < rows ; r++) {
			for (int c = 0; c < columns; c++) {
				for (int cnt = 1; cnt + c <= columns; cnt++) {
					var end = (cnt + c) == columns;
					var match = end || posPieceMap[(int)(c * columns + r)].isAMatch(posPieceMap[(int)((c + cnt) * columns + r)]);
					GD.Print( "Match " + match + " {" + c + ", " + r + "} x {" + (c+cnt) + ", " + (r) + "} " + cnt + ". End " + end);
					if (!match || end) {
						if (cnt >= min) {
							status.Text = "Set found {" + c + ", " + r + "} x {" + (c+cnt) + ", " + (r) + "}";
							for (int i = 0; i < cnt; i++) {
								piecesNode.RemoveChild(posPieceMap[(int)((c + i) * columns + r)]);
								dropColumn(c + i, r);
							}
							animateCurrent = animateMax;
							isAnimating = true;
						}
						break;
					}
				}
				for (int cnt = 1; cnt + r <= rows; cnt++) {
					var end = (cnt + r) == rows;
					var match = end || posPieceMap[(int)(c * columns + r)].isAMatch(posPieceMap[(int)((c) * columns + r + cnt)]);
					GD.Print( "Match " + match + " {" + c + ", " + r + "} x {" + (c) + ", " + (r+cnt) + "} " + cnt + ". End " + end);
					if (!match || end) {
						if (cnt  >= min) {
							status.Text = "Set found {" + c + ", " + r + "} x {" + (c) + ", " + (r+cnt) + "}";
							for (int i = 0; i < cnt; i++) {
								piecesNode.RemoveChild(posPieceMap[(int)(c * columns + r + i)]);
								dropColumn(c, r + i);
							}
							animateCurrent = animateMax;
							isAnimating = true;
						}
						break;
					}
				}
			}
		}
	}

	private void dropColumn(int column, int clearRow)
	{
		for (int r = clearRow; r > 0; r--) {
			posPieceMap[(int)(column * columns + r)] = (r == 0)
				? null
				: posPieceMap[(int)(column * columns + r - 1)];
			positionDiffMap[(int)(column * columns + r)] = positionDiffMap[(int)(column * columns + r)] != null
				? positionDiffMap[(int)(column * columns + r)]
				: new Vector2(0, 0);
			positionDiffMap[(int)(column * columns + r)].Y += 1;
		}
		addPiece(column, 0, generateColor());
		positionDiffMap[(int)(column * columns)] = positionDiffMap[(int)(column * columns)] != null
			? positionDiffMap[(int)(column * columns)]
			: new Vector2(0, 0);
		positionDiffMap[(int)(column * columns)].Y += 1;
	}
	
	//public override void _Input(InputEvent @event)
	//{
		//if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		//{
			//switch (mouseEvent.ButtonIndex)
			//{
				//case MouseButton.Left:
					//GD.Print($"Left button was clicked at {mouseEvent.Position}");
					//break;
				//case MouseButton.WheelUp:
					//GD.Print("Wheel up");
					//break;
			//}
		//}
	//}
//
	//public override void _UnhandledInput(InputEvent @event)
	//{
		//if (@event is InputEventKey eventKey)
			//if (eventKey.Pressed && eventKey.Keycode == Key.Escape)
				//GetTree().Quit();
	//}
}
