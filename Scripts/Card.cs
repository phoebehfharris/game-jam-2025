using Godot;
using System;
using System.Collections.Generic;

public abstract class Card
{
	protected Sprite2D sprite;
	protected TileMapLayer tile_map;
	public abstract HashSet<Vector2I> getValidAreas(Vector2I startingLocation);
	public abstract void doMove(Vector2I playerPos, Vector2I dest);
}
