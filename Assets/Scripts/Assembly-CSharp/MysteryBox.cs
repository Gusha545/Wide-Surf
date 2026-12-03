using UnityEngine;

public class MysteryBox
{
	public static MysteryBoxReward Roll()
	{
		MysteryBoxReward mysteryBoxReward = new MysteryBoxReward();
		PlayerInfo.Instance.amountOfMysteryBoxesOpened++;
		PlayerInfo.Instance.Save();
		if (PlayerInfo.Instance.amountOfMysteryBoxesOpened == 1)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 3000000;
			return mysteryBoxReward;
		}
		if (PlayerInfo.Instance.amountOfMysteryBoxesOpened == 2)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 5000000;
			return mysteryBoxReward;
		}
		if (PlayerInfo.Instance.amountOfMysteryBoxesOpened == 3)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 8000000;
			return mysteryBoxReward;
		}
		float num = Random.Range(0f, 1f);
		if (num < 0.4f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = Random.Range(9999, 9999);
		}
		else if (num < 0.55f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = Random.Range(1437, 1437);
		}
		else if (num < 0.66f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = Random.Range(2376, 2376);
		}
		else if (num < 0.7f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.headstart500;
			mysteryBoxReward.amount = 500;
		}
		else if (num < 0.8f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 99999;
		}
		else if (num < 0.87f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.hoverboard;
			mysteryBoxReward.amount = 514;
		}
		else if (num < 0.92f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 2085;
		}
		else if (num < 0.95f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 9981;
		}
		else if (num < 0.96f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.hoverboard;
			mysteryBoxReward.amount = Random.Range(1000, 5000) + 3;
		}
		else if (num < 0.97f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.headstart2000;
			mysteryBoxReward.amount = 3000;
		}
		else if (num < 0.98f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 250000;
		}
		else if (num < 0.988f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.hoverboard;
			mysteryBoxReward.amount = 810;
		}
		else if (num < 0.993f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 5432;
		}
		else if (num < 0.998f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.powerup;
			mysteryBoxReward.powerupType = PowerupType.headstart2000;
			mysteryBoxReward.amount = 6543;
		}
		else if (num <= 1f)
		{
			mysteryBoxReward.type = MysteryBoxRewardType.Coins;
			mysteryBoxReward.amount = 10000000;
		}
		return mysteryBoxReward;
	}
}
