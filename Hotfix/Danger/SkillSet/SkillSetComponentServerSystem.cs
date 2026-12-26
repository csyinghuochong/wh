using System;
using System.Collections.Generic;
using System.Linq;

namespace ET
{


	//AwakeSystem 只会执行一次。。 StartSystem每次Add都会在下一帧执行
	public class SkillSetComponentAwakeSystem : AwakeSystem<SkillSetComponentServer>
	{
		public override void Awake(SkillSetComponentServer self)
		{
			self.TianFuPlan = 0;
			self.TianFuList.Clear();
			self.TianFuList1.Clear();

		}
	}

	public static partial class SkillSetComponentServerSystem
	{

		public static bool IfJuexXingSkill(this SkillSetComponentServer self)
		{
			int juexingid = 0;
			Unit unit = self.GetParent<Unit>();
			int occtwo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo.OccTwo;
			if (occtwo == 0)
			{
				return false;
			}

			LDOccupation_Transfer occupationConfig = LDOccupation_TransferCategory.Instance.Get(occtwo);
			juexingid = 0;
			return self.GetBySkillID(juexingid) != null;
		}

		public static List<int> TianFuList(this SkillSetComponentServer self)
		{
			if (DllHelper.NoTianFuAdd)
			{
				return self.TianFuPlan == 0 ? self.TianFuList : self.TianFuList1;
			}
			else
			{
				List<int> tianfulist = self.TianFuPlan == 0 ? self.TianFuList : self.TianFuList1;
				tianfulist.AddRange(self.TianFuAddition);
				return tianfulist;
			}
		}

		public static List<int> TianFuListAll(this SkillSetComponentServer self)
		{
			List<int> list = new List<int>();

			List<int> tianfulist = self.TianFuPlan == 0 ? self.TianFuList : self.TianFuList1;
			list.AddRange(tianfulist);
			list.AddRange(self.TianFuAddition);
			return list;
		}

		public static int HaveSameTianFu(this SkillSetComponentServer self, int tianfuId)
		{
			int tifuId = 0;
			
			List<int> tianfuList = self.TianFuList();

			for (int i = 0; i < tianfuList.Count; i++)
			{
				
			}
			return tifuId;
		}

		public static void TianFuRemove(this SkillSetComponentServer self, int tianFuid)
		{
			if (tianFuid > 0 && self.TianFuList.Remove(tianFuid))
			{
				self.AddTianFuAttribute(tianFuid, false);
			}
			if (tianFuid > 0 && self.TianFuList1.Remove(tianFuid))
			{
				self.AddTianFuAttribute(tianFuid, false);
			}
		}

		public static void TianFuAdd(this SkillSetComponentServer self, int tianFuid)
		{
			List<int> list = self.TianFuList();
			if (tianFuid > 0 && !list.Contains(tianFuid))
			{
				list.Add(tianFuid);
				self.AddTianFuAttribute(tianFuid, true);
			}
		}

		public static void AddiontTianFu(this SkillSetComponentServer self, int tianFuid, bool active)
		{
			if (!active)
			{
				if (self.TianFuAddition.Remove(tianFuid))
				{
					self.AddTianFuAttribute(tianFuid, true);
				}
			}
			else if (!self.TianFuAddition.Contains(tianFuid))
			{
				self.TianFuAddition.Add(tianFuid);
				self.AddTianFuAttribute(tianFuid, false);
			}
		}


		public static void UpdateTianFuPlan(this SkillSetComponentServer self, int plan)
		{
			self.TianFuPlan = plan;

			List<int> oldtianfus = plan == 0 ? self.TianFuList1 : self.TianFuList;
			for (int i = 0; i < oldtianfus.Count; i++)
			{
				self.AddTianFuAttribute(oldtianfus[i], false);
			}
			List<int> newtianfus = plan == 0 ? self.TianFuList : self.TianFuList1;
			for (int i = 0; i < newtianfus.Count; i++)
			{
				self.AddTianFuAttribute(newtianfus[i], true);
			}

			Unit unit = self.GetParent<Unit>();
			SkillPassiveComponent skillPassiveComponent = unit.GetComponent<SkillPassiveComponent>();
			skillPassiveComponent.UpdatePassiveSkill();
			self.UpdateSkillSet();
		}

