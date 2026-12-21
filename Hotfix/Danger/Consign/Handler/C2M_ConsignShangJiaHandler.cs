using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_ConsignShangJiaHandler : AMActorLocationRpcHandler<Unit, C2M_ConsignShangJiaRequest, M2C_ConsignShangJiaResponse>
    {

		protected override async ETTask Run(Unit unit, C2M_ConsignShangJiaRequest request, M2C_ConsignShangJiaResponse response, Action reply)
		{
           
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Sell, unit.Id))
			{
				if (request.ConsignItemInfo?.BagInfo == null 
					|| request.ConsignItemInfo.BagInfo.ItemNum <= 0)
                {
                    Log.Error($"C2M_PaiMaiSellRequest 1");
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
					return;
				}
				long allprice = (long)request.ConsignItemInfo.BagInfo.ItemNum * request.ConsignItemInfo.Price;
                if (allprice < 0)
                {
                    Log.Error($"C2M_PaiMaiSellRequest 2");
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }


                RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
                BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();

                //获取时间戳
                long currentTime = TimeHelper.ServerNow();

                //获取出售数据
                long paimaiItemId = IdGenerater.Instance.GenerateId();
				request.ConsignItemInfo.Id = paimaiItemId;

                request.ConsignItemInfo.PlayerName = roleInfoComponentServer.RoleInfo.Name;
				request.ConsignItemInfo.UserId = roleInfoComponentServer.RoleInfo.UserId;
                request.ConsignItemInfo.Account = roleInfoComponentServer.Account;
                request.ConsignItemInfo.SellTime = currentTime;
                if (string.IsNullOrEmpty(request.ConsignItemInfo.TargetPlayer)
                    && !string.IsNullOrEmpty(request.TargetPlayer))
                {
                    request.ConsignItemInfo.TargetPlayer = request.TargetPlayer;
                }

                request.ConsignItemInfo.TargetUserId = 0;
                if (!string.IsNullOrEmpty(request.ConsignItemInfo.TargetPlayer))
                {
                    int homeZone = UnitZoneHelper.GetHomeZone(unit);
                    string targetName = request.ConsignItemInfo.TargetPlayer;
                    List<RoleInfoComponentServer> targetRoles = await Game.Scene.GetComponent<DBComponent>()
                            .Query<RoleInfoComponentServer>(homeZone, d => d.RoleInfo.Name == targetName);
                    if (targetRoles == null || targetRoles.Count == 0)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    long targetUserId = targetRoles[0].RoleInfo.UserId;
                    if (targetUserId <= 0)
                    {
                        targetUserId = targetRoles[0].Id;
                    }

                    if (targetUserId == roleInfoComponentServer.RoleInfo.UserId)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    request.ConsignItemInfo.TargetUserId = targetUserId;
                }

                int days = ConsignHelper.NormalizeConsignDays((int)request.ConsignItemInfo.OverTime);
                request.ConsignItemInfo.OverTime = days;

                request.ConsignItemInfo.BelongId = ConsignHelper.GetConsignBelongId(request.ConsignItemInfo.BagInfo);
                if (request.ConsignItemInfo.BelongId <= 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    return;
                }

				//对比出售数量和道具是否匹配
				BagInfo requested = request.ConsignItemInfo.BagInfo;
				long bagInfoId = requested.BagInfoID;
				BagInfo bagInfo = bagComponentServer.GetItemByUId(bagInfoId);
				if (bagInfo == null || !ItemNewHelper.IsValideBagLoc(bagInfo.Loc))
				{
					Console.WriteLine($"[寄售上架][道具不足] 原因={(bagInfo == null ? "找不到实例" : "背包位置无效")} UserId={unit.Id} BagInfoID={bagInfoId} ItemID={requested.ItemID} 请求Loc={requested.Loc} 实际Loc={bagInfo?.Loc}");
					WordHelper.SetShortageError(response, requested.ItemType, requested.ItemID);
                    reply();
					return;
				}
				if (bagInfo.ItemNum < request.ConsignItemInfo.BagInfo.ItemNum
                    || bagInfo.ItemType != request.ConsignItemInfo.BagInfo.ItemType
                    || bagInfo.ItemID != request.ConsignItemInfo.BagInfo.ItemID)
				{
					Console.WriteLine($"[寄售上架][道具不足] 原因=数量不足或道具不匹配 UserId={unit.Id} BagInfoID={bagInfoId} Loc={bagInfo.Loc} 请求(Type,ID,Num)=({requested.ItemType},{requested.ItemID},{requested.ItemNum}) 实际(Type,ID,Num)=({bagInfo.ItemType},{bagInfo.ItemID},{bagInfo.ItemNum})");
					WordHelper.SetShortageError(response, requested.ItemType, requested.ItemID);
                    reply();
					return;
				}

				if (!ItemTradeStatus.IsTradable(bagInfo.GetTradeStatus()))
				{
					response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);      //道具绑定
					reply();
					return;
				}

                // 上架费按金币配置，Item 4 的余额、扣款和退款都按铜币结算。
                long serviceFee = ConsignHelper.GetConsignServiceFee(days) * ConsignHelper.WantBuyCopperPerGold;
                long gold = serviceFee > 0 ? bagComponentServer.GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) : 0;
                if (gold < serviceFee)
                {
                    Console.WriteLine($"[寄售上架][道具不足] 原因=上架费不足 UserId={unit.Id} BagInfoID={bagInfoId} ItemID={bagInfo.ItemID} Days={days} 余额={gold}铜 上架费={serviceFee}铜");
                    WordHelper.SetShortageError(response, ItemBigType.Type_Item, ResourceItemId.Gold);
                    reply();
                    return;
                }

				int sellNum = request.ConsignItemInfo.BagInfo.ItemNum;
                request.ConsignItemInfo.BagInfo = CloneHelper.DeepClone(bagInfo);
                request.ConsignItemInfo.BagInfo.ItemNum = sellNum;
				int sellItemId = bagInfo.ItemID;
				if (!bagComponentServer.OnCostItemData(bagInfoId, sellNum, (ItemLocType)bagInfo.Loc))
				{
					Console.WriteLine($"[寄售上架][道具不足] 原因=扣除失败 UserId={unit.Id} BagInfoID={bagInfoId} ItemID={bagInfo.ItemID} Loc={bagInfo.Loc} 请求数量={sellNum} 实际数量={bagInfo.ItemNum}");
					WordHelper.SetShortageError(response, bagInfo.ItemType, bagInfo.ItemID);
                    reply();
					return;
				}

				if (serviceFee > 0)
				{
					roleInfoComponentServer.UpdateRoleData(UserDataType.ItemResource, (-serviceFee).ToString(), true, ItemGetWay.PaiMaiSell, itemId: ResourceItemId.Gold);
				}

				//发送对应拍卖行信息
				long paimaiServerId = DBHelper.GetPaiMaiServerId(unit);
				Consign2M_ShangJiaResponse r_GameStatusResponse = (Consign2M_ShangJiaResponse)await ActorMessageSenderComponent.Instance.Call
					(paimaiServerId, new M2Consign_ShangJiaRequest()
					{
						UnitID = unit.Id,
						ConsignItemInfo = request.ConsignItemInfo,
						PaiMaiTodayGold = 0,
					});

				if (r_GameStatusResponse.Error != ErrorCode.ERR_Success)
				{
					BagInfo current = bagComponentServer.GetItemByLoc((ItemLocType)bagInfo.Loc, bagInfoId);
					M2C_RoleBagUpdate bagUpdate = new M2C_RoleBagUpdate();
					if (current != null)
					{
						current.ItemNum += sellNum;
						bagUpdate.BagInfoUpdate.Add(current);
					}
					else
					{
						bagInfo.ItemNum = sellNum;
						bagComponentServer.GetItemByLoc((ItemLocType)bagInfo.Loc).Add(bagInfo);
						bagUpdate.BagInfoAdd.Add(bagInfo);
					}

					MessageHelper.SendToClient(unit, bagUpdate);
					if (serviceFee > 0)
					{
						roleInfoComponentServer.UpdateRoleData(UserDataType.ItemResource, serviceFee.ToString(), true, ItemGetWay.PaiMaiSell, itemId: ResourceItemId.Gold);
					}

					response.Error = r_GameStatusResponse.Error;
					reply();
					return;
				}

                MailHelp.SendConsignDesignateMail(request.ConsignItemInfo).Coroutine();
				unit.GetComponent<TaskComponentServer>().OnConsignShangJia();
				response.ConsignItemInfo = request.ConsignItemInfo;
				LogHelper.LogWarning(response.ConsignItemInfo.PlayerName + "上架道具：" + sellItemId + "数量" + sellNum + "时间戳:" + currentTime.ToString(), true);
                response.Error = r_GameStatusResponse.Error;
				reply();
				await ETTask.CompletedTask;
			}
		}
	}
}
