namespace AdventOfCode2022Solutions.Day04
{
    internal class Elf
    {
        internal int ElfId { get; private set; }
        internal CampSectionRange Assignment { get; private set; }

        internal Elf(int elfId, CampSectionRange assignment)
        {
            ElfId = elfId;
            Assignment = assignment;
        }
    }
}
