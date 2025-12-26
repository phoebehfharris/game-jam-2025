using Godot;
using System;

public partial class GameController : Node2D
{
	TileMapLayer map;
	CharacterBody2D player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetNode<CharacterBody2D>("CharacterBody2D");
		map = GetNode<TileMapLayer>("TileMapLayer");
		
		KnightMove knightMove = new KnightMove(map, player);
		
		GD.Print(map.LocalToMap(player.Position));
		
		knightMove.doMove(map.LocalToMap(player.Position), new Vector2I(2, 1));
	}
}
