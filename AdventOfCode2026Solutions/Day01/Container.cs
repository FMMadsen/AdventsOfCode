namespace AdventOfCode2026Solutions.Day01
{
    internal class Container
    {
        public Container(string id)
        {
            ID = id;
            if (long.TryParse(id, out long idNunber))
                IDNumber = idNunber;
            else
                IDNumber = 0;
        }

        public string ID { get; set; }
        public long IDNumber { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}