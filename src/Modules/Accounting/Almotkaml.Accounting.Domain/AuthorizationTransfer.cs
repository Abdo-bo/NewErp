using Almotkaml.Accounting.Domain.AuthorizationTransferFactory;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class AuthorizationTransfer
    {
        public static IBaseAuthorizationHolder New() => new AuthorizationTransferBuilder();

        internal AuthorizationTransfer() { }

        public int AuthorizationTransferId { get; private set; }
        public int? BaseAuthorizationId { get; internal set; }
        public BaseAuthorization BaseAuthorization { get; internal set; }
        public DateTime Date { get; internal set; }
        public string Statement { get; internal set; }
        public int Number { get; internal set; }
        public int? AuthorizationDetailFromId { get; internal set; }
        public AuthorizationDetail AuthorizationDetailFrom { get; internal set; }
        public int? AuthorizationDetailToId { get; internal set; }
        public AuthorizationDetail AuthorizationDetailTo { get; internal set; }
        public decimal? Value { get; internal set; }
        public ICollection<AuthorizationTransferDetail> AuthorizationTransferDetails { get; } = new HashSet<AuthorizationTransferDetail>();

        public AuthorizationTransferModifier Modify() => new AuthorizationTransferModifier(this);
    }
}