using System.Collections.Generic;

namespace xxjhVer23;

internal interface ICustomMenu
{
	Dictionary<string, int> MainMenu { get; }

	Dictionary<int, string> SubMenu { get; }
}
