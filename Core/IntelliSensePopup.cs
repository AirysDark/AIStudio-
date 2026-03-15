
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

public class IntelliSensePopup
{

System.Windows.Forms.ListBox suggestions = new System.Windows.Forms.ListBox();

public void SetItems(string[] items)
{

suggestions.Items.Clear();

foreach(var i in items)
suggestions.Items.Add(i);

}

}

}
