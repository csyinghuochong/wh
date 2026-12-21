using System;

namespace ET
{
	//技能通用操作
    [ActorMessageHandler]
    public class C2M_SkillOperationHandler : AMActorLocationRpcHandler<Unit, C2M_SkillOperation, M2C_SkillOperation>
    {
		protected override async ETTask Run(Unit unit, C2M_SkillOperation request, M2C_SkillOperation response, Action reply)
		{
            //request.OperationType  = 1 重置技能点
            //request.OperationType  = 2 重置职业
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            SkillSetComponentServer skillSetComponentServer = unit.GetComponent<SkillSetComponentServer>();
            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            RoleInfo roleInfo = roleInfoComponentServer.RoleInfo;
            int level = roleInfo.Lv;
			int sp = (int)unit.GetComponent<BagComponentServer>().GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Sp);
			switch (request.OperationType)
			{
				case 1:
                    int needGold = int.Parse(LDGlobalValueCategory.Instance.Get(20).Value);
                    if (unit.GetComponent<BagComponentServer>().GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) < needGold)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                        reply();
                        return;
                    }

                    roleInfoComponentServer.UpdateRoleData(UserDataType.ItemResource, (needGold * -1).ToString(), itemId: ResourceItemId.Gold);
					roleInfoComponentServer.UpdateRoleData(UserDataType.ItemResource, (level - sp).ToString(), itemId: ResourceItemId.Sp);
					skillSetComponentServer.OnSkillReset(true);
					break;
				case 2:

                    int toOcc = 0;
                    try
                    {
                        toOcc = int.Parse(request.OperationValue);
                    }
                    catch (Exception ex)
                    { 
                        Log.Error(ex);
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    if (!LDOccupation_TransferCategory.Instance.Contain(toOcc))
                    {
                        Log.Error($"C2M_ChangeOccTwoRequest.1");
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                        reply();
                        return;
                    }
                    break;
                case 3:
                   
                    break;
                case 4:
                    //unit.GetComponent<NumericComponent>().ApplyValue(NumericType.GemWarehouseOpen, 1);
                    break;
			}

			reply();
			await ETTask.CompletedTask;
		}
	}
}
