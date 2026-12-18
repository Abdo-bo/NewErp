using Almotkaml.Accounting.Domain.AuthorizationTransferDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class AuthorizationTransferDetail
    {
        public static IAuthorizationTransferHolder New() => new AuthorizationTransferDetailBuilder();
            

        internal AuthorizationTransferDetail() { 
        }
        public int AuthorizationTransferDetailId { get; private set; }
        public int BaseAuthorizationId { get; internal set; }
        public BaseAuthorization BaseAuthorization { get; internal set; }
        public AuthorizationTransfer AuthorizationTransfer { get; internal set; }
        public int AuthorizationTransferId { get; internal set; }
        public int AuthorizationDetailFromId { get; internal set; }
        public AuthorizationDetail AuthorizationDetailFrom { get; internal set; }
        public int AuthorizationDetailToId { get; internal set; }
        public AuthorizationDetail AuthorizationDetailTo { get; internal set; }
        public decimal Value { get; internal set; }
        public AuthorizationTransferDetailModifier Modify() => new AuthorizationTransferDetailModifier(this);
    }
}