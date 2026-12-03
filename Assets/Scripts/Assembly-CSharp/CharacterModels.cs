using System.Collections.Generic;

public class CharacterModels
{
	public enum ModelType
	{
		slick,
		tricky,
		fresh,
		spike,
		yutani,
		frank,
		frizzy,
		king,
		lucy,
		ninja
	}

	public enum UnlockType
	{
		free,
		tokens,
		coins
	}

	public class Model
	{
		public string ModelName = "not_set";

		public string TokenName = string.Empty;

		public int Price = -1;

		public UnlockType UnlockType;
	}

	public static readonly Dictionary<ModelType, Model> modelData = new Dictionary<ModelType, Model>
	{
		{
			ModelType.slick,
			new Model
			{
				ModelName = "Jake",
				TokenName = string.Empty
			}
		},
		{
			ModelType.tricky,
			new Model
			{
				ModelName = "Tricky",
				UnlockType = UnlockType.free,
				TokenName = "Tricky's Hat",
			}
		},
		{
			ModelType.fresh,
			new Model
			{
				ModelName = "Fresh",
				TokenName = "Fresh's Stereo",
				UnlockType = UnlockType.free,
			}
		},
		{
			ModelType.spike,
			new Model
			{
				ModelName = "Spike",
				TokenName = "Spike's Guitar",
				UnlockType = UnlockType.free,
			}
		},
		{
			ModelType.yutani,
			new Model
			{
				ModelName = "Yutani",
				TokenName = "Yutani's UFO",
				UnlockType = UnlockType.free,
			}
		},
		{
			ModelType.frank,
			new Model
			{
				ModelName = "Frank",
				UnlockType = UnlockType.coins,
				Price = 114514
			}
		},
		{
			ModelType.frizzy,
			new Model
			{
				ModelName = "Frizzy",
				UnlockType = UnlockType.coins,
				Price = 66666
			}
		},
		{
			ModelType.king,
			new Model
			{
				ModelName = "King",
				TokenName = string.Empty,
				UnlockType = UnlockType.coins,
				Price = 8848
			}
		},
		{
			ModelType.lucy,
			new Model
			{
				ModelName = "Lucy",
				TokenName = string.Empty,
				UnlockType = UnlockType.coins,
				Price = 20000
			}
		},
		{
			ModelType.ninja,
			new Model
			{
				ModelName = "Ninja",
				TokenName = string.Empty,
				UnlockType = UnlockType.coins,
				Price = 100000
			}
		}
	};
}
