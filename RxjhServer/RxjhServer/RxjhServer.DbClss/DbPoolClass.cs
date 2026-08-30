using System;
using System.Data.SqlClient;

namespace xxjhServer.DbClss;

public class DbPoolClass
{
	private string conn;

	private SqlParameter[] prams;

	private int type;

	private string sql;

	private string _名字;

	public string Conn
	{
		get
		{
			return conn;
		}
		set
		{
			conn = value;
		}
	}

	public string 名字
	{
		get
		{
			return _名字;
		}
		set
		{
			_名字 = value;
		}
	}

	public SqlParameter[] Prams
	{
		get
		{
			return prams;
		}
		set
		{
			prams = value;
		}
	}

	public int Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string Sql
	{
		get
		{
			return sql;
		}
		set
		{
			sql = value;
		}
	}

	public static int DbPoolClassxun(string SqlConnection, string procName, SqlParameter[] prams, int Type, string 名字)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SqlConnection);
			return (Type != 1) ? ((SqlDBA.xunProc(sqlConnection, procName, prams, 名字) == -1) ? (-1) : 0) : ((SqlDBA.xunProcSql(sqlConnection, procName, prams, 名字) == -1) ? (-1) : 0);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "DbPoolClassxun出错" + ex);
			return -1;
		}
	}
}
