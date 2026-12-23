using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_ConsignShangJiaHandler : AMActorLocationRpcHandler<Unit, C2M_ConsignShangJiaRequest, M2C_ConsignShangJiaResponse>
    {

		protected override async ETTask Run(Unit unit, C2M_ConsignShangJiaRequest request, M2C_ConsignShangJiaResponse response, Action reply)
		{
            // 先记录原始请求，再按校验、扣款、交易服入库、失败回退的顺序打印，便于跨服核对同一笔上架。
            string logContext = $"Zone={unit.DomainZone()} UserId={unit.Id} RpcId={request.RpcId} BagInfoID={request.ConsignItemInfo?.BagInfo?.BagInfoID} ItemType={request.ConsignItemInfo?.BagInfo?.ItemType} ItemID={request.ConsignItemInfo?.BagInfo?.ItemID}";
            Console.WriteLine($"[寄售上架][收到请求] {logContext} Num={request.ConsignItemInfo?.BagInfo?.ItemNum} Price={request.ConsignItemInfo?.Price} ItemFlags={request.ConsignItemInfo?.BagInfo?.ItemFlags} Loc={request.ConsignItemInfo?.BagInfo?.Loc} 请求BelongId={request.ConsignItemInfo?.BelongId} Days={request.ConsignItemInfo?.OverTime} TargetPlayer={request.ConsignItemInfo?.TargetPlayer} 请求TargetPlayer={request.TargetPlayer}");
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Sell, unit.Id))
			{
				if (request.ConsignItemInfo?.BagInfo == null 
					|| request.ConsignItemInfo.BagInfo.ItemNum <= 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    Console.WriteLine($"[寄售上架][拒绝] 原因=缺少道具数据或数量无效 {logContext} Error={response.Error}");
                    reply();
					return;
				}
                if (!ConsignHelper.TryGetTradeTotalPrice(request.ConsignItemInfo.Price, request.ConsignItemInfo.BagInfo.ItemNum, out long allprice)
                    || request.ConsignItemInfo.Price <= 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    Console.WriteLine($"[寄售上架][拒绝] 原因=总价无效 {logContext} TotalPrice={allprice} Error={response.Error}");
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
                        Console.WriteLine($"[寄售上架][拒绝] 原因=指定买家不存在 {logContext} HomeZone={homeZone} TargetPlayer={targetName} Error={response.Error}");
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
                        Console.WriteLine($"[寄售上架][拒绝] 原因=指定买家是自己 {logContext} TargetUserId={targetUserId} Error={response.Error}");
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
                    Console.WriteLine($"[寄售上架][拒绝] 原因=服务端道具配置未设置交易归属或配置不存在 {logContext} 服务端BelongId={request.ConsignItemInfo.BelongId} Error={response.Error}");
                    reply();
                    return;
                }

				//对比出售数量和道具是否匹配
				BagInfo requested = request.ConsignItemInfo.BagInfo;
				long bagInfoId = requested.BagInfoID;
				BagInfo bagInfo = bagComponentServer.GetItemByUId(bagInfoId);
				if (bagInfo == null || !ItemNewHelper.IsValideBagLoc(bagInfo.Loc))
				{
					WordHelper.SetShortageError(response, requested.ItemType, requested.ItemID);
                    Console.WriteLine($"[寄售上架][道具不足] 原因={(bagInfo == null ? "找不到实例" : "背包位置无效")} {logContext} 请求Loc={requested.Loc} 实际Loc={bagInfo?.Loc} Error={response.Error}");
                    reply();
					return;
				}
				if (bagInfo.ItemNum < request.ConsignItemInfo.BagInfo.ItemNum
                    || bagInfo.ItemType != request.ConsignItemInfo.BagInfo.ItemType
                    || bagInfo.ItemID != request.ConsignItemInfo.BagInfo.ItemID)
				{
					WordHelper.SetShortageError(response, requested.ItemType, requested.ItemID);
                    Console.WriteLine($"[寄售上架][道具不足] 原因=数量不足或道具不匹配 {logContext} Loc={bagInfo.Loc} 请求Num={requested.ItemNum} 实际(Type,ID,Num)=({bagInfo.ItemType},{bagInfo.ItemID},{bagInfo.ItemNum}) Error={response.Error}");
                    reply();
					return;
				}

				if (!ItemTradeStatus.IsTradable(bagInfo.GetTradeStatus()))
				{
					response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);      //道具绑定
                    Console.WriteLine($"[寄售上架][拒绝] 原因=道具实际交易状态不允许上架 {logContext} 实际ItemFlags={bagInfo.GetTradeStatus()} Error={response.Error}");
					reply();
					return;
				}

                // 各天数的上架费已按铜币配置，余额校验、扣款和失败退款直接使用配置值。
                long serviceFee = ConsignHelper.GetConsignServiceFee(days);
                long gold = serviceFee > 0 ? bagComponentServer.GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) : 0;
                if (gold < serviceFee)
                {
                    WordHelper.SetShortageError(response, ItemBigType.Type_Item, ResourceItemId.Gold);
                    Console.WriteLine($"[寄售上架][道具不足] 原因=上架费不足 {logContext} Days={days} 余额={gold}铜 上架费={serviceFee}铜 Error={response.Error}");
                    reply();
                    return;
                }

				int sellNum = request.ConsignItemInfo.BagInfo.ItemNum;
                request.ConsignItemInfo.BagInfo = CloneHelper.DeepClone(bagInfo);
                request.ConsignItemInfo.BagInfo.ItemNum = sellNum;
				int sellItemId = bagInfo.ItemID;
				if (!bagComponentServer.OnCostItemData(bagInfoId, sellNum, (ItemLocType)bagInfo.Loc))
				{
					WordHelper.SetShortageError(response, bagInfo.ItemType, bagInfo.ItemID);
                    Console.WriteLine($"[寄售上架][道具不足] 原因=扣除失败 {logContext} Loc={bagInfo.Loc} 请求Num={sellNum} 实际Num={bagInfo.ItemNum} Error={response.Error}");
                    reply();
					return;
				}

				if (serviceFee > 0)
				{
					roleInfoComponentServer.UpdateRoleData(UserDataType.ItemResource, (-serviceFee).ToString(), true, ItemGetWay.PaiMaiSell, itemId: ResourceItemId.Gold);
				}

				//发送对应拍卖行信息
				long paimaiServerId = DBHelper.GetPaiMaiServerId(unit);
                Console.WriteLine($"[寄售上架][转发交易服] {logContext} ConsignId={paimaiItemId} ActorId={paimaiServerId} BelongId={request.ConsignItemInfo.BelongId} Num={sellNum} 实际ItemFlags={bagInfo.GetTradeStatus()} Days={days} ServiceFee={serviceFee}");
				Consign2M_ShangJiaResponse r_GameStatusResponse = (Consign2M_ShangJiaResponse)await ActorMessageSenderComponent.Instance.Call
					(paimaiServerId, new M2Consign_ShangJiaRequest()
					{
						UnitID = unit.Id,
						ConsignItemInfo = request.ConsignItemInfo,
						PaiMaiTodayGold = 0,
					});

                Console.WriteLine($"[寄售上架][交易服回包] {logContext} ConsignId={paimaiItemId} ActorId={paimaiServerId} Error={r_GameStatusResponse.Error} Message={r_GameStatusResponse.Message}");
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
                    Console.WriteLine($"[寄售上架][回退完成] {logContext} ConsignId={paimaiItemId} 退回Num={sellNum} 退回ServiceFee={serviceFee} Error={response.Error}");
					reply();
					return;
				}

                MailHelp.SendConsignDesignateMail(request.ConsignItemInfo).Coroutine();
				unit.GetComponent<TaskComponentServer>().OnConsignShangJia();
				response.ConsignItemInfo = request.ConsignItemInfo;
				LogHelper.LogWarning(response.ConsignItemInfo.PlayerName + "上架道具：" + sellItemId + "数量" + sellNum + "时间戳:" + currentTime.ToString(), true);
                response.Error = r_GameStatusResponse.Error;
                Console.WriteLine($"[寄售上架][成功] {logContext} ConsignId={paimaiItemId} BelongId={request.ConsignItemInfo.BelongId} Num={sellNum} Error={response.Error}");
				reply();
				await ETTask.CompletedTask;
			}
		}
	}
}
