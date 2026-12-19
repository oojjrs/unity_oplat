using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace oojjrs.oplat
{
    public interface MyNetRoomServiceInterface
    {
        public readonly struct JoinInfo
        {
            public bool IsPasswordRequired { get; }
            public string RoomId { get; }
            public string Title { get; }

            public JoinInfo(string roomId, string title, bool isPasswordRequired)
            {
                IsPasswordRequired = isPasswordRequired;
                RoomId = roomId;
                Title = title;
            }
        }

        public interface CreateConfigInterface
        {
            CancellationToken CancellationToken { get; }
            bool IsLocked { get; }
            int MaxPlayers { get; }
            string Password { get; }
            IEnumerable<MyNetInterface.Field> PlayerFields { get; }
            string PlayerNickname { get; }
            IEnumerable<MyNetInterface.Field> RoomFields { get; }
            string Title { get; }
            MyNetRoomInterface.VisibilityEnum Visibility { get; }
        }

        public interface CreateResultInterface : MyNetInterface.CatchInterface
        {
            void OnOk(MyNetRoomInterface room);
        }

        public interface ExitConfigInterface
        {
            CancellationToken CancellationToken { get; }
            string PlayerId { get; }
            string RoomId { get; }
        }

        public interface ExitResultInterface : MyNetInterface.CatchInterface
        {
            void OnOk(string roomId, string playerId);
        }

        public interface JoinConfigInterface
        {
            CancellationToken CancellationToken { get; }
            string Code { get; }
            string Password { get; }
            IEnumerable<MyNetInterface.Field> PlayerFields { get; }
            string PlayerNickname { get; }
            string RoomId { get; }
        }

        public interface JoinInfoConfigInterface
        {
            CancellationToken CancellationToken { get; }
            string RoomId { get; }
        }

        public interface JoinInfoResultInterface : MyNetInterface.CatchInterface
        {
            void OnOk(JoinInfo info);
        }

        public interface JoinResultInterface : MyNetInterface.CatchInterface
        {
            void OnOk(MyNetRoomInterface room);
        }

        public interface UpdateConfigInterface
        {
            CancellationToken CancellationToken { get; }
            IEnumerable<MyNetInterface.Field> RoomFields { get; }
            string RoomId { get; }
            MyNetRoomInterface.VisibilityEnum Visibility { get; }
        }

        public interface UpdateResultInterface : MyNetInterface.CatchInterface
        {
            void OnMemberDisconnected(MyNetRoomInterface room, string playerId)
            {
                OnOk(room);
            }

            void OnOk(MyNetRoomInterface room);
        }

        Task CreateAsync(CreateConfigInterface config, CreateResultInterface result);
        Task ExitAsync(ExitConfigInterface config, ExitResultInterface result);
        Task GetJoinInfoAsync(JoinInfoConfigInterface config, JoinInfoResultInterface result);
        Task JoinAsync(JoinConfigInterface config, JoinResultInterface result);
        Task SwitchAsync(JoinConfigInterface config, JoinResultInterface result) => JoinAsync(config, result);
        Task UpdateAsync(UpdateConfigInterface config, UpdateResultInterface result);
    }
}
