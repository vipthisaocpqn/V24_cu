using System.Threading;

namespace xxjhServer;

public class ThreadWithState
{
	private readonly Players play;

	private readonly LoaiVoCong skill;

	private readonly NpcClass npcTemp;

	private readonly int characterId;

	private readonly int temporarySkillId;

	private readonly string UserName;

	private readonly int Map;

	private readonly string X;

	private readonly string Y;

	public ThreadWithState(Players play, LoaiVoCong skill, NpcClass npcTemp, int characterId, int temporarySkillId)
	{
		this.play = play;
		this.skill = skill;
		this.npcTemp = npcTemp;
		this.characterId = characterId;
		this.temporarySkillId = temporarySkillId;
	}

	public ThreadWithState(Players playe, string name, string x, string y, int map)
	{
		play = playe;
		UserName = name;
		Map = map;
		X = x;
		Y = y;
	}

	public void ThreadProc()
	{
		Thread.Sleep(1100);
		play.攻击计算(skill, npcTemp, skill.FLD_PID, characterId, temporarySkillId);
		play.SkillComboCounter++;
	}

	public void ThreadProc2()
	{
		play.HandleServerSwitchCharacterLogin(UserName, X, Y, Map);
	}
}
