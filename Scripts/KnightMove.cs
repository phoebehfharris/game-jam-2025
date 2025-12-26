using Godot;
using System;
using System.Linq;
using System.Collections.Generic;


public partial class KnightMove : Card
{	
	private CharacterBody2D player;
	
	public KnightMove(TileMapLayer tile_map, CharacterBody2D player) {
		this.tile_map = tile_map;
		this.player = player;
	}
	
	public override HashSet<Vector2I> getValidAreas(Vector2I startingLocation) {
		int x = startingLocation.X;
		int y = startingLocation.Y;
		return new HashSet<Vector2I>(){
			new Vector2I(x, y+1),
			new Vector2I(x, y+2),
			new Vector2I(x, y-1),
			new Vector2I(x, y-2),
			new Vector2I(x+1, y),
			new Vector2I(x+2, y),
			new Vector2I(x-1, y),
			new Vector2I(x-2, y),
			new Vector2I(x+1, y+2),
			new Vector2I(x-1, y+2),
			new Vector2I(x+1, y-2),
			new Vector2I(x-1, y-2),
			new Vector2I(x+2, y+1),
			new Vector2I(x+2, y-1),
			new Vector2I(x-2, y+1),
			new Vector2I(x-2, y-1)
		}.AsEnumerable()
		.Where(x => this.tile_map.GetCellTileData(x).GetCustomData("Inhabitable").As<bool>() == true).Where(x => this.tile_map.GetCellTileData(x).GetCustomData("High").As<bool>() == false || this.tile_map.GetCellTileData(startingLocation).GetCustomData("High").As<bool>() == true).ToHashSet();
	}
	public override void doMove(Vector2I playerPos, Vector2I dest) {
		GD.Print("Wuh");
		if (!getValidAreas(playerPos).Contains(dest)) throw new Exception("Tried to do move in invalid location!");
		
		if (this.tile_map.LocalToMap(player.Position) != playerPos) throw new Exception("Tried to do move on non-player tile");
		
		GD.Print("Woag");
		player.Position = this.tile_map.MapToLocal(dest);
	}
}
