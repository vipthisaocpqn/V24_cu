using System;

namespace xxjhServer;

public class TimerProfile
{
	private int m_Created;

	private int m_Started;

	private int m_Stopped;

	private int m_Ticked;

	private TimeSpan m_TotalProcTime;

	private TimeSpan m_PeakProcTime;

	public void RegenerateRobotCreation()
	{
		m_Created++;
	}

	public void RegenerateRobotStart()
	{
		m_Started++;
	}

	public void RegenerateRobotStopped()
	{
		m_Stopped++;
	}

	public void RegenerateRobotTicked(TimeSpan procTime)
	{
		m_Ticked++;
		m_TotalProcTime += procTime;
		if (procTime > m_PeakProcTime)
		{
			m_PeakProcTime = procTime;
		}
	}
}
