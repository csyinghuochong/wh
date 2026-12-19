using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;


namespace ET
{
    [BsonIgnoreExtraElements]
    public class DBMailInfo : Entity, IAwake
    {
        public List<MailInfo> MailInfoList = new List<MailInfo>();

        /// <summary>已处理的全服邮件 ID；与邮箱内容一起保存，角色中的同名字段只同步进度。</summary>
        public int ServerMailIdCur;
    }
}
