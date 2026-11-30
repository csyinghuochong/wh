using System;

namespace ET
{
    public class G2M_RequestEnterGameStateHandler : AMActorLocationRpcHandler<Unit, G2M_RequestEnterGameState, M2G_RequestEnterGameState>
    {
        protected override async ETTask Run(Unit unit, G2M_RequestEnterGameState request, M2G_RequestEnterGameState response, Action reply)
        {
            try
            {
                if (request.GateSessionActorId != 0 && request.GateSessionActorId != -1)  //重连
                {
                    unit.GetComponent<DBSaveComponent>().OnRelogin(request.GateSessionActorId);
                }
                if(request.GateSessionActorId == 0)  //重登：完成存档后摘位置并销毁 Unit
                {
                    // 旧角色完成存档、清缓存和销毁后才回包，避免重登加载到处理中间态。
                    await unit.GetComponent<DBSaveComponent>().OnDisconnect();
                }
                if (request.GateSessionActorId == -1) //查询
                {
                    response.Message = "玩家在线: {unit.Id}";
                }
            }
            catch (Exception ex)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                response.Message = ex.ToString();
                if (Log.IsDebugEnabled)
                {
                    Log.Debug($" {unit.Id}  {ex.ToString()}");
                }
            }
            reply();
        }
    }
}
