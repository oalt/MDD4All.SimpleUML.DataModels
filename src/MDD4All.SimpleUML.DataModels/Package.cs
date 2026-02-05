using System.Collections.Generic;

namespace MDD4All.SimpleUML.DataModels
{
    public class Package : UmlModelElement
    {
        public List<PackageElement> Elements { get; set; } = new List<PackageElement>();
    }
}
