

namespace ET
{
    public class RealNameEvent_Server : AEvent<EventType.RealName>
    {
        protected override void Run(EventType.RealName args)
        {
            RunAsync(args).Coroutine();
        }

        private async ETTask RunAsync(EventType.RealName args)
        {
            await TimerComponent.Instance.WaitFrameAsync();
            if (args.AccountScene.IsDisposed)
            {
                return;
            }

            RealNameCode result_check = await FangChenMiHelper.OnDoFangchenmi(new
            {
                ai = args.ai,
                name = args.name,
                idNum = args.idNum,
            }, EType.Check);

            //RealNameCode result_check = await FangChenMiHelper.OnDoFangchenmi_2(args.idNum, args.name );

            // HTTP 等待期间场景可能已销毁，仍存活时才推进实名认证等待流程。
            if (args.AccountScene.IsDisposed)
            {
                return;
            }

            args.AccountScene.GetComponent<ObjectWait>()?.Notify(new WaitType.WaitRealNameCode
            {
                Message = result_check
            });

            //RealNameCode result_check = await FangChenMiHelper.OnDoFangchenmi_2(args.idNum, args.name);

            //args.AccountScene.GetComponent<ObjectWait>()?.Notify(new WaitType.WaitRealNameCode
            //{
            //    Message = result_check
            //});
        }
    }
}
