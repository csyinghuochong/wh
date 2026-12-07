using System;

namespace ET
{


	/// <summary>
	/// 宠物培养
	/// </summary>
	[ActorMessageHandler]
	public class C2M_PetCultivateHandler : AMActorLocationRpcHandler<Unit, C2M_PetCultivate, M2C_PetCultivate>
	{
		protected override async ETTask Run(Unit unit, C2M_PetCultivate request, M2C_PetCultivate response, Action reply)
		{
			PetComponentServer pet = unit.GetComponent<PetComponentServer>();
			BagComponentServer bag = unit.GetComponent<BagComponentServer>();
			PetInfo petInfo = pet.GetPetInfo(request.PetInfoId);
			if (petInfo == null)
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
				reply();
				return;
			}

			BagInfo bagInfo = bag.GetItemByUId(request.BagInfoID);
			if (bagInfo == null || bagInfo.ItemType != ItemBigType.Type_Item || !ItemNewHelper.IsValideBagLoc(bagInfo.Loc))
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
				reply();
				return;
			}

			if (!LDItemCategory.Instance.Contain(bagInfo.ItemID))
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
				reply();
				return;
			}

			LDItem ldItem = LDItemCategory.Instance.Get(bagInfo.ItemID);
			if (ldItem.ItemType != ItemTypeEnum.SubType_PetZiZhi_FG_38)
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
				reply();
				return;
			}

			int costNum = request.CostItemNum > 0 ? request.CostItemNum : 1;
			if (bagInfo.ItemNum < costNum)
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
				return;
			}

			if (ldItem.SumUseNum > 0 && PetHelper.GetEatItemNum(petInfo, ldItem.Id) + costNum > ldItem.SumUseNum)
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_Over_UseTime);
				reply();
				return;
			}

			int eatError = PetHelper.EatAptitudeItem(petInfo, ldItem, costNum);
			if (eatError != ErrorCode.ERR_Success)
			{
				response.Error = eatError;
				reply();
				return;
			}

			// 只扣除客户端选中的材料格子，不按配置 ID 消耗其它同类格子。
			if (!bag.OnCostItemData(bagInfo.BagInfoID, costNum, (ItemLocType)bagInfo.Loc))
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
				return;
			}

			// 扣道具成功后记录吃丹情况（供合体退药、SumUseNum 限次统计）
			PetHelper.AddEatItem(petInfo, ldItem.ItemType, ldItem.Id, costNum);

			pet.UpdatePetAttribute(petInfo, true);
			response.PetInfo = petInfo;
			reply();
			await ETTask.CompletedTask;
		}
	}
}
