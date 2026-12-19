using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace oojjrs.oplat.anonymous.controllers
{
    internal static class AnonymousServerAddResponse
    {
        public record RoomResponse
        {
            public ulong HostAdmissionId { get; set; }
            public byte[] Payload { get; set; }
            public ulong[] RecipientAdmissionIds { get; set; }
            public string RoomId { get; set; }
        }

        public static async Task RunAsync(AnonymousTransport.Message message, AnonymousServerRoom.State roomState, IReadOnlyDictionary<string, AnonymousServerSession> sessions, AnonymousServerSession session)
        {
            if (session == null)
                return;

            RoomResponse packet = null;
            if (message.Type == AnonymousTransport.Message.TypeEnum.RoomResponse)
            {
                packet = await AnonymousServer.DeserializeAsync<RoomResponse>(message.Content);
                if ((packet == null) || (packet.Payload == null) || (packet.RecipientAdmissionIds == null))
                    throw new FormatException("Invalid anonymous room response.");
            }

            var room = roomState.Rooms.Find(secret => (secret.Room.HostId == session.Account) && ((packet == null) || (secret.Room.Id == packet.RoomId)));
            if (room == null)
                return;

            var recipients = new HashSet<ulong>();
            if (packet != null)
            {
                if (Array.Exists(room.Room.Players, player => (player.Id == session.Account) && (player.AdmissionId == packet.HostAdmissionId)) == false)
                    return;

                recipients.UnionWith(packet.RecipientAdmissionIds);
            }
            else
            {
                foreach (var player in room.Room.Players)
                    recipients.Add(player.AdmissionId);
            }

            var response = await AnonymousServer.DeserializeAsync<MyNetResponse>(packet == null ? message.Content : packet.Payload);
            if (response == null)
                throw new FormatException("Invalid anonymous host response.");

            if ((roomState.Rooms.Contains(room) == false) || (sessions.TryGetValue(session.Account, out var host) == false) || (host != session))
                return;

            foreach (var player in room.Room.Players)
            {
                if ((player.Id == session.Account) || (recipients.Contains(player.AdmissionId) == false))
                    continue;

                if (sessions.TryGetValue(player.Id, out var playerSession) && (playerSession.Messages.IsClosed == false))
                    playerSession.Messages.Send(message);
            }
        }
    }
}
