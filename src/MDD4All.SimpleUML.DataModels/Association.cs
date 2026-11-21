namespace MDD4All.SimpleUML.DataModels
{
    public class Association : PackageElement
    {
        public Class? Source { get; set; }

        public Class? Destination { get; set; }
    }
}
