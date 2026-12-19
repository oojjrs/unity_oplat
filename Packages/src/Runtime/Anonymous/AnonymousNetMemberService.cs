using System.Collections.Generic;

namespace oojjrs.oplat.anonymous
{
    internal class AnonymousNetMemberService : MyNetMemberServiceInterface
    {
        private readonly AnonymousNet Net;
        private readonly HashQueue<MyNetRequest> Requests = new();
        private readonly Queue<MyNetResponse> _responses = new();

        internal AnonymousNetMemberService(AnonymousNet net)
        {
            Net = net;
        }

        public void ClearResponses()
        {
            _responses.Clear();
        }

        internal void HandleResponses()
        {
            if (_responses.Count == 0)
                return;

            while (_responses.Count > 0)
                Net.MemberResult.OnReceived(_responses.Dequeue());

            Net.MemberResult.OnFinishThisHandling();
        }

        internal bool HasRequest()
        {
            return Requests.Count > 0;
        }

        internal void Receive(MyNetResponse response)
        {
            _responses.Enqueue(response);
        }

        void MyNetMemberServiceInterface.Send(MyNetRequest request)
        {
            Requests.Enqueue(request);
        }

        internal bool TryDequeue(out MyNetRequest request)
        {
            return Requests.TryDequeue(out request);
        }
    }
}
