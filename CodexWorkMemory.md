# UnityOplat 작업 메모리

## 현재 요약과 진행 상태

- 방별 강퇴 제한(R-01a2cedc, R-01a2cedc-check, R-01a2cedc-result). 2027-01-01T01:55:22Z 로컬 구현·독립 정적 재검토 통과. Steam 7·Anonymous에서 KickedFromRoom(11)을 반환한다. 실행 미검증. 1.13.11의 Steam 6과는 호환되지 않는다.

- 개별 응답 송신(R-20261220-host-send-to). 2026-12-20T02:59:28+09:00 확인. 1~6단계를 1.13.11 7cb4b3a에 합쳤다. 임시 Unity 프로젝트에서 Anonymous 실제 송수신과 Steam 송신 큐 검증을 통과했다. Steam 실계정 P2P는 미검증이다(R-20261220-send-to-test).
- 멤버 단절(R-20261219-member-disconnect). 2026-12-19T13:24:51+09:00 확인. 1~4단계를 1.13.10 fb1e925에 통합했다(R-20261219-anonymous-amend). Anonymous에서는 멤버 강제 종료 후 방 유지, 호스트 단독 통지 1회와 동일 ID 재입장을 확인했다(R-20261219-anonymous-test). Steam 실계정 단절·재접속은 실행 미검증이다.
- 현재 패키지 버전은 1.13.12다(R-01a2cefd-version, 2027-01-01T02:06:35Z 확인).
- 입장 실패: 공통 FailureEnum의 IncorrectPassword=8, RoomFull=9, RoomLocked=10을 Anonymous·Steam·UGS 콜백에 전달한다. 기존 enum 0~7과 외부 콜백 시그니처는 유지한다. 근거: R-20261112-join-failure-complete.
- UGS: Lobby 직접 입장 후 Multiplayer 세션 연결, 재입장·RoomId 우선·취소·Busy 시점·예외 메시지 동작은 사용자가 전체 검토 후 유지하기로 했다. 친구 초대·퇴장·방 갱신·플레이어 갱신은 session.Id로 조회한다. 근거: R-20261112-ugs-session-id-lookup, R-20261113-reviewed-content.
- 초대: Oplat InviteAsync를 거친 Steam·Anonymous 초대는 호스트/서버가 계정을 확인하여 비밀번호 검사만 생략한다. 시간 만료 없이 입장 성공 시 1회 소모하고 방 종료 시 정리한다. 잠금·정원·일반 입장 비밀번호 검사는 유지하며, Steam UI 직접 발송과 UGS는 적용 대상이 아니다. 근거: R-20261113-invitation-lifetime, R-20261113-invitation-admission-complete.
- 호환성: 입장 전 조회 도입 당시 Steam protocol 6은 5와 상호 입장하지 않았다. 현재 7의 근거는 R-01a2cedc-check에 있다. InviteAsync·JoinAsync·SwitchAsync·PrepareAsync 시그니처는 유지하고 Room 서비스 조회 API를 추가한다. 근거: R-20261113-invitation-protocol, R-20261113-switch-preparation-implementation.
- 확인 한계: 기존 기록은 코드 정적 대조·형식·공백 검사 통과를 보고한다. 컴파일·실계정 네트워크·Play Mode 결과는 없으며 이번 메모리 정리로 실행 검증 상태가 바뀌지 않는다.
- 과거 전체 대화 복원은 완료되지 않았다. 미확인 출처를 조사 완료나 확정 결정으로 간주하지 않으며, 이후 요청과 관련된 주제만 원 출처에서 확인한다. 기존의 전수 조사 재개 상태는 R-20261113-memory-cleanup에서 대체했다.

- 입장 준비: Room.GetJoinInfoAsync가 현재 방을 유지한 채 RoomId·Title·계정별 IsPasswordRequired를 반환한다. Steam·Anonymous는 호스트/서버 초대 권한을 조회만 하며, PrepareAsync의 null 반환은 정상 취소로 처리한다. 소스 구현 완료·실행 미검증. 근거: R-20261113-switch-preparation-complete. 확인: 2026-11-13T19:12:40+09:00.

## 결정 색인과 출처

- Mines 080 강퇴 이력과 거절 사유 → R-01a2cedc → R-01a2cedc-api → R-01a2cedc-review → R-01a2cedc-check → R-01a2cedc-result → R-01a2cefd-version.

