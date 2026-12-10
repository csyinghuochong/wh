using System;
using System.Collections.Generic;

namespace ET
{
    public class C2R_LoginAccountHandler : AMRpcHandler<C2R_LoginAccount, R2C_LoginAccount>
    {
        // 登录时是否自动创建不存在的账号；关闭时由客户端单独请求注册。
        private const bool AutoRegisterOnLogin = false;
        
        protected override async ETTask Run(Session session, C2R_LoginAccount request, R2C_LoginAccount response, Action reply)
        {
            try
            {
                request.AccountName = request.AccountName.Trim().ToLower();
                request.Password = request.Password.Trim().ToLower();
                
                if (session.DomainScene().SceneType != SceneType.Realm)
                {
                    Log.Error($"LoginTest C2A_LoginAccount请求的Scene错误，当前Scene为：{session.DomainScene().SceneType}");
                    session.Dispose();
                    return;
                }
                session.RemoveComponent<SessionAcceptTimeoutComponent>();
               
                if (session.GetComponent<SessionLockingComponent>() != null)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    session.Disconnect().Coroutine();
                    return;
                }

                if (string.IsNullOrEmpty(request.AccountName) || string.IsNullOrEmpty(request.Password))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    session.Disconnect().Coroutine();
                    return;
                }
                if (request.AccountName.Contains("请选择一种登录方式") 
                    || request.AccountName.Contains("一键登陆"))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    response.Message = "请联系qq136087482处理";
                    reply();
                    session.Disconnect().Coroutine();
                    return;
                }

