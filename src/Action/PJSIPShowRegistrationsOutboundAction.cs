using System;
using Sufficit.Asterisk.Manager.Events;

namespace Sufficit.Asterisk.Manager.Action
{
    /// <summary>
    /// Lists PJSIP outbound registrations: one <see cref="OutboundRegistrationDetailEvent"/> per registration, one
    /// <see cref="AuthDetailEvent"/> per associated auth, then <see cref="OutboundRegistrationDetailCompleteEvent"/>.
    /// </summary>
    /// <remarks>Privilege required: system,reporting,all.</remarks>
    public class PJSIPShowRegistrationsOutboundAction : ManagerActionEvent
    {
        public override string Action => "PJSIPShowRegistrationsOutbound";

        public override Type ActionCompleteEventClass() => typeof(OutboundRegistrationDetailCompleteEvent);
    }
}