- 개별 응답 송신 범위·대상 접속 식별·구현 검토 순서 → R-20261220-host-send-to → R-20261220-send-to-contract → R-20261220-send-to-version → R-20261220-steam-admission → R-20261220-admission-amend → R-20261220-steam-send-to → R-20261220-steam-send-amend → R-20261220-anonymous-admission → R-20261220-anonymous-admission-amend → R-20261220-anonymous-relay → R-20261220-relay-amend → R-20261220-anonymous-send-to → R-20261220-send-to-amend → R-20261220-send-to-test.
- 멤버 단절 원인·공통 통지 제안·검토 순서 → R-20261219-member-disconnect → R-20261219-disconnect-callback → R-20261219-disconnect-version → R-20261219-steam-member-removal → R-20261219-disconnect-amend → R-20261219-steam-disconnect → R-20261219-steam-amend → R-20261219-anonymous-disconnect → R-20261219-anonymous-amend → R-20261219-anonymous-test.
- 실패 분류의 변경 이유: R-20260915-error-report → R-20261112-join-failure → R-20261112-join-failure-implementation → R-20261112-join-failure-complete.
- UGS 조회 키 수정: R-20261112-ugs-session-id-lookup. 부수 변경 축소 권고와 사용자 유지 결정: R-20261113-scope-review → R-20261113-reviewed-content.
- 초대 범위·수명·프로토콜: R-20261113-invitation-admission-request → R-20261113-invitation-lifetime → R-20261113-invitation-protocol → R-20261113-invitation-admission-complete. 버전 결정: R-20261113-invitation-version-commit.
- S0: [오류 메시지 출력 방식 확인](codex://threads/01a0a26f-6c09-7923-b229-a4aa390093fe). hostId local, H:\UnityOplat. 생성 Unix 1789431606, 갱신 Unix 1789431664. 턴 01a0a26f-74ff-7482-9cba-ed5e27168051의 startedAt=1789431608, completedAt=1789431664이며 개별 발언 시각과 구분한다.
- S1: [입장 실패 분류·UGS 조회 및 범위 검토](codex://threads/01a1cfae-5fa4-7052-87e1-438ae908ab0e). hostId local, H:\UnityOplat. 개별 턴·항목 ID와 발언 시각은 기존 기록에 미제공이다. 초기 미확인 채팅 목록의 조사 출처도 이 채팅이다.
- S2: [초대 대상 비밀번호 생략](codex://threads/01a1d186-ba65-77f2-81e2-4440a83b1791). hostId local, H:\UnityOplat. 별도 표시 외 턴·항목 ID와 개별 발언 시각은 미제공이다.
- S3: [Mines 소비 요구](codex://threads/01a1c4ef-3255-7540-802f-ca00bdf2bd3b). 사용자 항목 01a1d183-f833-72b1-bee3-f8eded25466e, Codex 최종 항목 msg_004917ffc79d0c26016af6266137ac87d0899f7c6876a61b6e. 정확한 원 발언 시각은 미확인이다.
- S4: [메모리 정리](codex://threads/01a1d451-f51b-7e50-9d9c-51b6cb2ece0f). hostId local, H:\UnityOplat, PC OOJJRS-PC, 작업자 Codex /root. 현재 턴·사용자 항목 ID와 개별 발언 시각은 미제공이다.
- 아래 시각은 기록 시각이다. 원 발언 시각이 없는 기록에 이를 대신 적용하지 않는다. 과거 기록의 기록자는 Codex /root이며 실제 PC 이름은 당시 미확인이다. 과거 구현·검증 결과는 해당 기록의 관찰 또는 보고이고, 이번 정리에서 다시 실행한 결과가 아니다.

## R-20260915-error-report

- 기록 시각: 2026-11-12T21:17:56+09:00. 출처 S0; 원 발언자 사용자 및 당시 Codex; 질문 주체 사용자, 진단 주체 당시 Codex. 상태: 과거 설명.
- 사용자 항목 01a0a26f-8c19-7282-a5b9-853448b5aa8a는 오류 메시지가 뭉뚱그려 나오는 이유와 출력 방식을 질문했다.
- Codex 최종 항목 msg_033f30862c02f425016aa88f62407887d08a4de61644ff3ff3은 Steam·Anonymous가 예외를 MyNetSessionException으로 감싸 원인을 InnerException에 보존하며 OnFailed는 FailureEnum 분류만 전달한다고 설명했다. UI의 e.Message 출력 여부는 호출 프로젝트 확인이 필요하다. 당시 도구 출력은 기록에 없으므로 독립 검증 사실로 취급하지 않는다.

## R-20261112-join-failure

- 기록 시각: 2026-11-12T21:17:56+09:00. 출처 S1; 원 발언자·질문 주체 사용자, 코드 해석 주체 Codex. 상태: 변경 전 진단이며 이후 구현이 당시 코드 상태를 대체한다.
- 당시 소스 관찰: Steam은 잠금·정원·비밀번호 오류를 AdmissionRejected/NotPermitted로 합쳤다. Anonymous 서버의 Forbidden/Conflict도 클라이언트에서 NotPermitted로 합쳤다. UGS의 조사 경로는 SessionException을 OnException으로 전달했으며 같은 NotPermitted 매핑이 없었다. 공통 FailureEnum에는 개별 세 원인이 없었다.
- 판단: Steam·Anonymous 호출자는 NotPermitted만으로 세 원인을 구분할 수 없으며, 세 플랫폼의 반환이 모두 같다고 일반화할 근거도 없었다. 이 진단은 입장 실패 경로의 정적 추적에 한정한다.

## R-20261112-join-failure-implementation

- 기록 시각: 2026-11-12T21:24:54+09:00. 출처 S1; 원 발언자·수정 결정 주체 사용자, 구현 판단 주체 Codex. 상태: R-20261112-join-failure의 확인 범위를 대체한 구현 결정이며 적용 결과는 다음 기록이다.
- 사용자 결정: 세 플랫폼 모두 실제 입장 실패 사유를 콜백까지 전달한다. 기존 enum 수치를 유지하며 세 원인을 추가하고, Anonymous 서버·클라이언트와 Steam P2P·Lobby 제어 메시지를 함께 변경한다. Steam wire 형식 변경에는 protocol 증가가 필요하다.
- UGS 판단 근거: 설치 SDK 2.3.1의 LobbyConverter.ToSessionException은 세 원인을 SessionError.Unknown으로 합치며 InnerException도 보존하지 않는다. 메시지 추정 대신 LobbyService의 타입 있는 입장 응답을 받고 성공한 Lobby를 ReconnectToSessionAsync로 연결한다. 부분 입장 실패·취소 시 정리와 원래 예외 보존이 필요하다.
- 당시 근거: Library/PackageCache/com.unity.services.multiplayer@0a90950aff70/Runtime/Multiplayer/Lobby/LobbyConverter.cs:221, Session/SessionManager.cs:204의 경로 및 ReconnectSessionOptions.WithNetworkHandler. [Unity Lobby 오류](https://docs.unity.com/en-us/mps-sdk/lobby-error-messages), [세션 참가](https://docs.unity.com/en-us/mps-sdk/join-session).

## R-20261112-join-failure-complete

- 기록 시각: 2026-11-12T21:30:47+09:00; 검토 결과 기록 2026-11-12T21:31:33+09:00. 출처 S1; 원 요청·승인 주체 사용자, 구현·정적 판단 주체 Codex. 상태: 구현 기록. 당시 보류한 UGS 조회 문제는 R-20261112-ugs-session-id-lookup으로 해소했고 protocol 4는 이후 5로 대체됐다.
- Anonymous는 원인별 ResultCodeEnum과 OnFailed 매핑을 연결하되 권한 거절·구 서버 일반 응답 fallback을 보존했다. Steam은 nullable admission 결과와 1바이트 사유를 양쪽 메시지에 적용했다. 사유를 ResetSession 전에 완료하고 첫 결과를 유지한다. 호스트 처리 오류는 별도 wire 표식으로 OnException, 연결 실패·방 소멸은 Disconnected/NotFoundRoom으로 전달했다. ProtocolVersion 3→4.
- Steam 판단 근거: Valve EChatRoomEnterResponse, SendLobbyChatMsg, ISteamNetworkingMessages 계약. 상대의 능동 종료가 SessionFailed 콜백을 발생시키지 않으므로 제어 메시지 전송 성공 후 기존 ClosePeer 자원 해제를 유지했다.
- UGS는 JoinLobbyByIdAsync/JoinLobbyByCodeAsync의 타입·Reason으로 분류하고 WithNetworkHandler(_net.Transport)로 기존 네트워크 처리기를 연결했다. 닉네임·플레이어 필드·visibility는 SDK와 같은 PlayerDataObject 변환을 유지한다. 사전 membership 조회로 신규 가입만 rollback하고 연결 완료 후 취소되면 새 session을 LeaveAsync한다. 정리 실패는 원래 예외와 AggregateException으로 보존한다. SDK 소스는 수정하지 않았다.
- 당시 정적 대조: MyNetRoomSwitcher의 ForwardTo를 통해 SwitchAsync에도 사유가 전달되며 외부 callback 시그니처는 유지된다. 반복 완료·정상 입장·방 소멸·연결 실패·timeout·취소·fallback을 소스와 SDK 계약으로 확인했다. 실행 검증 한계는 현재 요약에 남긴다.

## R-20261112-ugs-session-id-lookup

- 기록 시각: 2026-11-12T21:34:41+09:00; 적용 기록 2026-11-12T21:35:05+09:00; 검토 기록 2026-11-12T21:36:04+09:00. 출처 S1; 원 발언자·수정 승인 주체 사용자, 구현 범위 판단 Codex. 상태: 별도 문제를 보존하던 이전 판단을 사용자 수정 요청이 대체했다.
- 사용자 결정: UGS 세션 조회 키 불일치도 수정하고 앞선 변경량과 부수 동작을 설명한다. SDK의 SessionManager.RegisterSession은 Sessions[sessionType]에 등록하므로 roomId를 사전 키로 사용하면 존재하는 세션을 못 찾는다.
- 적용 판단: InviteAsync, Room.ExitAsync, Room.UpdateAsync, Player.UpdateAsync의 네 조회를 Sessions.Values.FirstOrDefault(value => value.Id == roomId)와 null 판정으로 바꾼다. 캐시·공통 API 추가 없이 기존 권한·실패·성공 콜백을 보존한다.
- 설명 대상으로 확인한 부수 동작: 같은 방 재입장 즉시 성공, RoomId 우선, lifetime 취소 연동, Busy 해제 후 콜백, 추가 typed 오류 매핑, 기타 예외의 바깥 메시지 일반화와 InnerException 보존. 이전 보고가 이들을 충분히 구분하지 못한 점을 다음 검토로 이어갔다.

## R-20261113-scope-review

- 기록 시각: 2026-11-13T05:22:15+09:00. 출처 S1; 원 발언자·질문 주체 사용자, 평가 주체 Codex. 상태: 축소 권고는 R-20261113-reviewed-content의 사용자 유지 결정으로 대체됨. 당시 코드 수정은 없었다.
- Codex 판단: enum 분리·실제 사유 보존·콜백 매핑과 별도 승인된 session.Id 조회는 요청에 필요하다. UGS의 SDK 정보 소실 대응은 필요하지만 Lobby 직접 입장→Multiplayer 연결을 유일한 최소 해법으로 단정할 수 없다. 선택한 경로의 부분 실패 정리는 필요하다.
- Codex 판단: 같은 방 재입장 즉시 성공, RoomId 우선 전환, Busy 해제 후 콜백, 바깥 예외 메시지 일반화는 세 원인 분리에 필수적이지 않다. 특히 메시지 일반화는 상세 원인 전달 취지에 맞지 않는 부수 변경이라 축소를 권고했다. 질문을 되돌림 승인으로 해석하지 않고 사용자 결정을 기다렸다.

## R-20261113-reviewed-content

- 기록 시각: 2026-11-13T05:28:25+09:00. 출처 S1; 원 발언자·내용 결정 주체 사용자, 분리 판단 주체 Codex. 상태: 현재 유효한 사용자 결정.
- 사용자는 각 부수 수정 이유를 설명받고 전체 내용을 검토한 뒤 코드를 그대로 유지하라고 확인했다. UGS 바깥 예외 메시지를 되돌리겠다는 Codex 후속 제안도 적용하지 않는다. 이전 축소 권고의 근거는 R-20261113-scope-review에 보존한다.
- 원인별 입장 실패 전달은 공통 enum과 세 플랫폼 송수신·콜백을 함께 유지해야 완결된다. UGS 네 서비스의 조회 키 수정은 독립된 기존 결함 수정이다.
- 버전 결정: 기존 파일 동작 변경 두 묶음에 patch를 각각 적용하여 실패 분류 1.13.6, 조회 키 1.13.7로 구분했다. README·CHANGELOG 새 문구나 관계없는 기능은 추가하지 않았다.

## R-20261113-invitation-admission-request

- 기록 시각: 2026-11-13T05:52:05+09:00. 출처 S2 및 S3; 원 발언자·요청 주체 사용자, 범위 해석 Codex. 상태: 구현 요청. 미확정이던 수명과 Steam UI 범위는 다음 기록에서 해소했다.
- 소비 요구: 원인별 실패 구분은 이미 사용처에 반영됐으며, Steam·Anonymous에서 호스트/서버가 방·계정별 초대를 확인해 비밀번호 검사만 생략해야 한다. 일반 참가자의 초대도 호스트가 확인하며 정원·잠금·방 소멸과 일반 입장 비밀번호 검사를 유지한다. 성공 시 소모하고 발송 실패·방 종료 시 정리한다.
- 범위 판단: 기존 InviteAsync·JoinAsync·SwitchAsync 공개 시그니처와 서버 권한 판정을 유지하고 UGS로 임의 확장하지 않는다. S3의 최신 6개 턴 확인은 전체 과거 이력 복원을 뜻하지 않는다.

## R-20261113-invitation-lifetime

- 기록 시각: 2026-11-13T05:53:25+09:00. 출처 S2; 질문 도구 call_65c738e9abce46bc921129031f962404의 0번 답변. 원 발언자·수명 결정 주체 사용자, 지원 범위 판단 Codex. 상태: 현재 유효.
- 사용자 확정: 시간 제한 없이 방이 유지되는 동안 유효하며 입장 성공 시 1회 소모하고 방 종료 시 정리한다. 요청 기록의 만료 기간 미확정을 해소했으며 10분 기본안은 채택하지 않았다.
- Codex 범위 판단: Oplat InviteAsync 초대만 지원한다. Steam UI 직접 발송은 발신자의 Oplat에서 확인할 계약이 없어 기존 비밀번호 검사를 유지한다. 일반 참가자는 호스트 승인 후 본인 계정으로 Steam 초대를 발송해 초대자 정체성을 보존한다.

## R-20261113-invitation-protocol

- 기록 시각: 2026-11-13T05:54:41+09:00. 출처 S2; 구현 판단 주체 Codex, 근거는 사용자 요청과 R-20261113-invitation-lifetime. 상태: 적용된 구현 결정.
- Steam은 호스트가 대기 기록을 먼저 승인하고 참가자가 Steam 발송 성공을 알리면 실제 초대 권한을 확정한다. 대기 기록만 있는 대상의 비밀번호 불일치 입장은 확정/취소까지 기다려 발송·입장 순서 경합을 처리한다. 잠금·정원을 우선 검사한다. 실패·취소·초대자 연결 종료는 대기 기록을 정리하지만 확정 권한은 입장 성공 또는 방 종료까지 유지한다.
- 기존 OperationGate, 방 ID·epoch, 개별 Guid로 경계를 유지한다. 새 메시지 교환에 따라 Steam protocol 4→5로 변경하며 구 버전과 상호 입장은 지원하지 않는다. InviteAsync는 호스트 확인까지 기다린다.
- Anonymous는 인증된 session.Account와 RoomSecret 수명의 계정 집합을 사용한다. 알림 큐 Send 성공 직후 기록하고 정상 입장 시 소모하며 방 제거 시 함께 정리한다.
- 공식 계약에 따른 제한: Valve InviteUserToLobby의 성공은 실제 수신·수락을 보장하지 않고 GameLobbyJoinRequested_t는 친구 참가와 초대를 구분하지 않는다. Steam UI 직접 초대 제외의 근거다.

## R-20261113-invitation-admission-complete

- 기록 시각: 2026-11-13T05:57:30+09:00. 출처 S2; 원 요청·수명 결정 주체 사용자, 구현·정적 검토 주체 Codex. 상태: 구현 기록. 당시 버전 1.13.7은 다음 기록의 1.13.8로 대체됐다.
- SteamNet.cs, AnonymousServer.cs, AnonymousServerRoom.cs, AnonymousServerJoinRoom.cs에 초대 권한을 구현했다. 동일 계정에 반복 초대해도 입장 권한이 횟수별로 누적되지 않는다. Steam 확정 초대는 초대자 퇴장만으로 사라지지 않으며 InviteAsync 대기 중 다른 방 작업과 겹치면 기존 OnBusy 계약을 사용한다.
- Anonymous는 인증된 초대자의 방 소속·대상 계정 확인과 알림 큐 등록 성공 후 기록하고 플레이어 추가 성공 시 소모한다. Steam 발송 성공과 Anonymous 큐 등록 성공은 실제 상대 수신·수락 보장이 아니다.
- 검토 중 Steam 입장 후처리 예외가 로스터를 롤백할 때 초대 권한을 잃지 않도록 소모를 후처리 성공 뒤로 옮겼다. 최종 메시지 송수신·취소·상관관계·방 정리·일반 입장/잠금/정원 분기와 소비 호출 형태를 정적으로 대조했다고 기록했다. 실행 검증 한계는 현재 요약에 남긴다.

## R-20261113-invitation-version-commit

- 기록 시각: 2026-11-13T05:59:08+09:00. 출처 S2; 원 발언자·버전 결정 주체 사용자, patch 분류 판단 Codex. 상태: 버전 결정은 현재 유효하고 당시 기록은 결과 전 범위 확정이었다.
- 사용자 지시에 따라 기존 네 파일의 입장·초대 동작 변경을 patch 1.13.7→1.13.8로 분류했다. Steam wire protocol 변경을 포함하지만 독립 기능 파일 추가와 공개 사용 방식·API 변경은 없다는 판단이었다.
- 당시 연동 판단: manifest와 lock은 file:src 참조이고 README 설치 URL에도 고정 버전이 없어 추가 변경하지 않았다. 공개 문서의 새 문구는 추가하지 않았다.

## R-20261113-memory-cleanup

- 기록 시각: 2026-11-13T18:56:22+09:00. 출처 S4; 기록자 Codex /root; 원 발언자·정리 요청 주체 사용자, 정리 범위 판단 Codex. 사용자 요청은 메모리 지침에 맞는 정리다. 상태: 요약·색인 및 기존 기록 정리.
- 판단 근거: 문서 작성 지침 4·5번은 다음 작업에 필요한 의도·제약·결정 이유·주의점·미해결 사항을 남기고 중복·재확인 가능한 내역과 전수 대화 조사를 줄이도록 한다. 기존 결정 기록 12개의 식별자·시각·주체·출처와 변경 이유를 보존하고 반복된 구현 설명·검사 내역·작업 범위 설명을 합쳤다.
- 초기 복원 기록의 전수 조사 재개 상태를 대체한다. 본문 미확인 69건의 목록 활동 시각은 결정 근거가 아니므로 목록은 제거하고 조사 출처 S1과 미확인 상태를 남겼다. 과거 결정을 복원 완료하거나 철회한 것으로 간주하지 않는다. 필요한 주제가 생기면 관련 출처만 확인한다.
- 도구로 확인한 현재 사실: 로컬 이력에 실패 분류, UGS 조회, 초대 기능 변경이 존재하고 package.json은 1.13.8이다. 따라서 예전 기록의 진행 중·미반영 상태를 현재 작업으로 이어 쓰지 않도록 요약과 대체 관계를 갱신했다. 코드 동작을 새로 검증한 것은 아니다.
- 보존한 미해결 사항: 컴파일·실계정 네트워크·Play Mode 실행 결과와 과거 미확인 대화 내용. 정리만으로 성공 결과나 새 제품 결정을 추가하지 않는다.

## R-20261113-switch-preparation-gap

- 기록 시각: 2026-11-13T18:59:33+09:00. 기록자·진단 주체 Codex /root, OOJJRS-PC. 출처: 현재 채팅 01a1d456-5b4b-7df2-ae0c-7817cb3290c4의 사용자 연결 요청과 [멀티플레이 개선 목록 기록 및 비밀번호 입장 구현](codex://threads/01a1c4ef-3255-7540-802f-ca00bdf2bd3b), 턴 01a1d44d-ce5a-7900-b775-444e395c95a0, 최종 항목 msg_08a2a1bb641e025f016af6de71e8c887d08e14882ba3fb9548. 개별 원 발언 시각은 미확인이다.
- 사용자 결정 확인: 연결 채팅의 사용자 항목 01a1d450-1099-7fb0-911b-c22f4f2951b5는 초대 없이 Steam 친구 직접 참가 시 기존 LobbyForm에서 비밀번호를 입력하는 선택을 확정했다. 기존 초대 권한 지원은 현재 요약과 R-20261113-invitation-admission-complete를 유지한다.
- 소스로 확인한 사실: MyNetRoomSwitchHandlerInterface.PrepareAsync는 playerId·roomId·취소 토큰만 받고, MyNetRoomSwitcher.HandleRequestAsync는 준비 결과 null을 OnException으로 전달한다. 준비는 SwitchCoreAsync의 기존 방 퇴장보다 먼저 실행된다. 공개 Room/Lobby 서비스에는 대상 방의 계정별 비밀번호 필요 여부를 입장 전에 조회하는 계약이 없다.
- Codex 진단: 대상 방 제목과 서버/호스트가 판정한 계정별 비밀번호 필요 여부를 퇴장 전에 제공하고, 입력 취소 시 기존 방과 초대 권한을 유지한 채 정상 종료하는 계약이 필요하다. 사전 조회는 초대를 소모하지 않으며 실제 입장 때 잠금·정원·권한을 다시 판정하는 방향을 제안한다. 구체 API 형식·호환성 결정과 구현은 미착수다. 이번에는 요구와 현재 코드를 확인하고 메모리만 갱신했다.

## R-20261113-switch-preparation-implementation

- 기록 시각: 2026-11-13T19:08:34+09:00. 기록자·구현 판단 Codex /root, OOJJRS-PC. 출처: 현재 채팅 01a1d456-5b4b-7df2-ae0c-7817cb3290c4의 사용자 “그 두 기능 구현해”. 개별 발언 시각·항목 ID는 미제공이다. 상태: 구현 진행 중. R-20261113-switch-preparation-gap의 미착수를 대체한다.
- 구현 결정: 기존 PrepareAsync 시그니처를 유지하고 Room.GetJoinInfoAsync(JoinInfoConfigInterface, JoinInfoResultInterface)를 추가한다. JoinInfo는 RoomId·Title·IsPasswordRequired를 제공한다. 게임은 준비 함수에서 조회 후 입력을 기다리고 null을 반환해 정상 취소할 수 있다. null은 결과 콜백 없이 종료하며 finally에서 전환 게이트를 해제한다. 외부 취소 토큰의 취소 예외 계약은 유지한다.
- 조회는 Steam·Anonymous의 호스트/서버 초대 권한을 읽기만 하고 UGS는 현재 Lobby 조회 권한과 비밀번호 정책을 유지한다. UGS의 비회원 비공개 방 조회는 서비스 제한을 그대로 반환한다. Steam은 기존 방과 독립된 조회 채널·요청 ID·방 ID·epoch를 사용하고 실제 입장/초대 소모는 하지 않는다. 새 wire 계약에 따라 Steam protocol 5→6을 적용한다. 패키지 버전·Mines 소비 코드는 이번 범위에 포함하지 않는다.
- 저장소에 연결된 GitHub Projects는 조회 성공 결과 0개다. 문서 새 문구는 추가하지 않으며 기존 API 문서의 null 오류 설명 등은 실제 계약과 차이가 남는다.

## R-20261113-switch-preparation-complete

- 기록 시각: 2026-11-13T19:12:40+09:00. 기록자·구현 및 소스 검토 주체 Codex /root, OOJJRS-PC. 출처·원 요청 주체는 R-20261113-switch-preparation-implementation과 동일하다. 상태: 두 기능의 로컬 소스 구현 완료, 미커밋. 진행 중 상태를 대체한다.
- 공개 사용법: GetJoinInfoAsync config는 RoomId와 CancellationToken, 성공 콜백은 JoinInfo(RoomId, Title, IsPasswordRequired)다. 기존 PrepareAsync 안에서 호출하고 입력 취소는 null을 반환한다. 이 경우 Join/Exit와 결과 콜백을 호출하지 않고 전환 게이트를 해제한다. 토큰 취소는 기존 OperationCanceledException 계약을 유지한다.
- Steam: 별도 채널 45832와 요청 ID·대상 호스트·방 ID·epoch를 대응시켜 조회하며 현재 방 필드를 교체하지 않는다. 호스트는 송신 Steam 계정의 확정 초대를 읽고 발송 확정 대기 중인 초대는 처리가 끝날 때까지 응답을 보류한다. 15초 제한, 제한된 대기 요청/peer 집합, 조회 채널만 닫는 정리와 종료 처리를 연결했다. 조회로 초대·구성원 상태를 변경하지 않고 실제 입장 검사는 기존 경로에서 다시 수행한다. 근거 계약: https://partner.steamgames.com/doc/api/ISteamMatchmaking?l=english#RequestLobbyData 와 https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#CloseChannelWithUser .
- Anonymous: 인증된 세션 계정으로 초대·기존 멤버 여부를 확인하고 operation 37로 조회한다. 동일 조회 중복은 Busy이며 전송된 응답을 플랫폼 수명 토큰으로 수신한 다음 호출자 취소를 반영해 다음 조회와 응답이 섞이지 않게 한다. UGS는 GetLobbyAsync와 HasPassword를 사용하며 비회원 비공개 Lobby 등 서비스가 거절하는 조회는 기존 분류의 실패로 반환한다. UGS 초대 비밀번호 면제 기능을 추가한 것은 아니다.
- 검토 범위: 현재 소비자 호출 형태, 세 플랫폼 서비스 구현, 조회 송수신 대응·인증 주체·취소와 자원 수명·초대 비소모 경로를 소스로 대조했다. 컴파일·실계정 네트워크·Unity 실행 결과는 없으며 런타임 성공을 주장하지 않는다. Mines 연동은 해당 채팅의 다음 단계이고 패키지 버전 결정과 문서의 새 API/null 취소 설명은 후속 범위로 남는다. 기존 문서 문구는 변경하지 않았다.

## R-20261113-switch-preparation-version

- 기록 시각: 2026-11-13T19:17:02+09:00. 기록자·버전 판단 주체 Codex /root, OOJJRS-PC. 출처: 현재 채팅 01a1d456-5b4b-7df2-ae0c-7817cb3290c4의 사용자 “올려”와 R-20261113-switch-preparation-complete. 개별 원 발언 시각과 항목 ID는 미제공이다.
- 버전 결정: 기존 Runtime 파일에 입장 전 조회 API와 준비 취소를 추가했으므로 UnityO 패키지 규칙의 patch를 적용해 1.13.8에서 1.13.9로 올린다. Steam protocol 6은 5와 호환되지 않는다.

## R-20261219-member-disconnect

- 기록·대조 2026-12-19T10:45:56+09:00. 기록자와 진단·계획 제안자 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28bf5-a2c9-7fc2-bbfb-7d8dcb6dcccd 시작 Unix 1797644460. [원 채팅](codex://threads/01a1ee1e-4ad4-7710-a3c6-40a9212b6722)에서 전달된 사용자 결정이며 개별 발언 시각·항목 ID는 미제공이다.
- 사용자 범위는 UnityOplat 로컬의 Steam·Anonymous다. 호스트 이탈 시 방 종료 유지, 비호스트 단절 시 해당 접속만 정리하고 호스트가 방과 멤버를 식별해야 한다. 게임 규칙·관전 데이터·개별 응답 송신·Mines 작업은 제외한다. 매 단계 검토 후 다음 지시를 기다린다. 코드 변경은 HEAD 기준 해당 단계 전체 diff에 단락별 선행 설명을 붙인다. 문서·프리팹은 요약만 한다. 사이드 패널을 열지 않으며 커밋·푸시·릴리스·직접 플레이는 별도 지시가 필요하다.
- 소스 관찰(b1be5d2). SteamNet.cs:2717에서 채널을 먼저 닫고 호스트의 승인 멤버 실패도 FailSession(:2071) → CloseHostedRoom(:2149)으로 보낸다. OnLobbyChatUpdate(:2518)는 별도로 멤버를 제거한다. RemovePendingPlayer는 수신자가 없어진 대기 항목을 즉시 빼지 않아 만원인 큐에서 BroadcastRoster가 방을 닫을 수 있다. 다른 동기화 오류와 호스트 이탈은 구분한다.
- AnonymousServer.cs:602는 비호스트 제거 후 방 정보만 보낸다. 현재 세션 비교는 사전 삭제에만 적용되며 중복 인증은 거부된다. AnonymousNet.cs:813은 비동기 역직렬화 뒤 현재 방 대조 없이 갱신한다. 재접속 오작동을 실행으로 재현한 것은 아니다.
- Codex 제안(미승인). 호스트의 RoomResult.OnMemberDisconnected(room, playerId)에 제거 후 방과 끊긴 멤버 ID를 한 번 전달한다. 기본 구현만 OnOk(room)에 위임한다. 일반 퇴장·강퇴는 기존 통지를 유지한다. [Steam 세션 실패](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#SteamNetworkingMessagesSessionFailed_t)는 비동기이므로 채널을 닫기 전에 현재 접속을 확인하고 [로비 변경](https://partner.steamgames.com/doc/api/ISteamMatchmaking?l=english#LobbyChatUpdate_t)과 순서가 바뀌어도 새 접속을 보호해야 한다.

### 구현 검토 순서

1. [x] 공통 MyNetRoomServiceInterface.UpdateResultInterface에 기존 수신자와 호환되는 단절 통지를 추가한다.
2. [x] Steam 로비 퇴장과 단절에서 승인 멤버 정리·대기 전송 제거·명단 갱신을 한 번만 수행하도록 묶는다.
3. [x] Steam P2P 실패와 로비 단절을 현재 접속에 한해 같은 정리와 통지로 연결한다. 재입장·중복·역순·호스트 이탈 경로를 대조한다.
4. [x] Anonymous에서 현재 세션의 단절만 호스트 방 갱신에 담고 늦은 갱신과 재접속 순서를 구분해 공통 통지로 전달한다.

## R-20261219-disconnect-callback

- 기록 2026-12-19T10:48:51+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28bfb-d1a8-73a2-9bcc-5e52096a4d75 시작 Unix 1797644865, 사용자 항목 01a28bfb-e750-7a72-9f18-3ab52c31c660, 발언 시각 미확인. 사용자가 R-20261219-member-disconnect의 1단계 진행을 승인했다.
- 공통 OnMemberDisconnected(room, playerId)는 변경 후 방과 단절된 멤버 ID를 받는다. 기본 구현은 기존 OnOk(room)을 한 번 호출한다. 이후 양쪽 플랫폼에서 단절 시 두 메서드를 함께 호출하지 않는다.

## R-20261219-disconnect-version

- 기록 2026-12-19T10:54:22+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c00-cd16-79e2-bc9d-eb77060edd2b 시작 Unix 1797645192, 사용자 항목 01a28c00-d8ed-75a3-aea4-5ecce915d17f, 발언 시각 미확인. 사용자는 1단계 커밋과 2단계 진행을 지시했다.
- R-20261219-disconnect-callback은 기존 파일의 공개 인터페이스에 통지 메서드를 추가한 변경이므로 패치 버전 1.13.10을 적용한다. 플랫폼별 호출 구현은 후속 검토 범위다.

## R-20261219-steam-member-removal

- 기록 2026-12-19T10:57:06+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c00-cd16-79e2-bc9d-eb77060edd2b, 사용자 항목 01a28c00-d8ed-75a3-aea4-5ecce915d17f. 지시 주체·시각 정보는 R-20261219-disconnect-version과 같다.
- 1단계 커밋 96adb7e 확인. 2단계는 Steam 호스트가 승인한 비호스트의 P2P 실패와 로비 이탈을 RemoveRoomMember로 모았다. 명단에서 실제로 빠진 경우만 방 갱신을 보낸다. 수신자가 사라진 전송 항목은 즉시 빼며 다른 수신자의 순서와 실제 큐 포화 시 오류 처리는 유지한다.
- 아직 실패 콜백에서 채널을 닫기 전 새 접속을 구별하지 않는다. 3단계에서 이 경로와 늦은 로비 이탈을 함께 보호하고 확정된 단절만 OnMemberDisconnected로 보낸다. 명시적 퇴장·강퇴와 호스트 이탈 동작을 구분한다. 4단계 Anonymous는 미착수다.

## R-20261219-disconnect-amend

- 기록 2026-12-19T10:59:08+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c05-b9eb-7761-b660-1e7ed06003c2 시작 Unix 1797645515, 사용자 항목 01a28c05-c595-7de3-994c-ef694e98a910, 발언 시각 미확인.
- 사용자 지시로 한 작업의 검토 단위인 2단계를 1단계 커밋에 합친다. 두 변경 모두 기존 파일의 패치 범위라 1.13.10을 유지한다. 다음 단계는 별도 진행 지시를 기다린다.

## R-20261219-steam-disconnect

- 기록 2026-12-19T11:01:09+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c07-91f5-7232-affb-e7494e8b94b8 시작 Unix 1797645636, 사용자 항목 01a28c07-a107-7603-8541-13f1d0405185, 발언 시각 미확인. 사용자가 1·2단계 통합 커밋 f9b3adf 이후 3단계 진행을 지시했다.
- 2026-12-19T11:04:07+09:00 소스 대조. 호스트에서 승인 명단 제거에 성공한 경우에만 변경 후 방을 전달한다. P2P 실패·로비 단절은 OnMemberDisconnected, 일반 퇴장·강퇴·차단은 OnOk를 사용한다. 호스트 이탈은 기존 종료 경로를 사용한다. Steam 공개 명단 쓰기가 실패해도 멤버 동기화와 통지를 시도한다.
- Codex 판단. [비동기 세션 실패](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#GetSessionConnectionInfo)는 채널 정리 전 현재 상태가 ClosedByPeer 또는 ProblemDetectedLocally일 때만 처리한다. None만으로는 실패한 접속을 특정할 수 없어 보류하며 [로비 이탈](https://partner.steamgames.com/doc/api/ISteamMatchmaking?l=english#LobbyChatUpdate_t)도 현재 명단에 남아 있는 ID에는 적용하지 않는다. 두 통지 순서·중복과 호스트 이탈을 코드에서 대조했고 실제 Steam 재접속 시점은 실행 확인하지 않았다.

## R-20261219-steam-amend

- 기록 2026-12-19T11:05:36+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c0b-a9a6-7341-b478-a458a5df8045 시작 Unix 1797645904, 사용자 항목 01a28c0b-b591-7411-b867-7fa938c3ee09, 발언 시각 미확인.
- 사용자가 3단계를 f9b3adf에 합치고 4단계를 진행하도록 지시했다. 기존 SteamNet.cs 변경을 같은 패치에 포함해 1.13.10을 유지한다.

## R-20261219-anonymous-disconnect

- 기록 2026-12-19T11:08:24+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c0b-a9a6-7341-b478-a458a5df8045, 사용자 항목 01a28c0b-b591-7411-b867-7fa938c3ee09. 진행 지시와 시각 구분은 R-20261219-steam-amend와 같다.
- RoomData는 방 목록과 여러 요청에서 함께 쓰이며 MyNetSerializer가 프로퍼티 이름 순으로 기록한다. 해당 형식을 바꾸지 않고 호스트에게 보내는 단절 시 RoomUpdated에만 기존 방 데이터 뒤로 계정 ID를 덧붙인다. 기존 수신 코드는 방 데이터까지만 읽는다.
- 2026-12-19T11:09:45+09:00 소스 대조. 등록된 세션과 다르면 방·채팅을 건드리지 않는다. 서버는 다른 수신자용 비동기 직렬화 전에 호스트 갱신을 큐에 넣어 단절과 재입장 순서를 유지한다. 다른 멤버용 직렬화 중 명단이 교체되면 이전 명단 전송을 중단한다.
- 수신 큐에서 일치하는 노드만 빼서 다른 메시지 순서를 유지한다. 역직렬화 뒤 현재 방을 대조하고 호스트에게만 OnMemberDisconnected를 한 번 호출한다. 입장·일반 퇴장·강퇴는 방 갱신, 호스트 이탈은 기존 방 종료 경로다. 구버전 로컬 서버는 단절 ID를 보내지 않는다. 런타임 재접속은 미검증이다.

## R-20261219-anonymous-amend

- 기록 2026-12-19T13:08:49+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c7b-e5ce-7ec0-831b-0ddaf5f756f5 시작 Unix 1797653259, 사용자 항목 01a28c7b-f181-7582-abc1-b26f58ac9869, 발언 시각 미확인.
- 사용자 지시로 4단계 Anonymous 변경을 1~3단계 커밋 3e924a6에 합친다. 기존 파일에서 단절 처리와 통지 동작을 변경한 한 작업이므로 1.13.10을 유지한다.

## R-20261219-anonymous-test

- 기록 2026-12-19T13:24:51+09:00. 검증 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28c84-10e6-7d10-aed0-12b1f51e499d 시작 Unix 1797653795, 사용자 항목 01a28c84-3b95-7003-a08d-c092e7fca154, 발언 시각 미확인.
- 사용자가 Oplat에 테스트 코드를 넣지 않고 임시 Unity 프로젝트에서 검증하도록 지시했다. fb1e925의 Packages/src를 참조한 Unity 6000.6.0f1 Windows 플레이어 3개로 Anonymous 통신을 확인했다. 임시 결과는 $Trash/disconnect-fb1e925-20261219-1318/20261219-132349-454/result.txt에 있다.
- 2026-12-19T13:24:07+09:00 실행 완료. B 프로세스 강제 종료 후 H만 OnMemberDisconnected로 B를 한 번 받고 A는 명단 갱신을 받았다. 같은 방에서 H와 A가 송수신했고, 같은 ID로 B가 복귀한 뒤 A와 B 모두 H와 송수신했다. 일반 퇴장과 강퇴 때 단절 통지가 추가되지 않았다. H의 정상 퇴장 시 A와 B가 NotFoundRoom을 받았다. Steam 실계정과 지연 통지 강제 주입은 검증하지 않았다.

## R-20261220-host-send-to

- 기록 2026-12-20T02:12:20+09:00. 기록자·소스 대조와 설계 제안 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f47-2456-7511-b4ed-1317c0a8c5cf 시작 Unix 1797700133, 전달 항목 fco_01a28f47-2456-7511-b4ed-13229e8337cc. [원 채팅](codex://threads/01a1ee1e-4ad4-7710-a3c6-40a9212b6722)에서 전달된 사용자 지시다. 원 발언 시각·항목 ID는 미제공이다.
- 사용자가 R-20261219-member-disconnect의 개별 응답 송신 제외를 철회했다. 현재 방의 호스트가 지정한 한 명에게만 실제 전송하고 그 멤버만 수신 콜백을 받는다. 전체 송신, 수신자별 전체·개별 호출 순서, 1.13.10의 단절 처리와 통지를 유지한다. 퇴장·재접속·방 전환 후 이전 접속용 응답을 전달하지 않는다. Mines 변경·게임 데이터·UGS 구현은 범위 밖이다.
- 73477a2 관찰. SteamNet.FlushResponses는 대기 응답을 꺼낼 때 승인 명단을 읽는다. 기존 RemovePendingPlayer는 그 뒤의 재시도 큐만 정리한다. AnonymousNet은 호스트에게도 응답을 전달하고 AnonymousServerAddResponse는 역직렬화 후 계정 ID로 현재 세션을 찾아 모든 원격 멤버에게 보낸다. Anonymous의 HashQueue는 동일한 항목을 합친다.
- 제안. Host.Send(response)를 유지하고 Host.SendTo(string playerId, MyNetResponse response)를 추가한다. 미지원 구현은 명시적으로 거부한다. 잘못된 대상은 전체 송신으로 대체하지 않는다. 전체·개별 응답은 한 큐에서 호출 순서대로 처리한다. 예약할 때 방과 해당 입장을 식별하고 전송·재시도·수신 시점까지 유효한지 대조한다. Anonymous에서는 구버전 서버가 개별 요청을 전체 송신으로 해석할 수 없도록 구분한다.
- 이전처럼 계획 제시 후 한 단계씩 승인받아 진행한다. 각 단계의 코드 diff는 HEAD 기준으로 단락마다 설명을 먼저 붙인다. 문서·프리팹은 요약만 한다. 사이드 패널을 열지 않으며 커밋·푸시·릴리스·직접 플레이는 별도 지시가 필요하다.

### 구현 검토 순서

1. [x] MyNetHostServiceInterface에 개별 송신 계약과 미지원 시 동작을 추가한다.
2. [x] Steam에서 같은 방·같은 ID의 재입장을 구분하고 이전 입장의 대기 응답을 정리한다.
3. [x] Steam의 전체·개별 송신을 같은 순서로 처리하고 대상별 재시도와 호스트 자체 수신을 구분한다.
4. [x] Anonymous에서 입장별 식별값을 발급해 방 갱신과 재입장에 반영하고 기존 단절 통지를 유지한다.
5. [x] Anonymous 서버에서 개별 송신을 구별해 호스트·방·입장을 검증한 뒤 지정된 접속 하나에만 중계한다.
6. [x] Anonymous 호스트와 멤버의 응답 큐를 연결해 호출 순서, 수신 대상, 방 전환 중 대기 응답 폐기를 확인한다.

## R-20261220-send-to-contract

- 기록 2026-12-20T02:16:02+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f4c-b6d5-7ea0-ae15-b82b8cf9001d 시작 Unix 1797700499, 사용자 항목 01a28f4c-d94a-7903-86c3-50f8009ae49b. 사용자가 1단계 진행을 승인했다. 개별 발언 시각은 미확인이다.
- MyNetHostServiceInterface.SendTo(string playerId, MyNetResponse response)의 기본 구현은 NotSupportedException을 던진다. 기존 구현과 Send(response)를 유지하며 개별 응답이 전체 송신으로 흘러가지 않게 한다. 현재 Steam·Anonymous도 기본 구현을 사용한다. 실제 전송은 후속 단계에 남았다.

## R-20261220-send-to-version

- 기록 2026-12-20T02:19:36+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f50-3d26-7103-a60a-331461e2e178 시작 Unix 1797700730, 사용자 항목 01a28f50-49d7-7850-899c-96c3088b916d. 개별 발언 시각은 미확인이다.
- 사용자가 1단계 커밋과 2단계 진행을 지시했다. 기존 MyNetHostServiceInterface에 개별 송신 메서드를 추가하므로 패치 버전을 1.13.10에서 1.13.11로 올렸다.

## R-20261220-steam-admission

- 기록 2026-12-20T02:24:01+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f50-3d26-7103-a60a-331461e2e178 시작 Unix 1797700730, 사용자 항목 01a28f50-49d7-7850-899c-96c3088b916d. 사용자 진행 지시와 시각 구분은 R-20261220-send-to-version과 같다.
- 1단계 b355564 확인. 2단계에서 Steam 호스트가 원격 멤버에게 입장을 승인할 때마다 순번을 부여한다. 응답 예약 당시의 마지막 순번과 같은 잠금으로 관리한다. 최초 전송은 예약 시점까지 입장해 여전히 남은 접속만 대상으로 한다. 퇴장·강퇴·단절·승인 취소 시에는 해당 순번과 재시도 대상을 지우며 방 전환 시에는 대기열도 비운다.
- 같은 ID가 명단에 남은 채 입장을 다시 요청하면 이전 재시도를 지우고 새 순번으로 승인한다. JoinRoomCoreAsync는 이미 입장한 방을 다시 조회할 때 입장 요청을 보내지 않는다. 호스트가 아직 Steam SDK에 넘기지 않은 응답을 구분하는 변경이며 패킷 형식은 유지했다. [Steam SDK의 동일 채널 송신 순서](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#SendMessageToUser)를 확인했다. 실제 재접속은 실행 미검증이다.

## R-20261220-admission-amend

- 기록 2026-12-20T02:28:21+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f58-6203-7242-bcb3-2368ada07c9f 시작 Unix 1797701263, 사용자 항목 01a28f58-8197-70d1-a5cc-0aac949be3b2. 개별 발언 시각은 미확인이다.
- 사용자는 2단계를 b355564에 합치고 3단계를 진행하도록 지시했다. 기존 SteamNet.cs의 응답 대기열 변경은 같은 패치에 포함하므로 1.13.11을 유지한다.

## R-20261220-steam-send-to

- 기록 2026-12-20T02:30:43+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f58-6203-7242-bcb3-2368ada07c9f 시작 Unix 1797701263, 사용자 항목 01a28f58-8197-70d1-a5cc-0aac949be3b2. 진행 지시와 시각 구분은 R-20261220-admission-amend와 같다.
- Steam SendTo는 기존 Send와 같은 대기열을 쓴다. 전체 송신만 내부 대상 ID가 비어 있다. 잘못된 Steam ID는 ArgumentException, 입장하지 않은 원격 멤버나 UseLocal에서의 원격 지정은 InvalidOperationException으로 거부한다. 자기 ID를 지정하면 자기 수신 콜백에만 전달한다.
- 원격 지정 시 예약 이후 재입장하지 않은 한 명만 기존 재시도 큐에 넣는다. 퇴장한 멤버의 개별 응답은 최초 전송 대기열에서도 제거한다. 기존 [Steam SDK 송신](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#SendMessageToUser)의 채널과 신뢰성 옵션을 유지한다. 패킷 형식을 바꾸지 않았고 실계정 실행은 미검증이다.

## R-20261220-steam-send-amend

- 기록 2026-12-20T02:32:30+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f5c-338e-7563-93fa-a174120e69bb 시작 Unix 1797701514, 사용자 항목 01a28f5c-4109-7c51-8e8f-a82c390e55bc. 개별 발언 시각은 미확인이다.
- 사용자는 3단계를 3763ab3에 합치고 4단계를 진행하도록 지시했다. 기존 SteamNet.cs에서 개별 송신을 연결한 같은 패치이므로 1.13.11을 유지한다.

## R-20261220-anonymous-admission

- 기록 2026-12-20T02:36:34+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f5c-338e-7563-93fa-a174120e69bb 시작 Unix 1797701514, 사용자 항목 01a28f5c-4109-7c51-8e8f-a82c390e55bc. 사용자 지시와 시각 구분은 R-20261220-steam-send-amend와 같다.
- 로컬 서버가 호스트 생성과 신규 입장 때만 PlayerData.AdmissionId를 발급한다. 같은 계정이 퇴장 후 재입장하면 새 순번을 받는다. 기존 멤버의 중복 입장 요청이나 필드 갱신에서는 순번을 유지한다. 직렬화 항목이 바뀌므로 기존 anonymous.md의 같은 버전 실행 조건에 따라 서버와 클라이언트를 함께 갱신해야 한다.
- 생성·입장·현재 방 조회·방 갱신에서 계정별 순번을 저장하고 방을 나갈 때 지운다. 내 순번이 다른 방 갱신은 무시한다. 1.13.10의 호스트 단절 통지와 일반 갱신 구분은 유지한다. 실행 검증과 개별 응답 중계는 아직 하지 않았다.

## R-20261220-anonymous-admission-amend

- 기록 2026-12-20T02:38:15+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f61-918c-7331-ab9f-58fe53ff22ac 시작 Unix 1797701865, 사용자 항목 01a28f61-a433-7430-bca1-84c6e015d7f1. 개별 발언 시각은 미확인이다.
- 사용자는 4단계를 58980e9에 합치고 5단계를 진행하도록 지시했다. 기존 Anonymous 파일의 입장 순번 변경을 같은 패치에 포함해 1.13.11을 유지한다.

## R-20261220-anonymous-relay

- 기록 2026-12-20T02:41:50+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f61-918c-7331-ab9f-58fe53ff22ac 시작 Unix 1797701865, 사용자 항목 01a28f61-a433-7430-bca1-84c6e015d7f1. 진행 지시와 시각 구분은 R-20261220-anonymous-admission-amend와 같다.
- 기존 HostResponse(4)와 수신자를 명시하는 RoomResponse(10)를 한 큐에서 처리한다. 새 패킷은 RoomId, HostAdmissionId, RecipientAdmissionIds, 직렬화된 MyNetResponse인 Payload를 담는다. 개별 송신에는 한 명의 순번만 담고 전체 송신에는 예약 시점 원격 멤버들의 순번을 담는다. 빈 목록은 누구에게도 보내지 않는다.
- 서버는 방과 호스트 입장을 확인하고 비동기 역직렬화 후 방 존속과 호스트 세션을 다시 대조한다. 지정한 입장 순번이 남아 있고 연결이 열려 있는 멤버에게만 같은 메시지를 보낸다. 기존 단절 정리는 연결 처리 루프에 맡긴다. 6단계에서 Anonymous 클라이언트가 새 패킷을 보내고 수신 시 자신의 현재 입장을 확인해야 한다. 실행 미검증이다.

## R-20261220-relay-amend

- 기록 2026-12-20T02:44:15+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f67-0636-7002-863f-4ac0724393c6 시작 Unix 1797702223, 사용자 항목 01a28f67-1664-75a0-aa0a-d6af16dcc540. 개별 발언 시각은 미확인이다.
- 사용자는 5단계를 83f2fab에 합치고 남은 구현을 한 번에 마치도록 지시했다. 기존 Anonymous 서버와 전송 코드 변경은 같은 패치에 포함해 1.13.11을 유지한다.

## R-20261220-anonymous-send-to

- 기록 2026-12-20T02:49:11+09:00. 기록·구현 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f67-0636-7002-863f-4ac0724393c6 시작 Unix 1797702223, 사용자 항목 01a28f67-1664-75a0-aa0a-d6af16dcc540. 사용자 지시와 시각 구분은 R-20261220-relay-amend와 같다.
- Anonymous의 Send와 SendTo가 같은 큐에 호출 시점의 원격 입장 순번을 저장한다. 전체 송신과 자기 지정만 호스트에게 전달한다. UseLocal에서는 원격 지정을 거부한다. 같은 응답 인스턴스를 여러 번 보내도 송신과 수신에서 호출 횟수가 유지되도록 두 응답 큐에서 중복 제거를 없앴다.
- 서버와 클라이언트를 같은 버전으로 실행한다. 두 송신 모두 RoomResponse(10)를 사용하며 지정한 입장만 서버가 중계한다. 멤버는 비동기 역직렬화 후 현재 방과 본인 입장 순번을 대조한다. 방이나 본인 입장이 바뀌거나 종료할 때 대기 응답을 지운다. 다른 멤버가 나가면 서버가 이전 순번을 제외하고 나머지 멤버에게 보낸다. 기존 멤버 단절 통지 경로를 유지했다. 6단계는 리뷰용 미커밋이며 컴파일과 실행은 미검증이다.

## R-20261220-send-to-amend

- 기록 2026-12-20T02:52:04+09:00. 기록·버전 판단 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f6d-7cf9-7221-be4a-11ffb4620481 시작 Unix 1797702647, 사용자 항목 01a28f6d-88e8-7b92-91e2-46f537c1e856. 개별 발언 시각은 미확인이다.
- 사용자가 6단계를 bef6261에 합친 뒤 R-20261219-anonymous-test처럼 임시 프로젝트에서 실행 검증하도록 지시했다. Anonymous 송수신은 기존 파일의 동작 변경이며 동일 작업의 마지막 단계여서 1.13.11을 유지한다. 테스트 코드는 패키지에 넣지 않는다.

## R-20261220-send-to-test

- 기록 2026-12-20T02:59:28+09:00. 검증 Codex /root, OOJJRS-PC, local. [현재 채팅](codex://threads/01a28bf5-9629-7d02-abce-f2b519903d77) 턴 01a28f6d-7cf9-7221-be4a-11ffb4620481 시작 Unix 1797702647, 사용자 항목 01a28f6d-88e8-7b92-91e2-46f537c1e856. 사용자 지시와 발언 시각 구분은 R-20261220-send-to-amend와 같다.
- 7cb4b3a의 Packages/src로 Unity 6000.6.0f1 Windows 플레이어를 빌드했다. 테스트 코드와 결과는 $Trash/sendto-7cb4b3a-20261220-0253에만 있다. 아래 실행별 하위 폴더의 result.txt에서 모두 PASS ALL을 확인했다.
- 20261220-025750-666. Anonymous 호스트와 두 멤버의 전체·개별·자기 지정 송신, 같은 객체 반복, 잘못된 대상 거부를 확인했다. 두 멤버의 처리 전 수신 큐와 실제 콜백 순서가 각각 일치했다. 수신 처리를 보류한 채 동일 연결로 재입장하거나 새 방으로 옮긴 뒤 이전 응답 콜백이 없었다.
- 20261220-025852-551. 송신 큐의 예약 항목을 임시로 보류하고 B를 강제 종료한 뒤 같은 ID의 새 플레이어가 입장하자 보류 항목을 다시 넣었다. B의 새 연결에는 새 개별·전체 응답만 도착했다. A는 이전 전체·개별 응답도 순서대로 받고 H만 단절 통지를 한 번 받았다. 20261220-025607-113에서 기존 단절, 복귀, 퇴장, 강퇴와 호스트 이탈도 통과했다.
- 20261220-025820-775. STEAMWORKS_NET을 켜고 가상 입장 정보를 넣은 SteamNet에서 실제 송신 큐와 재시도 대상, 순서, 동일 ID 재입장 시 이전 응답 제외를 확인했다. 실계정 간 Steam P2P 전송과 콜백은 검증하지 않았다.

## R-01a2cedc

- 2027-01-01T01:42:21Z Codex /root (windows-workspace) 기록·판단. [Mines 사용자 요청](codex://threads/01a2c9f6-c028-75c3-919f-0ca8e169ee2c#01a2ceda-f4ab-7ff2-9d3b-fea8f1910af9)을 [위임받은 스레드](codex://threads/01a2cedc-1c13-7d40-b077-08a7ccc0794f)의 턴 01a2cedc-42fb-7220-84a1-3eeec9ced20a는 2027-01-01T01:27:51Z 시작. 개별 발언 시각 미상.
- 080편의 강퇴 제한은 방장에 의해 명단에서 제거된 계정에만 적용한다. Steam 호스트의 방 세션과 Anonymous의 RoomSecret에 보관해 일반 단절·퇴장·비밀번호 오답과 분리한다. 강퇴 직후의 기존 NotFoundRoom 통지는 유지한다.
- Steam 6은 미지의 거절 코드를 사전 조회에서 무시하고 승인 응답에서 예외로 처리한다. 구 호스트의 재입장 허용도 막기 위해 7로 분리한다. Anonymous는 기존대로 모든 인스턴스의 버전을 맞춘다.

## R-01a2cedc-api

- 2027-01-01T01:47:05Z Codex /root (windows-workspace) 기록·판단. 출처와 발언 시각은 R-01a2cedc와 같다. [Steam 로비](https://partner.steamgames.com/doc/api/ISteamMatchmaking?l=english#LobbyChatUpdate_t)의 퇴장과 [P2P 연결](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages?l=english#AcceptSessionWithUser) 수명은 강퇴 기록과 분리한다. 직접 입장도 로비 참가 전에 호스트를 한 번 더 조회하고 최종 승인에서 재검사한다.
- Mines 연동 시 Hub.Net.Room의 CreateOrJoinResult.OnFailed와 RoomSwitchHandler.OnFailed에서 MyNetInterface.CatchInterface.FailureEnum.KickedFromRoom을 구분해야 한다. GetJoinInfoAsync 실패는 후자로 전달된다. JoinAsync·SwitchAsync 서명과 기존 0~10은 유지한다. AnonymousInstanceId를 바꾸면 다른 계정이다.
- /root/consumers의 로컬 조사에서 외부 소비자는 Mines만 확인했다. 현행 1.13.11 기준 기존 파일의 동작 변경이므로 차기 패치 후보는 1.13.12다. 별도 승인으로 패키지를 배포한 뒤 Mines 잠금을 새 리비전에 맞추고 Steam 참가자 전원, Anonymous 서버와 클라이언트를 함께 갱신한다.

## R-01a2cedc-review

- 2027-01-01T01:48:51Z Codex /root (windows-workspace) 기록. 출처는 R-01a2cedc와 같다. StyleReview가 file:src를 인식하지 못해 동일 런타임 사본으로 기준을 등록했다. 호출 그래프 한도로 자동 판정 전 중단되어 /root/review가 원본 8개 파일 변경분과 실제 경로를 독립 검토했다. 실행 검증은 하지 않았다.
- 수정 필요 1건. SteamNet.cs의 JoinRoomCoreAsync(1646)가 입장 전 조회를 기다린다. 다른 멤버가 초대 발송을 확정하거나 취소하지 않으면 UpdateJoinInfoRequests에서 일반 참가도 대기하다 15초 후 OnException으로 실패할 수 있다. 입장용 강퇴 확인을 비밀번호 면제 안내 대기와 분리하고 최종 승인 검사는 유지해야 한다. 지적 후 미수정이다.

## R-01a2cedc-check

- 2027-01-01T01:50:46Z Codex /root (windows-workspace) 기록·판단. R-01a2cedc의 [Mines 스레드](codex://threads/01a2c9f6-c028-75c3-919f-0ca8e169ee2c)에서 같은 턴에 수정과 재검토를 요청했다. 항목 ID와 개별 발언 시각 미상.
- R-01a2cedc-review 후속. 프로토콜 7 안에서 가입용 AdmissionCheckRequest와 비밀번호 안내용 JoinInfoRequest를 구분한다. 강퇴는 먼저 거절하고, 초대 확정이 비밀번호 필요 여부를 바꿀 때만 안내 응답을 보류한다. 실제 승인은 기존 호스트 검사에 맡긴다.

## R-01a2cedc-result

- 2027-01-01T01:55:22Z Codex /root (windows-workspace) 기록. 출처는 R-01a2cedc-check와 같다. 자동 호출 분석은 STEAMWORKS_NET 조건에서 중단됐다. /root/steam_review가 원본 전체 변경과 수정분을 독립 정적 검토해 통과 판정했다. R-01a2cedc-review 지적은 해소됐다. 빌드와 실제 네트워크는 미검증이다.
- SteamNet에서 미확정 초대는 강퇴 확인을 지연시키지 않는다. 최종 입장은 비밀번호 불일치 시 초대 권한으로 해결될 여지가 있는 경우만 보류한다. 개별 응답 송신과 단절 통지 경로는 유지했다.

## R-01a2cefd-version

- 2027-01-01T02:06:35Z Codex /root (windows-workspace) 기록. [사용자 버전 지정](codex://threads/01a2cedc-1c13-7d40-b077-08a7ccc0794f#01a2cefd-cbca-7ca1-935d-12c742672c22), 턴 01a2cefd-99b8-71c2-8dd3-0a9f07ac3bd5 시작 2027-01-01T02:04:16Z, 개별 발언 시각 미상. 사용자가 R-01a2cedc-api의 후보 1.13.12를 확정해 Packages/src/package.json에 적용했다. 이전 개별 송신과 단절 테스트는 이번 재입장 차단의 실행 검증에 포함되지 않는다.
