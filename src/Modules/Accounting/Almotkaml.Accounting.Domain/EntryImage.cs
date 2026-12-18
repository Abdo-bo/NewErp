namespace Almotkaml.Accounting.Domain
{
    public class EntryImage
    {
        public static EntryImage New(long entryId, byte[] image)
        {
            Check.MoreThanZero(entryId, nameof(entryId));
            Check.NotNull(image, nameof(image));

            return new EntryImage()
            {
                EntryId = entryId,
                Image = image
            };
        }
        public static EntryImage New(Entry entry, byte[] image)
        {
            Check.NotNull(entry, nameof(entry));
            Check.NotNull(image, nameof(image));

            return new EntryImage()
            {
                Entry = entry,
                EntryId = entry.EntryId,
                Image = image
            };
        }

        private EntryImage() { }
        public long EntryImageId { get; private set; }
        public long EntryId { get; private set; }
        public Entry Entry { get; private set; }
        public byte[] Image { get; private set; }
    }
}