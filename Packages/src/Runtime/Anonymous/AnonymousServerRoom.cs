using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oojjrs.oplat.anonymous
{
    internal static class AnonymousServerRoom
    {
        public record FieldData
        {
            public string Key { get; set; }
            public string Value { get; set; }
            public MyNetInterface.Field.VisibilityEnum Visibility { get; set; }

            internal static FieldData[] FromNetFields(IEnumerable<MyNetInterface.Field> fields)
            {
                if (fields == null)
                    return Array.Empty<FieldData>();

                return fields.Select(field => new FieldData()
                {
                    Key = field.key,
                    Value = field.value,
                    Visibility = field.visibility,
                }).ToArray();
            }

            internal static FieldData[] Merge(FieldData[] fields, FieldData[] updatedFields)
            {
                fields ??= Array.Empty<FieldData>();
                updatedFields ??= Array.Empty<FieldData>();
                if (updatedFields.Length == 0)
                    return fields;

                return fields.Where(field => updatedFields.Any(updatedField => updatedField.Key == field.Key) == false).Concat(updatedFields).ToArray();
            }

            internal static MyNetInterface.Field[] ToNetFields(FieldData[] fields)
            {
                if (fields == null)
                    return Array.Empty<MyNetInterface.Field>();

                var data = new MyNetInterface.Field[fields.Length];
                for (var index = 0; index < fields.Length; ++index)
                {
                    if ((fields[index] == null) || (Enum.IsDefined(typeof(MyNetInterface.Field.VisibilityEnum), fields[index].Visibility) == false))
                        throw new FormatException("Invalid anonymous field data.");

                    data[index] = new MyNetInterface.Field
                    {
                        key = fields[index].Key,
                        value = fields[index].Value,
                        visibility = fields[index].Visibility,
                    };
                }

                return data;
            }

            internal static void Validate(FieldData[] fields)
            {
                foreach (var field in fields)
                {
                    if ((field == null) || (Enum.IsDefined(typeof(MyNetInterface.Field.VisibilityEnum), field.Visibility) == false))
                        throw new FormatException("Invalid anonymous field data.");
                }
            }
        }

        public record PlayerData
        {
            public ulong AdmissionId { get; set; }
            public FieldData[] Fields { get; set; }
            public string Id { get; set; }
            public bool IsHost { get; set; }
            public string Nickname { get; set; }

            internal MyNetPlayerInterface ToNetPlayer()
            {
                if (string.IsNullOrEmpty(Id))
                    throw new FormatException("Invalid anonymous player response.");

                return new AnonymousNetPlayer(FieldData.ToNetFields(Fields), Id, IsHost, Nickname);
            }
        }

        public record RoomData
        {
            public string Code { get; set; }
            public FieldData[] Fields { get; set; }
            public bool HasPassword { get; set; }
            public string HostId { get; set; }
            public string Id { get; set; }
            public bool IsLocked { get; set; }
            public int MaxPlayers { get; set; }
            public PlayerData[] Players { get; set; }
            public string Title { get; set; }
            public MyNetRoomInterface.VisibilityEnum Visibility { get; set; }

            internal RoomData GetMemberResponseArgument(string account)
            {
                var isHost = HostId == account;
                return this with
                {
                    Fields = (Fields ?? Array.Empty<FieldData>()).Where(field => (field.Visibility != MyNetInterface.Field.VisibilityEnum.Private) || isHost).ToArray(),
                    Players = (Players ?? Array.Empty<PlayerData>()).Select(player => player with
                    {
                        Fields = (player.Fields ?? Array.Empty<FieldData>()).Where(field => (field.Visibility != MyNetInterface.Field.VisibilityEnum.Private) || player.Id == account).ToArray(),
                    }).ToArray(),
                };
            }

            internal MyNetRoomInterface ToNetRoom()
            {
                if (string.IsNullOrEmpty(Code) || string.IsNullOrEmpty(HostId) || string.IsNullOrEmpty(Id) || (MaxPlayers < 1) || (Enum.IsDefined(typeof(MyNetRoomInterface.VisibilityEnum), Visibility) == false))
                    throw new FormatException("Invalid anonymous room response.");

                var playerData = Players ?? Array.Empty<PlayerData>();
                var players = new MyNetPlayerInterface[playerData.Length];
                for (var index = 0; index < playerData.Length; ++index)
                {
                    if (playerData[index] == null)
                        throw new FormatException("Invalid anonymous player response.");

                    players[index] = playerData[index].ToNetPlayer();
                }

                return new AnonymousNetRoom(Code, FieldData.ToNetFields(Fields), HasPassword, HostId, Id, IsLocked, MaxPlayers, players, Title, Visibility);
            }
        }

        internal sealed class RoomSecret
        {
            public HashSet<string> InvitedPlayerIds { get; } = new();
            public HashSet<string> KickedPlayerIds { get; } = new();
            internal string Password { get; }
            internal RoomData Room { get; }

            internal RoomSecret(string password, RoomData room)
            {
                Password = password;
                Room = room;
            }
        }

        internal sealed class State
        {
            internal readonly HashSet<string> RoomCodes = new();
            internal readonly List<RoomSecret> Rooms = new();

            private ulong _lastAdmissionId;

            public ulong IssueAdmissionId()
            {
                return ++_lastAdmissionId;
            }
        }

        internal static void NotifyExited(RoomData room, IReadOnlyDictionary<string, AnonymousServerSession> sessions, string excludedPlayerId)
        {
            foreach (var player in room.Players ?? Array.Empty<PlayerData>())
            {
                if ((player.Id == excludedPlayerId) || (sessions.TryGetValue(player.Id, out var playerSession) == false))
                    continue;

                playerSession.Messages.Send(AnonymousTransport.Message.CreateRoomExited(room.Id));
            }
        }

        internal static Task NotifyUpdatedAsync(RoomData room, IReadOnlyDictionary<string, AnonymousServerSession> sessions, string excludedPlayerId)
        {
            return NotifyUpdatedAsync(room, sessions, excludedPlayerId, false);
        }

        public static async Task NotifyUpdatedAsync(RoomData room, IReadOnlyDictionary<string, AnonymousServerSession> sessions, string excludedPlayerId, bool isDisconnected)
        {
            if ((room.HostId != excludedPlayerId) && sessions.TryGetValue(room.HostId, out var host))
            {
                var content = MyNetSerializer.Serialize(room.GetMemberResponseArgument(room.HostId));
                if (isDisconnected)
                    content = content.Concat(Encoding.UTF8.GetBytes(excludedPlayerId)).ToArray();

                host.Messages.Send(AnonymousTransport.Message.CreateRoomUpdated(content));
            }

            var players = room.Players;
            foreach (var player in players ?? Array.Empty<PlayerData>())
            {
                if ((player.Id == room.HostId) || (player.Id == excludedPlayerId) || (sessions.TryGetValue(player.Id, out var playerSession) == false))
                    continue;

                var memberResponse = await AnonymousServerResponse.CreateAsync(AnonymousServerResponse.ResultCodeEnum.Success, room.GetMemberResponseArgument(player.Id));
                if (room.Players != players)
                    return;

                playerSession.Messages.Send(AnonymousTransport.Message.CreateRoomUpdated(memberResponse.Content));
            }
        }

        public static Task<(RoomData Room, string DisconnectedPlayerId)> ReadUpdateAsync(byte[] content)
        {
            return Task.Run(() =>
            {
                using (var stream = new MemoryStream(content))
                {
                    var room = (RoomData)MyNetDeserializer.Deserialize(stream);
                    var offset = (int)stream.Position;
                    return (room, Encoding.UTF8.GetString(content, offset, content.Length - offset));
                }
            });
        }
    }
}
