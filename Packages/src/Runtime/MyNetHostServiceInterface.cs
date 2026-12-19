using System;

namespace oojjrs.oplat
{
    public interface MyNetHostServiceInterface
    {
        void Send(MyNetResponse response);

        void SendTo(string playerId, MyNetResponse response)
        {
            throw new NotSupportedException("This platform does not support sending a response to a single member.");
        }
    }
}
