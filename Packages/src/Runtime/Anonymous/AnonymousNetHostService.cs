using System;

namespace oojjrs.oplat.anonymous
{
    internal class AnonymousNetHostService : MyNetHostServiceInterface
    {
        private readonly AnonymousNet Net;
        private readonly HashQueue<MyNetRequest> Requests = new();

        internal AnonymousNetHostService(AnonymousNet net)
        {
            Net = net;
        }

        internal void HandleRequests()
        {
            if (Requests.Count > 0)
            {
                while (Requests.TryDequeue(out var request))
                    Net.HostResult.OnReceived(request);

                Net.HostResult.OnFinishThisHandling();
            }
        }

        internal void Receive(MyNetRequest request)
        {
            Requests.Enqueue(request);
        }

        void MyNetHostServiceInterface.Send(MyNetResponse response)
        {
            Net.QueueResponse(null, response);
        }

        void MyNetHostServiceInterface.SendTo(string playerId, MyNetResponse response)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                throw new ArgumentException("A valid anonymous player ID is required.", nameof(playerId));

            Net.QueueResponse(playerId, response);
        }
    }
}
