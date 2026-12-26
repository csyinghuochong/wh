using System;
using System.Collections.Generic;

namespace ET
{

    /// <summary>
    /// 装备武器
    /// </summary>
    [ActorMessageHandler]
    public class C2M_EquipWearHandler : AMActorLocationRpcHandler<Unit, C2M_EquipWearRequest, M2C_EquipWearResponse>
    {

        protected override async ETTask Run(Unit unit, C2M_EquipWearRequest request, M2C_EquipWearResponse response, Action reply)
        {
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            RoleInfo useInfo = roleInfoComponentServer.RoleInfo;
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            SkillSetComponentServer skillSet = unit.GetComponent<SkillSetComponentServer>();
            NumericComponent numeric = unit.GetComponent<NumericComponent>();
         
            long bagInfoID = request.OperateBagID;
            int occ = useInfo.Occ;
            //通知客户端背包刷新
            M2C_RoleBagUpdate m2c_bagUpdate = new M2C_RoleBagUpdate();
            
            if (request.OperateType == 3)
            {
                ItemLocType locType = ItemLocType.ItemLocBag;
                BagInfo useBagInfo = bag.GetItemByLoc(locType, bagInfoID);
                if (useBagInfo == null || useBagInfo.ItemType != ItemBigType.Type_Equip)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);    
                    reply();
                    return;
                }
                
                LDEquip ldItem = LDEquipCategory.Instance.Get(useBagInfo.ItemID);

                bool canWearEquip = ItemNewHelper.CheckCanWearEquip(useBagInfo.ItemID, occ);
                if (!canWearEquip)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);    
                    reply();
                    return;
                }

                //判断等级
                int roleLv = useInfo.Lv;
                int equipLv = ldItem.UseLv;

                if (roleLv < equipLv)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Equip_Over_Level);
                    reply();
                    return;
                }

                int caowei = ItemNewHelper.GetNewEquipCaoWei(useBagInfo.ItemID);
                List<BagInfo> equippedList = bag.GetEquipListByWeizhi(ItemLocType.ItemLocEquip, caowei);
                BagInfo beforeequip = ItemNewHelper.GetWearReplaceEquip(equippedList, caowei);

                if (beforeequip != null)
                {
                    bag.OnChangeItemLoc(beforeequip, ItemLocType.ItemLocBag, ItemLocType.ItemLocEquip);
                    bag.OnChangeItemLoc(useBagInfo, ItemLocType.ItemLocEquip, ItemLocType.ItemLocBag);

                    skillSet.OnTakeOffEquip(ItemLocType.ItemLocEquip, beforeequip);
                    skillSet.OnWearEquip(useBagInfo);
                    m2c_bagUpdate.BagInfoUpdate.Add(beforeequip);
                }
                else
                {
                    bag.OnChangeItemLoc(useBagInfo, ItemLocType.ItemLocEquip, ItemLocType.ItemLocBag);
                    skillSet.OnWearEquip(useBagInfo);
                }

                unit.GetComponent<TaskComponentServer>()?.OnWearEquip();
                skillSet.RefreshEquipSuitSkills();
                Function_Fight.UnitUpdateProperty_Base(unit, true, true, RoleAttributeChangeSource.EquipWear);
                useBagInfo.BindOnWear();
                m2c_bagUpdate.BagInfoUpdate.Add(useBagInfo);
            }
            else
            {
                //判断背包格子是否足够
                bool full = bag.IsBagFullByLoc((int)ItemLocType.ItemLocBag);
                if (full)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
                    reply();
                    return;
                }
                
                ItemLocType locType = ItemLocType.ItemLocEquip;
                BagInfo useBagInfo = bag.GetItemByLoc(locType, bagInfoID);
                if (useBagInfo == null)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);    
                    reply();
                    return;
                }

                bag.OnChangeItemLoc(useBagInfo, ItemLocType.ItemLocBag, ItemLocType.ItemLocEquip);
                skillSet.OnTakeOffEquip(ItemLocType.ItemLocEquip, useBagInfo);
                skillSet.RefreshEquipSuitSkills();
                Function_Fight.UnitUpdateProperty_Base(unit, true, true, RoleAttributeChangeSource.EquipTakeOff);
                m2c_bagUpdate.BagInfoUpdate.Add(useBagInfo);
            }

            UnitInfoComponent unitInfoComponent = unit.GetComponent<UnitInfoComponent>();
            unitInfoComponent.MainHandId = bag.GetWuqiItemId();
            unitInfoComponent.OffHandId = bag.GetFuShouItemId();

            MessageHelper.SendToClient(unit, m2c_bagUpdate);
            UnitHelper.BroadcastUnitAppear(unit);
            
            reply();
            await ETTask.CompletedTask;
        }
    }
}