                if (session.DomainScene().GetComponent<PlayerInfoListComponent>().IsArchiveing(request.AccountName, 0))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    session.Disconnect().Coroutine();
                    reply();
                    return;
                }
                

                if (request.Password == "3" || request.Password == "4")
                {
                    if (request.AccountName.Length < 3)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        session.Disconnect().Coroutine();
                        return;
                    }
                    string head = request.AccountName.Substring(0, 3);
                    if (GMHelp.IllegalPhone.Contains(head))
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        session.Disconnect().Coroutine();
                        return;
                    }
                }
                
                long sessionId  = session.InstanceId;
                
                using (session.AddComponent<SessionLockingComponent>())
                {
                    using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.LoginAccount, request.AccountName.Trim().GetHashCode()))
                    {
                        List<DBCenterAccountInfo> centerAccountInfoList = await Game.Scene.GetComponent<DBComponent>().Query<DBCenterAccountInfo>(CommonConfig.CenterZoneId, d => d.Account.Equals(request.AccountName));
                        DBCenterAccountInfo dbcenterAccountInfo = null;
                        if (centerAccountInfoList != null && centerAccountInfoList.Count > 0)
                        {
                            dbcenterAccountInfo = centerAccountInfoList[0];
                        }
                        if (dbcenterAccountInfo != null)
                        {
                            if (dbcenterAccountInfo.Password != request.Password)
                            {
                                int code = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Wrong_Password);
                                response.Error = code;
                                reply();
                                session.Disconnect().Coroutine();
                                dbcenterAccountInfo.Dispose();
                                return;
                            }

                            for (int i = dbcenterAccountInfo.RoleList.Count- 1; i >= 0; i--)
                            {
                                if (!LDOccupationCategory.Instance.Contain(dbcenterAccountInfo.RoleList[i].PlayerOcc))
                                {
                                    dbcenterAccountInfo.RoleList.RemoveAt(i);   
                                }
                            }

                            await Game.Scene.GetComponent<DBComponent>().Save(CommonConfig.CenterZoneId, dbcenterAccountInfo);
                        }

                        
                        if (dbcenterAccountInfo == null && !AutoRegisterOnLogin)
                        {
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Unregister);
                            reply();
                            session.Disconnect().Coroutine();
                            return;
                        }

                        // 开启自动注册时，没有账号则创建。
                        if (dbcenterAccountInfo == null)
                        {
                            await RegisterAccountHelper.RegisterAccount(session.DomainScene(), request.AccountName, request.Password,
                                request.LoginType, request.DeviceID);
                            
                            centerAccountInfoList = await Game.Scene.GetComponent<DBComponent>().Query<DBCenterAccountInfo>(session.DomainZone(), d => d.Account == request.AccountName && d.Password == request.Password);
                            dbcenterAccountInfo = centerAccountInfoList[0];
                        }
                       
                        if (sessionId != session.InstanceId || session.IsDisposed || session.DomainZone() == 0)
                        {
                            Log.Console($"session.IsDisposed.loginaccounthandler: {request.AccountName}");
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                            reply();
                            session.Disconnect().Coroutine();
                            return;
                        }
                        
                        //if (dbcenterAccountInfo.DeviceID != request.DeviceID)
                        //{
                        //    Log.Console($"LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail): {request.AccountName}");
                        //    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        //    reply();
                        //    session.Disconnect().Coroutine();
                        //    return;
                        //}
                        
                        CenterServerComponent centerServerComponent = session.DomainScene().GetComponent<CenterServerComponent>();
                        bool IsHoliday = centerServerComponent.IsHoliday;
                        bool StopServer = centerServerComponent.StopServer;
                        if (StopServer)
                        {
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Stop_Server);
                            reply();
                            return;
                        }
                        
                        PlayerInfo centerPlayerInfo = dbcenterAccountInfo.PlayerInfo;

                        if (centerPlayerInfo.RealNameV2 == 0)
                        {
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Not_Real_Name);
                            response.AccountId = dbcenterAccountInfo.Id;
                            reply();
                            session.Disconnect().Coroutine();
                            return;
                        }
                        if (session.IsDisposed || session.DomainZone() == 0)
                        {
                            Log.Console($"session.IsDisposed.loginaccounthandler2: {request.AccountName}");
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                            reply();
                            session.Disconnect().Coroutine();
                            return;
                        }
                        //防沉迷相关
                        string idCardNo = centerPlayerInfo.IdCardNo;
                        int canLogin = CanLogin(idCardNo, IsHoliday, request.LoginType);
                        if (canLogin != ErrorCode.ERR_Success && !ServerHelper.IsGoogleServer(session.DomainZone()))
                        {
                            response.Error = canLogin;
                            reply();
                            session.Disconnect().Coroutine();
                            return;
                        }

                        TokenComponent tokenComponent = session.DomainScene().GetComponent<TokenComponent>();
                        string queueToken = tokenComponent.Get(dbcenterAccountInfo.Id);

                     
                        //long onlineNumber = 10000;
                        //int maxNumber = GlobalValueConfigCategory.Instance.OnLineLimit;
                        //Log.Console($" {session.DomainZone()} ---  onlineNumber:{onlineNumber}");
                        //排队功能
                        
                        //请求登录中心服查询有没有同账号玩家登录[uwa]
                        //StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), "LoginCenter");
                        //long loginCenterInstanceId = startSceneConfig.InstanceId;
                        long loginCenterInstanceId = StartSceneConfigCategory.Instance.LoginCenterConfig.InstanceId;//踢掉进入gate的玩家
                        var loginAccountResponse = (L2A_LoginAccountResponse)await ActorMessageSenderComponent.Instance.Call(loginCenterInstanceId, new A2L_LoginAccountRequest() { AccountId = dbcenterAccountInfo.Id, Relink = request.Relink });

                        if (session.IsDisposed)
                        { 
                            return;
                        }

                        if (loginAccountResponse.Error != ErrorCode.ERR_Success)
                        {
                            response.Error = loginAccountResponse.Error;

                            reply();
                            session?.Disconnect().Coroutine();
                            dbcenterAccountInfo?.Dispose();
                            return;
                        }
                        //AccountSessionsComponent.Remove 需要在适当的时候移除
                        AccountSessionsComponent accountSessionsComponent = session.DomainScene().GetComponent<AccountSessionsComponent>();
                        long accountSessionInstanceId = accountSessionsComponent.Get(dbcenterAccountInfo.Id);
                        Session otherSession = Game.EventSystem.Get(accountSessionInstanceId) as Session;
                        if (otherSession != null)
                        {
                            Log.Debug($"LoginTest C2A_LoginAccount.ERR_OtherAccountLogin1 account.Id: {dbcenterAccountInfo.Id}");
                            otherSession?.Send(new A2C_Disconnect() { Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Other_Account_Login) });                 //踢accout服的玩家下线
                            otherSession?.Disconnect().Coroutine();
                        }
                      
                        accountSessionsComponent.Add(dbcenterAccountInfo.Id, session.InstanceId);
                        session.AddComponent<AccountCheckOutTimeComponent, long>(dbcenterAccountInfo.Id);   //自己在账号服只能停留600秒

                        string Token = TimeHelper.ServerNow().ToString() + RandomHelper.RandomNumber(int.MinValue, int.MaxValue).ToString();
                        tokenComponent.Remove(dbcenterAccountInfo.Id);    //Token也是保留十分钟
                        tokenComponent.Add(dbcenterAccountInfo.Id, Token);

                        response.RoleLists.Clear();
                        bool cooldownExpired = false;
                        long now = TimeHelper.ServerNow();
                        for (int i = 0; i < dbcenterAccountInfo.RoleList.Count; i++)
                        {
                            CreateRoleInfo createRoleInfo = dbcenterAccountInfo.RoleList[i];
                            if (createRoleInfo.State != (int)RoleInfoState.Freeze
                                && createRoleInfo.Cooldown > 0
                                && now >= createRoleInfo.Cooldown)
                            {
                                response.Error = await RoleDeleteHelper.RemoveRelations(createRoleInfo);
                                if (response.Error != ErrorCode.ERR_Success)
                                {
                                    reply();
                                    return;
                                }

                                createRoleInfo.State = (int)RoleInfoState.Freeze;
                                cooldownExpired = true;
                            }

                            if (createRoleInfo.ServerId != request.ServerId
                                || createRoleInfo.State == (int)RoleInfoState.Freeze)
                            {
                                continue;
                            }
                            if (!LDOccupationCategory.Instance.Contain(createRoleInfo.PlayerOcc))
                            {
                                continue;
                            }
                            if (createRoleInfo.CreateTime <= 1787223600000)
                            {
                                continue;
                            }

                            CreateRoleInfo roleList = CloneHelper.ShallowClone(createRoleInfo);
                            RoleInfoComponentServer roleInfoComponentServer = await DBHelper.GetComponent<RoleInfoComponentServer>(createRoleInfo.ServerId,createRoleInfo.UserID);
                            if (roleInfoComponentServer == null)
                            {
                                response.RoleLists.Add(roleList);
                                continue;
                            }

                            NumericComponent numericComponent =await DBHelper.GetComponent<NumericComponent>(createRoleInfo.ServerId,createRoleInfo.UserID);
                            BagComponentServer bagComponentServer =await DBHelper.GetComponent<BagComponentServer>(createRoleInfo.ServerId,createRoleInfo.UserID);
                            if (numericComponent == null || bagComponentServer == null)
                            {
                                response.RoleLists.Add(roleList);
                                continue;
                            }
                            
                            roleList.PlayerLv = roleInfoComponentServer.RoleInfo.Lv;
                            roleList.FashionIds = bagComponentServer.FashionEquipList;
                            // 角色列表里的 WeaponId 之前从没赋过值，恒为 0，选角界面因此不显示武器
                            roleList.WeaponId = bagComponentServer.GetWuqiItemId();
                            
                            response.RoleLists.Add(roleList);
                        }

                        if (cooldownExpired)
                        {
                            await Game.Scene.GetComponent<DBComponent>().Save(CommonConfig.CenterZoneId, dbcenterAccountInfo);
                        }
                      
                        response.RelinkRecord = CommonConfig.RelinkRecordUsers.Contains(request.AccountName) ? 1 : 0;
                        response.TodayCreateRole = dbcenterAccountInfo.TodayCreateRole();
                        response.TaprepRequest = dbcenterAccountInfo.TaprepRequest;
                        response.PlayerInfo = centerPlayerInfo;
                        response.AccountId = dbcenterAccountInfo.Id;
                        response.ClintFindPath = 1;
                        response.Token = Token;
                       
                        for (int r = 0; r < response.PlayerInfo.RechargeInfos.Count; r++) 
                        {
                            response.PlayerInfo.RechargeInfos[r].OrderInfo = String.Empty;
                        }
                        dbcenterAccountInfo?.Dispose();
                        reply();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        /// <summary>实名登录未满16岁禁止进入；16至未满18岁仅在允许日20:00至21:00登录，返回Word_Prompt业务码，由客户端转换显示文案。</summary>
        public int CanLogin(string identityCard, bool isHoliday, int thirdlogin)
        {
            if (thirdlogin == LoginTypeEnum.Google
                || thirdlogin == LoginTypeEnum.TikTok
                || thirdlogin == LoginTypeEnum.TikTokGuanFu)
            {
                return ErrorCode.ERR_Success; 
            }

            int age = IDCardHelper.GetBirthdayAgeSex(identityCard);
            if (age < 16)
            {
                // 登录失败时暂用812标识未满16岁，客户端显示Word 11308。
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_AntiAddiction_OverTime);
            }
            if (age >= 18)
            {
                return ErrorCode.ERR_Success;
            }
            DateTime dateTime = TimeHelper.DateTimeNow();
            if (isHoliday && dateTime.Hour == 20)
            {
                return ErrorCode.ERR_Success;
            }
            return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_AntiAddiction_Nologgin);
        }

    }
}