		/// <summary>
		/// 增加天赋属性
		/// </summary>
		/// <param name="self"></param>
		/// <param name="tianfuId"></param>
		public static void AddTianFuAttribute(this SkillSetComponentServer self, int tianfuId, bool add)
		{
			if (tianfuId == 0)
			{
				return;
			}

			string[] addPropreListStr = null;/// TalentConfigCategory.Instance.Get(tianfuId).AddPropreListStr.Split("@");

			for (int k = 0; k < addPropreListStr.Length; k++)
			{
				string[] properInfo = addPropreListStr[k].Split(";");

				switch (properInfo[0])
				{
					case TianFuProEnum.SkillIdAdd:
						self.OnTianFuSkillIdAdd(properInfo, tianfuId, add);
						break;
					case TianFuProEnum.SkillPropertyAdd:
						break;
					case TianFuProEnum.BuffIdAdd:
						break;
					case TianFuProEnum.BuffInitIdAdd:
						break;
					case TianFuProEnum.RolePropertyAdd:
						
						break;
					case TianFuProEnum.ReplaceSkillId:
						break;
					case TianFuProEnum.BuffPropertyAdd:
						break;
				}
			}
		}


		public static void OnTianFuSkillIdAdd(this SkillSetComponentServer self, string[] properInfo, int  tianfuid, bool add)
		{
			int skillId = int.Parse(properInfo[1]);

			int index = -1;
			for (int i = self.SkillList.Count - 1; i >= 0; i--)
			{
				if (self.SkillList[i].SkillID == skillId)
				{
					index = i;
				}
			}
			
		}

	

		public static List<AttributeItem> GetTianfuRoleProLists(this SkillSetComponentServer self)
		{
			List<AttributeItem> proList = new List<AttributeItem>();
			List<int> tianfuids = self.TianFuListAll();
			for (int i = 0; i < tianfuids.Count; i++)
			{
				
			}

			return proList;
		}

		public static List<AttributeItem> GetSkillRoleProLists(this SkillSetComponentServer self)
		{
			List<AttributeItem> proList = new List<AttributeItem>();
		
			return proList;
		}

        //和GetSkillRoleProLists方法一致 主要是获取类型为8的被动技能,8的被动技能不加战斗力
        public static List<AttributeItem> GetSkillRoleProLists_9(this SkillSetComponentServer self, int skillid)
        {
            List<AttributeItem> proList = new List<AttributeItem>();
           
            return proList;
        }

        //和GetSkillRoleProLists方法一致 主要是获取类型为8的被动技能,8的被动技能不加战斗力
        public static List<AttributeItem> GetSkillRoleProLists_8(this SkillSetComponentServer self)
		{
			List<AttributeItem> proList = new List<AttributeItem>();
			
			return proList;
		}

		public static List<int> GetTianFuIdsByType(this SkillSetComponentServer self, string proType)
		{
			List<int> typeTianfus = new List<int>();
			List<int> tianfuIds = self.TianFuListAll();
			for (int i = 0; i < tianfuIds.Count; i++)
			{
			}

			return typeTianfus;
		}

		public static Dictionary<int, List<float>> GetSkillPropertyAdd(this SkillSetComponentServer self, int skillId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.SkillPropertyAdd);
			if (tianfuids.Count == 0)
				return null;

			Dictionary<int, List<float>> HideProList = new Dictionary<int, List<float>>();
			for (int i = 0; i < tianfuids.Count; i++)
			{
				
			}
			return HideProList;
		}

		public static bool IsSkillSingingCancel(this SkillSetComponentServer self, int skillId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.SkillSingingCancel);
			if (tianfuids.Count == 0)
				return false;

