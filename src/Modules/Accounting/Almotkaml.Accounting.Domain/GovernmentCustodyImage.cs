namespace Almotkaml.Accounting.Domain
{
    public class GovernmentCustodyImage
    {
        public static GovernmentCustodyImage New(long governmentCustodyId, byte[] image)
        {
            Check.MoreThanZero(governmentCustodyId, nameof(governmentCustodyId));
            Check.NotNull(image, nameof(image));

            return new GovernmentCustodyImage()
            {
                GovernmentCustodyId = governmentCustodyId,
                Image = image
            };
        }
        public static GovernmentCustodyImage New(GovernmentCustody governmentCustody, byte[] image)
        {
            Check.NotNull(governmentCustody, nameof(governmentCustody));
            Check.NotNull(image, nameof(image));

            return new GovernmentCustodyImage()
            {
                GovernmentCustody = governmentCustody,
                GovernmentCustodyId = governmentCustody.GovernmentCustodyId,
                Image = image
            };
        }

        private GovernmentCustodyImage() { }
        public long GovernmentCustodyImageId { get; private set; }
        public long GovernmentCustodyId { get; private set; }
        public GovernmentCustody GovernmentCustody { get; private set; }
        public byte[] Image { get; private set; }
    }
}