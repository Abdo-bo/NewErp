namespace Almotkaml.Accounting.Domain
{
    public class GovernmentBillImage
    {
        public static GovernmentBillImage New(long governmentBillId, byte[] image)
        {
            Check.MoreThanZero(governmentBillId, nameof(governmentBillId));
            Check.NotNull(image, nameof(image));

            return new GovernmentBillImage()
            {
                GovernmentBillId = governmentBillId,
                Image = image
            };
        }
        public static GovernmentBillImage New(GovernmentBill governmentBill, byte[] image)
        {
            Check.NotNull(governmentBill, nameof(governmentBill));
            Check.NotNull(image, nameof(image));

            return new GovernmentBillImage()
            {
                GovernmentBill = governmentBill,
                GovernmentBillId = governmentBill.GovernmentBillId,
                Image = image
            };
        }

        private GovernmentBillImage() { }
        public long GovernmentBillImageId { get; private set; }
        public long GovernmentBillId { get; private set; }
        public GovernmentBill GovernmentBill { get; private set; }
        public byte[] Image { get; private set; }
    }
}