			for (int i = 0; i < tianfuids.Count; i++)
			{
				
			}
			return false;
		}

		public static List<int> GetBuffIdAdd(this SkillSetComponentServer self, int skillId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.BuffIdAdd);
			if (tianfuids.Count == 0)
				return null;

			List<int> addBuffs = new List<int>();
			
			for (int i = 0; i < tianfuids.Count; i++)
			{
               
			}
			return addBuffs;
		}

		public static List<int> GetBuffInitIdAdd(this SkillSetComponentServer self, int skillId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.BuffInitIdAdd);
			if (tianfuids.Count == 0)
				return null;

			List<int> addBuffs = new List<int>();
			for (int i = 0; i < tianfuids.Count; i++)
			{
			
			}
			return addBuffs;
		}

		public static int GetReplaceSkillId(this SkillSetComponentServer self, int skillId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.ReplaceSkillId);
			if (tianfuids.Count == 0)
				return 0;
			for (int i = 0; i < tianfuids.Count; i++)
			{
			
			}
			return 0;
		}

		public static Dictionary<int, float> GetBuffPropertyAdd(this SkillSetComponentServer self, int buffId)
		{
			List<int> tianfuids = self.GetTianFuIdsByType(TianFuProEnum.BuffPropertyAdd);
			if (tianfuids.Count == 0)
				return null;

			Dictionary<int, float> HideProList = new Dictionary<int, float>();
			for (int i = 0; i < tianfuids.Count; i++)
			{
				
			}
			return HideProList;
		}


        //转换职业。次数在 RoleInfo.OccTransferCount，已转过的旧号次数为 0 时按 1 次计。
        public static void OnChangeOccTwoRequest(this SkillSetComponentServer self, int occTwo)
		{
			if (occTwo == 0)
			{
				return;
			}
			Unit unit = self.GetParent<Unit>();
			RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
			RoleInfo roleInfo = roleInfoComponentServer.RoleInfo;
			if (roleInfo.OccTwo == occTwo)
			{
				return;
			}

			if (!LDOccupation_TransferCategory.Instance.Contain(occTwo))
			{
				return;
			}

			LDOccupation_Transfer occupationTransfer = LDOccupation_TransferCategory.Instance.Get(occTwo);
			int oldOccTwo = roleInfo.OccTwo;
			if (oldOccTwo != 0 && LDOccupation_TransferCategory.Instance.Contain(oldOccTwo))
			{
				self.ReplaceOccTwoSkills(LDOccupation_TransferCategory.Instance.Get(oldOccTwo).Skill, occupationTransfer.Skill);
			}

			if (oldOccTwo != 0 && roleInfo.OccTransferCount <= 0)
			{
				roleInfo.OccTransferCount = 1;
			}

			roleInfo.OccTwo = occTwo;
			roleInfo.OccTransferCount++;
			roleInfoComponentServer.SyncUnionMember();

			self.AddOccTwoSkills(occupationTransfer.Skill);

            SkillPassiveComponent skillPassiveComponent = unit.GetComponent<SkillPassiveComponent>();
            self.UpdateSkillSet();
            Function_Fight.UnitUpdateProperty_Base(unit, true, true, RoleAttributeChangeSource.OccupationTransfer);
            skillPassiveComponent.UpdatePassiveSkill();
        }

		public static async ETTask AsyncUpdateSkillSet(this SkillSetComponentServer self)
		{
			await TimerComponent.Instance.WaitAsync(1000);
			if (self.IsDisposed)
			{
				return;
			}
            self.UpdateSkillSet();
        }
        /// <summary>
        /// 获取激活的觉醒技能
        /// </summary>
        /// <param name="self"></param>
        /// <returns></returns>
        public static List<int> GetJueSkillIds(this SkillSetComponentServer self, int occtweo)
		{
			List<int> ids = new List<int>();	
			if (occtweo == 0)
			{ 
				return ids;
			}

            LDOccupation_Transfer occupationConfig = LDOccupation_TransferCategory.Instance.Get(occtweo);
            int[] juexingids = null;

			for (int i = 0; i < juexingids.Length; i++)
			{
				if (self.GetBySkillID(juexingids[i])!= null)
				{
					ids.Add(juexingids[i]);
				}
			}

			return ids;
        }

        public static SkillPro AddSkillPro(this SkillSetComponentServer self, int skillId, int skillset, int skillsource)
        {
	        SkillPro skillPro = new SkillPro() { SkillID = skillId, SkillSetType = skillset, SkillSource = skillsource, ParamId = 0 };
	        self.SkillList.Add(skillPro);
	        return skillPro;
        }
        
		public static void OnAddItemSkill(this SkillSetComponentServer self, List<int> itemSkills,  Dictionary<int, int> magicskills = null, long baginfoid = 0)
		{
			Unit unit = self.GetParent<Unit>();
			SkillPassiveComponent passive = unit.GetComponent<SkillPassiveComponent>();
            for (int i = 0; i < itemSkills.Count; i++)
			{
				int skillId = itemSkills[i];
				if (skillId == 0)
				{
					continue;
				}
				if ( self.GetBySkillID(skillId) != null)
				{
					continue;
				}

                int magicqulity = 0;
                if (magicskills != null)
                {
                    magicskills.TryGetValue(skillId, out magicqulity);
                }
                
                SkillPro skillPro = self.AddSkillPro(skillId, SkillSetEnum.Skill, SkillSourceEnum.Equip);
				skillPro.MagicQulity = magicqulity;
				skillPro.BagInfoId = baginfoid;
                passive.AddPassiveSkill(skillId, magicskills);
                self.CheckSkillTianFu(skillId, true);
            }
			for (int i = 0; i < itemSkills.Count; i++)
			{
				//int key = itemSkills[i];	

				//for( int s = 0; s < self.SkillList.Count; s++ )
				//{
				//	int newskillid = SkillConfigCategory.Instance.GetNewSkill(key, self.SkillList[s].SkillID);
				//	if (newskillid != 0)
				//	{
				//		self.SkillList[s].SkillID = newskillid;
				//	}
				//}
            }

            self.UpdateSkillSet();
		}

        public static void CheckSkillTianFu(this SkillSetComponentServer self, int skillId, bool active)
        {
            LDSkill_Battle ldSkill = LDSkill_BattleCategory.Instance.Get(skillId);

            int tianfuid = 0;//int.Parse(ldSkill.ComObjParameter);
            self.AddiontTianFu(tianfuid, active);
        }
        

        public static void OnRmItemSkill(this SkillSetComponentServer self, List<int> itemSkills, long baginfoid)
		{
			
            Unit unit = self.GetParent<Unit>();
            BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();
            SkillPassiveComponent skillPassiveComponent = unit.GetComponent<SkillPassiveComponent>();
            for (int i = 0; i < itemSkills.Count; i++)
			{
				int skillId = itemSkills[i];
				if (skillId == 0)
				{
					continue;
				}

				//其他装备也持有该技能
				if ( bagComponentServer.IsHaveEquipSkill(skillId, baginfoid))
				{
					continue;
				}
				for (int k = self.SkillList.Count - 1; k >= 0; k--)
				{
					if (self.SkillList[k].SkillSource == (int)SkillSourceEnum.Equip
						&& self.SkillList[k].SkillID == skillId)
					{
                        skillPassiveComponent.RemovePassiveSkill(skillId);
                        self.CheckSkillTianFu(skillId, false);
                        self.SkillList.RemoveAt(k);
						break;
					}
				}
			}

            for (int i = 0; i < itemSkills.Count; i++)
            {
                //int key = itemSkills[i];

                //for (int s = 0; s < self.SkillList.Count; s++)
                //{
                //    int oldskillid = SkillConfigCategory.Instance.GetOldSkill(key, self.SkillList[s].SkillID);
                //    if (oldskillid != 0)
                //    {
                //        self.SkillList[s].SkillID = oldskillid;
                //    }
                //}
            }
            
		}

		/// <summary>
		/// 觉醒
		/// </summary>
		/// <param name="self"></param>
		/// <param name="skillid"></param>
		public static void OnJueXing(this SkillSetComponentServer self, int skillid)
		{
			using ListComponent<int> skills = ListComponent<int>.Create();
			skills.Add(skillid);
			self.OnAddItemSkill(skills);
        }

		/// <summary>登录时先清理失效技能，再按角色等级修复超限职业技能，最后刷新装备套装技能；修复结果随登录存档保存。</summary>
		public static void OnLogin(this SkillSetComponentServer self, int occ)
		{
            for (int k = self.SkillList.Count - 1; k >= 0; k--)
            {
	            switch (self.SkillList[k].SkillSetType)
	            {
		            case SkillSetEnum.Item:
		            {
			            if (!LDItemCategory.Instance.Contain(self.SkillList[k].SkillID))
			            {
				            self.SkillList.RemoveAt(k);
			            }

			            continue;
		            }
		           default:
		            {
			            if (!LDSkill_BattleCategory.Instance.Contain(self.SkillList[k].SkillID))
			            {
				            self.SkillList.RemoveAt(k);
			            }

			            break;
		            }
	            }
            }

            self.CheckSkillLearnLevel();
            self.RefreshEquipSuitSkills(false);
        }

		/// <summary>
		/// 按当前角色等级和 Skill_Battle_Lv.Learn_Lv 下调超限职业技能，不自动升级或激活正常技能。
		/// 一级也不能学习时保留技能记录，降为 0 级未学习并清除两套技能栏；没有等级配置的技能保持原样。
		/// </summary>
		public static void CheckSkillLearnLevel(this SkillSetComponentServer self)
		{
			int roleLevel = self.GetParent<Unit>().GetComponent<RoleInfoComponentServer>().RoleInfo.Lv;
			HashSet<int> unlearnedSkills = new HashSet<int>();
			foreach (SkillPro skill in self.SkillList)
			{
				if (skill.SkillSource != SkillSourceEnum.Occupation || skill.SkillSetType != SkillSetEnum.Skill)
				{
					continue;
				}

				if (!LDSkill_Battle_LvCategory.Instance.ConsumeList.TryGetValue(skill.SkillID, out List<LDSkill_Battle_Lv> levels))
				{
					continue;
				}

				int maxLevel = 0;
				foreach (LDSkill_Battle_Lv level in levels)
				{
					if (level.Learn_Lv <= roleLevel && level.Skill_Battle_Lv > maxLevel)
					{
						maxLevel = level.Skill_Battle_Lv;
					}
				}

				if (skill.Level > maxLevel)
				{
					skill.Level = maxLevel;
				}

				if (skill.Level == 0)
				{
					skill.Actived = 0;
					unlearnedSkills.Add(skill.SkillID);
				}
			}

			ClearBarSkills(self.SkillBarList0, unlearnedSkills);
			ClearBarSkills(self.SkillBarList1, unlearnedSkills);
		}

		public static void UpdateTalentToSkill(this SkillSetComponentServer self)
		{
			List<int> curTianfu = self.TianFuList();
			List<int> updateTianFu = new List<int> {  };	

            for (int k = self.SkillList.Count - 1; k >= 0; k--)
            {
                /*if (self.SkillList[k].SkillSource != SkillSourceEnum.TianFu)
                {
                    continue;
                }

                if (self.SkillList[k].ParamId == 0)
                {
                    continue;
                }
                if ( !curTianfu.Contains(self.SkillList[k].ParamId) )
                {
                    continue;
                }
			

				updateTianFu.Add(self.SkillList[k].ParamId);
				self.SkillList.RemoveAt(k);*/
            }

			for (int i = 0; i < updateTianFu.Count; i++)
            {
                Console.WriteLine($"[updateTianFu]: {updateTianFu[i]}");
                self.AddTianFuAttribute(updateTianFu[i], true);
            }
        }


        public static int CheckSkillToTalent(this SkillSetComponentServer self, List<int> equipTianfu)
		{
			//if (equipTianfu.Count > 0)
			//{
            //     Console.WriteLine($"equipTianfu.Count > 0: {self.Id}     {equipTianfu.Count}");
            //}

			int errorcode = 0; //0没有天赋技能  1技能找不到天赋id 2自身丢失天赋 3成功找到天赋
			for (int k = self.SkillList.Count - 1; k >= 0; k--)
			{
				////这个要确认一下， 是否检测全部
				/*if (self.SkillList[k].SkillSource != SkillSourceEnum.TianFu)
				{
					continue;
				}

                if (self.SkillList[k].ParamId != 0)
                {
                    continue;
                }

                List<int> tianfuList = null;/// TalentConfigCategory.Instance.GetSkillToTalentId(self.SkillList[k].SkillID);
				if (tianfuList == null)
                {
                    errorcode = 1;
                    self.SkillList[k].ParamId = 0;
                   
                    Console.WriteLine($"[no skill]: {self.Id}     {self.SkillList[k].SkillID}");
                }
				else
				{
                    int existTianfu = 0;
                    for (int tianfu = 0; tianfu < tianfuList.Count; tianfu++)
                    {
						if (self.TianFuList.Contains(tianfuList[tianfu]) || self.TianFuList1.Contains(tianfuList[tianfu]) || equipTianfu.Contains(tianfuList[tianfu]))
						{
                            existTianfu = tianfuList[tianfu];
							break;
                        }
                    }

                    self.SkillList[k].ParamId = existTianfu;
					if (existTianfu == 0)
					{
						Console.WriteLine($"[no tianfu]: {self.Id}    {self.SkillList[k].SkillID}   {tianfuList[0]}    {self.TianFuList.Count}   {self.TianFuList1.Count}   {equipTianfu.Count}");
						self.OnSkillListRemove(self.SkillList[k]);
						self.SkillList.RemoveAt(k);

                        errorcode = 2;
                    }
					else
					{
						errorcode = 3;
                    }
                }
               */
            }
			return errorcode;
        }

		public static void OnSkillListRemove(this SkillSetComponentServer self, SkillPro skillPro)
		{
			if (self.SkillListRemove == null )
			{
				self.SkillListRemove = new List<SkillPro>();
            }

			HashSet<int> seen = new HashSet<int>(self.SkillListRemove.Count);
			for (int i = 0; i < self.SkillListRemove.Count;i++)
			{
				seen.Add(self.SkillListRemove[i].SkillID);
			}
			if (seen.Contains(skillPro.SkillID))
			{
				return;
			}

            self.SkillListRemove.Add(skillPro);
        }

        public static void OnChangeEquipIndex(this SkillSetComponentServer self,  int equipIndex)
		{
			Unit unit = self.GetParent<Unit>();
			RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
			RoleInfo roleInfo = roleInfoComponentServer.RoleInfo;
        }

        /// <summary>
        /// 脱下装备
        /// </summary>
        /// <param name="self"></param>
        /// <param name="bagInfo"></param>
        public static void OnTakeOffEquip(this SkillSetComponentServer self, ItemLocType ItemLocBag, BagInfo bagInfo, long baginfoid = 0)
        {
            if (ItemLocBag != ItemLocType.ItemLocEquip )

            {
                return;
            }

            LDEquip ldItem = LDEquipCategory.Instance.Get(bagInfo.ItemID);
            /*List<int> itemSkills = ItemHelper.GetItemSkill(Item.SkillID);

            itemSkills.AddRange(bagInfo.HideSkillLists);
            itemSkills.AddRange(bagInfo.InheritSkills);
            self.OnRmItemSkill(itemSkills, baginfoid);

            EquipConfig equipConfig = EquipConfigCategory.Instance.Get(bagInfo.ItemID);
            self.TianFuRemove(equipConfig.TianFuId);*/
        }

        /// <summary>
        /// 穿戴装备
        /// </summary>
        /// <param name="self"></param>
        /// <param name="bagInfo"></param>
        public static void OnWearEquip(this SkillSetComponentServer self, BagInfo bagInfo)
		{
			if (bagInfo.Loc != (int)ItemLocType.ItemLocEquip )
			{
				return;
			}

			//Dictionary<int, int> magicSkills = null;
			//Item Item = ItemCategory.Instance.Get(bagInfo.ItemID);
            /*List<int> itemSkills = ItemHelper.GetItemSkill(Item.SkillID);

            int equipType = ItemHelper.GetNewEquipType(bagInfo);
            if (Item.ItemType == 3 && equipType == 401 && !string.IsNullOrEmpty(bagInfo.ItemPar))
            {
                magicSkills = new Dictionary<int, int>();
				int magicQulity = int.Parse(bagInfo.ItemPar);
				foreach(int skillid in itemSkills)
				{
                    magicSkills.Add(skillid, magicQulity);	
                }
            }

            itemSkills.AddRange(bagInfo.HideSkillLists);
			itemSkills.AddRange(bagInfo.InheritSkills);
			self.OnAddItemSkill(itemSkills, magicSkills, bagInfo.BagInfoID);

			EquipConfig equipConfig = EquipConfigCategory.Instance.Get(Item.Id);
			self.TianFuAdd(equipConfig.TianFuId);*/
		}

		public static int SetSkillIdByPosition(this SkillSetComponentServer self, C2M_SkillSet request)
		{
			int check = SkillBarConfig.CheckSetRequest(request.Position, request.Direction, request.SkillType);
			if (check != ErrorCode.ERR_Success)
			{
				return check;
			}

			List<SkillBarSlot> barList = self.CurrentSkillBarList();

			// SkillID=0：只清空该 Position+Direction，不影响其它槽
			if (request.SkillID == 0)
			{
				self.RemoveBarSlot(request.Position, request.Direction);
				return ErrorCode.ERR_Success;
			}

			if (request.SkillType == SkillSetEnum.Skill)
			{
				SkillPro ownSkill = self.GetBySkillID(request.SkillID);
				if (ownSkill == null)
				{
					Log.Error($"SkillSetComponent 技能不存在 SkillID={request.SkillID}");
					return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
				}
			}

			// 只替换目标槽，同一技能可继续占用其它槽/其它方向
			SkillBarSlot slot = self.GetBarSlot(request.Position, request.Direction);
			if (slot == null)
			{
				slot = new SkillBarSlot();
				barList.Add(slot);
			}

			slot.Position = request.Position;
			slot.Direction = request.Direction;
			slot.SkillID = request.SkillID;
			slot.SkillType = request.SkillType;

			return ErrorCode.ERR_Success;
		}

		public static List<SkillBarSlot> CurrentSkillBarList(this SkillSetComponentServer self)
		{
			if (self.SkillBarList0 == null)
			{
				self.SkillBarList0 = new List<SkillBarSlot>();
			}

			if (self.SkillBarList1 == null)
			{
				self.SkillBarList1 = new List<SkillBarSlot>();
			}

			return self.SkillBarPlan == 0 ? self.SkillBarList0 : self.SkillBarList1;
		}

		public static int UpdateSkillBarPlan(this SkillSetComponentServer self, int plan)
		{
			if (plan != 0 && plan != 1)
			{
				return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
			}

			self.SkillBarPlan = plan;
			self.UpdateSkillSet();
			return ErrorCode.ERR_Success;
		}

		public static SkillPro GetBySkillID(this SkillSetComponentServer self, int skillid)
		{
			for (int i = self.SkillList.Count - 1; i >= 0; i--)
			{
				if (self.SkillList[i].SkillID == skillid)
				{
					return self.SkillList[i];
				}
			}
			return null;
		}

        public static SkillPro GetByItemSkillID(this SkillSetComponentServer self, int skillid, long baginfoid)
        {
            for (int i = self.SkillList.Count - 1; i >= 0; i--)
            {
                if (self.SkillList[i].SkillID == skillid || self.SkillList[i].BagInfoId == baginfoid)
                {
                    return self.SkillList[i];
                }
            }
            return null;
        }

		public static SkillPro GetByPosition(this SkillSetComponentServer self, int pos)
		{
			SkillBarSlot slot = self.GetBarSlot(pos, 0);
			if (slot == null || slot.SkillID <= 0)
			{
				return null;
			}
			return self.GetBySkillID(slot.SkillID);
		}

		public static SkillBarSlot GetBarSlot(this SkillSetComponentServer self, int pos, int direction)
		{
			List<SkillBarSlot> barList = self.CurrentSkillBarList();
			for (int i = 0; i < barList.Count; i++)
			{
				SkillBarSlot slot = barList[i];
				if (slot.Position == pos && slot.Direction == direction)
				{
					return slot;
				}
			}
			return null;
		}

		public static SkillBarSlot GetBySlot(this SkillSetComponentServer self, int pos, int direction)
		{
			return self.GetBarSlot(pos, direction);
		}

		public static void RemoveBarSlot(this SkillSetComponentServer self, int pos, int direction)
		{
			List<SkillBarSlot> barList = self.CurrentSkillBarList();
			for (int i = barList.Count - 1; i >= 0; i--)
			{
				SkillBarSlot slot = barList[i];
				if (slot.Position == pos && slot.Direction == direction)
				{
					barList.RemoveAt(i);
				}
			}
		}

		public static bool IsSkillOnBar(this SkillSetComponentServer self, int skillId)
		{
			List<SkillBarSlot> barList = self.CurrentSkillBarList();
			for (int i = 0; i < barList.Count; i++)
			{
				if (barList[i].SkillID == skillId)
				{
					return true;
				}
			}
			return false;
		}

        /// <summary>
        /// 重置第二职业
        /// </summary>
        /// <param name="self"></param>
        public static int OnOccReset(this SkillSetComponentServer self)
		{
			int sp = 0;
			List<int> skilllist = new List<int>();
			Unit unit = self.GetParent<Unit>();
			RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
			if (roleInfoComponentServer.RoleInfo.OccTwo != 0)
			{
				int[] twoskill = null;
				skilllist.AddRange(twoskill);
			}

		
			roleInfoComponentServer.RoleInfo.OccTwo = 0;
			roleInfoComponentServer.SyncUnionMember();

			self.UpdateSkillSet();
			return sp;
		}
		
		public static List<AttributeItem> GetShieldProLists(this SkillSetComponentServer self)
        {
			return new List<AttributeItem>();
        }

		/// <summary>
		/// 重置技能点
		/// </summary>
		/// <param name="self"></param>
		public static void OnSkillReset(this SkillSetComponentServer self, bool notice)
		{
			List<int> skilllist = new List<int>();
			Unit unit = self.GetParent<Unit>();
			RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
			int[] baseSkill = LDOccupationCategory.Instance.Get(roleInfoComponentServer.RoleInfo.Occ).Skill;
			skilllist.AddRange(baseSkill);
			if (roleInfoComponentServer.RoleInfo.OccTwo != 0)
			{
				
			}

			for (int i = 0; i < skilllist.Count; i++)
			{
				int skillId = skilllist[i];
			}

			if (notice)
			{
                self.UpdateSkillSet();
            }
		}
		
		
		/// <summary>按转职配置 Skill 的相同下标替换技能 ID，保留等级、激活状态和两套技能栏；无法对应的旧技能沿用清理逻辑。</summary>
		public static void ReplaceOccTwoSkills(this SkillSetComponentServer self, int[] oldSkills, int[] newSkills)
		{
			if (oldSkills == null)
			{
				return;
			}

			Dictionary<int, int> replaceIds = new Dictionary<int, int>();
			HashSet<int> removeIds = new HashSet<int>();
			for (int i = 0; i < oldSkills.Length; i++)
			{
				if (oldSkills[i] != 0)
				{
					removeIds.Add(oldSkills[i]);
				}
			}

			if (newSkills != null)
			{
				for (int i = 0; i < newSkills.Length; i++)
				{
					removeIds.Remove(newSkills[i]);
					if (i < oldSkills.Length && oldSkills[i] != 0 && newSkills[i] != 0
						&& LDSkill_BattleCategory.Instance.Contain(newSkills[i]))
					{
						replaceIds[oldSkills[i]] = newSkills[i];
					}
				}
			}

			Unit unit = self.GetParent<Unit>();
			int[] baseSkills = LDOccupationCategory.Instance.Get(unit.GetComponent<RoleInfoComponentServer>().RoleInfo.Occ).Skill;
			if (baseSkills != null)
			{
				for (int i = 0; i < baseSkills.Length; i++)
				{
					removeIds.Remove(baseSkills[i]);
					replaceIds.Remove(baseSkills[i]);
				}
			}

			for (int i = self.SkillList.Count - 1; i >= 0; i--)
			{
				SkillPro skillPro = self.SkillList[i];
				if (skillPro.SkillSource != SkillSourceEnum.Occupation || skillPro.SkillSetType != SkillSetEnum.Skill)
				{
					continue;
				}

				if (replaceIds.TryGetValue(skillPro.SkillID, out int newSkillId))
				{
					skillPro.SkillID = newSkillId;
					continue;
				}

				if (!removeIds.Contains(skillPro.SkillID))
				{
					continue;
				}

				self.SkillList.RemoveAt(i);
			}

			foreach (List<SkillBarSlot> barList in new[] { self.SkillBarList0, self.SkillBarList1 })
			{
				foreach (SkillBarSlot slot in barList)
				{
					if (slot.SkillType != SkillSetEnum.Skill)
					{
						continue;
					}

					if (replaceIds.TryGetValue(slot.SkillID, out int newSkillId))
					{
						slot.SkillID = newSkillId;
					}
				}
			}

			ClearBarSkills(self.SkillBarList0, removeIds);
			ClearBarSkills(self.SkillBarList1, removeIds);
		}

		static void ClearBarSkills(List<SkillBarSlot> barList, HashSet<int> skillIds)
		{
			if (barList == null)
			{
				return;
			}

			for (int i = barList.Count - 1; i >= 0; i--)
			{
				SkillBarSlot slot = barList[i];
				if (slot.SkillType != SkillSetEnum.Skill)
				{
					continue;
				}

				if (!skillIds.Contains(slot.SkillID))
				{
					continue;
				}

				barList.RemoveAt(i);
			}
		}

		/// <summary>转职后补入职业技能，初始为 0 级未学习，后续通过技能升级学习。</summary>
		public static void AddOccTwoSkills(this SkillSetComponentServer self, int[] skills)
		{
			if (skills == null)
			{
				return;
			}

			for (int i = 0; i < skills.Length; i++)
			{
				int skillId = skills[i];
				if (skillId == 0 || self.GetBySkillID(skillId) != null)
				{
					continue;
				}

				if (!LDSkill_BattleCategory.Instance.Contain(skillId))
				{
					continue;
				}

				SkillPro skillPro = self.AddSkillPro(skillId, SkillSetEnum.Skill, SkillSourceEnum.Occupation);
				skillPro.Actived = 0;
				skillPro.Level = 0;
			}
		}

		public static void CheckOccSkill(this SkillSetComponentServer self, int occ)
		{
			LDOccupation ldOccupation = LDOccupationCategory.Instance.Get(occ);
			HashSet<int> occSkilld = new HashSet<int>();
			for (int s = 0; s < ldOccupation.Skill.Length; s++)
			{
				occSkilld.Add(ldOccupation.Skill[s]);
			}

			int occTwo = self.GetParent<Unit>().GetComponent<RoleInfoComponentServer>().RoleInfo.OccTwo;
			if (occTwo != 0 && LDOccupation_TransferCategory.Instance.Contain(occTwo))
			{
				int[] twoSkills = LDOccupation_TransferCategory.Instance.Get(occTwo).Skill;
				if (twoSkills != null)
				{
					for (int s = 0; s < twoSkills.Length; s++)
					{
						if (twoSkills[s] != 0)
						{
							occSkilld.Add(twoSkills[s]);
						}
					}
				}
			}

			List<int> haveSkillid = new List<int>();
			//检测基础技能
			for (int i = self.SkillList.Count - 1; i >= 0; i--)
			{
				SkillPro skillPro = self.SkillList[i];
				if (skillPro.SkillSetType == SkillSetEnum.Item)
				{
					continue;
				}

				if (skillPro.SkillSource != SkillSourceEnum.Occupation)
				{
					continue;
				}

				if (!occSkilld.Contains(skillPro.SkillID))
				{
					self.SkillList.RemoveAt(i);
					continue;
				}

				occSkilld.Remove(skillPro.SkillID);
			}

			foreach (int skillId in occSkilld)
			{
				if (!LDSkill_BattleCategory.Instance.Contain(skillId))
				{
					continue;
				}

				SkillPro skillPro = self.AddSkillPro(skillId, SkillSetEnum.Skill, SkillSourceEnum.Occupation);
				skillPro.Actived = skillId == ldOccupation.Skill_Normal_Default? 1 : 0;
				skillPro.Level = skillId == ldOccupation.Skill_Normal_Default ? 1 : 0;
                if (skillId == ldOccupation.Skill_Normal_Default)
				{
					List<SkillBarSlot> barList = self.CurrentSkillBarList();
					SkillBarSlot barSlot = self.GetBarSlot(1, 0);
					if (barSlot == null)
					{
						barList.Add(new SkillBarSlot
						{
							Position = 1,
							Direction = 0,
							SkillID = skillId,
							SkillType = SkillSetEnum.Skill,
						});
					}
					else if (barSlot.SkillID <= 0)
					{
						barSlot.SkillID = skillId;
						barSlot.SkillType = SkillSetEnum.Skill;
					}
				}
            }

		}

		public static void UpdateSkillSet(this SkillSetComponentServer self)
		{
			Unit unit = self.GetParent<Unit>();
			self.CurrentSkillBarList(); // 确保两套列表已初始化
            SkillSetInfo SkillSetInfo = self.M2C_SkillSetMessage.SkillSetInfo;
			SkillSetInfo.TianFuPlan = self.TianFuPlan;
			SkillSetInfo.TianFuList = self.TianFuList;
			SkillSetInfo.TianFuList1 = self.TianFuList1;
			SkillSetInfo.SkillList = self.SkillList;
			SkillSetInfo.SkillBarList = self.SkillBarList0;
			SkillSetInfo.SkillBarList1 = self.SkillBarList1;
			SkillSetInfo.SkillBarPlan = self.SkillBarPlan;
			MessageHelper.SendToClient(unit, self.M2C_SkillSetMessage);
		}
	}
}
