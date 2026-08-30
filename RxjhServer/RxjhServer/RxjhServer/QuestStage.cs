using System.Collections.Generic;

namespace xxjhServer;

public class QuestStage
{
	private List<QuestxequiredItem> _requiredItems;

	private List<QuestxewardItem> _rewardItems;

	private int _stageId;

	private int _npcId;

	public List<QuestxequiredItem> RequiredItems
	{
		get
		{
			return _requiredItems;
		}
		set
		{
			_requiredItems = value;
		}
	}

	public List<QuestxewardItem> xewardItems
	{
		get
		{
			return _rewardItems;
		}
		set
		{
			_rewardItems = value;
		}
	}

	public int StageId
	{
		get
		{
			return _stageId;
		}
		set
		{
			_stageId = value;
		}
	}

	public int NpcId
	{
		get
		{
			return _npcId;
		}
		set
		{
			_npcId = value;
		}
	}

	public QuestStage()
	{
		_requiredItems = new List<QuestxequiredItem>();
		_rewardItems = new List<QuestxewardItem>();
	}
}
