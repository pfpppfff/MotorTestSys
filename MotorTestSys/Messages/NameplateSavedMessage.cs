using CommunityToolkit.Mvvm.Messaging.Messages;
using MotorTestSys.Models;

namespace MotorTestSys.Messages;

public sealed class NameplateSavedMessage : ValueChangedMessage<MotorParameters>
{
    public NameplateSavedMessage(MotorParameters value)
        : base(value)
    {
    }
}
