using Incht.BusinessLogic;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.BusinessLogic.Repository;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.WorkTask
{
    public class MeasurementJobInformation
    {
        /// <summary>
        /// 工单信息
        /// </summary>
        public WorkInfo WorkInfo { private set; get; }
        /// <summary>
        /// 产品信息
        /// </summary>
        public ProductInfo ProductInfo { private set; get; }
        /// <summary>
        /// 站位信息
        /// </summary>
        public StationInfo StationInfo { private set; get; }
        /// <summary>
        /// 规格信息
        /// </summary>
        public MeasurementJobSpec SpecData { private set; get; }
        /// <summary>
        /// 产品类型
        /// </summary>
        public ProductType ProductType { private set; get; }
        /// <summary>
        /// 归零信息
        /// </summary>
        public ReferenceData ReferenceData { private set; get; }

        /// <summary>
        /// 是否已经登录开始
        /// </summary>
        public bool IsLogin { private set; get; }

        private readonly WorkInfoRepository workInfoRepository;

        /// <summary>
        /// 构造
        /// </summary>
        public MeasurementJobInformation()
        {
            IsLogin = false;
            workInfoRepository = DbFactory.Repository<WorkInfoRepository>(false);
        }

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="operatorID"></param>
        /// <param name="workOrderID"></param>
        /// <param name="productID"></param>
        /// <param name="stationID"></param>
        /// <param name="specID"></param>
        /// <returns></returns>
        public bool Login(string operatorID, string workOrderID, Guid productID, Guid stationID, Guid specID)
        {
            WorkInfo = workInfoRepository.GetData(Guid.Empty);
            WorkInfo.WorkInfoOperator = operatorID;
            WorkInfo.WorkOrderID = workOrderID;
            WorkInfo.ProductID = productID;
            WorkInfo.StationID = stationID;
            WorkInfo.SpecID = specID;
            WorkInfo.ClientName = Environment.MachineName;

            ProductInfo = DbFactory.Repository<ProductInfoRepository>().GetData(WorkInfo.ProductID);
            StationInfo = DbFactory.Repository<StationInfoRepository>().GetData(WorkInfo.StationID);
            var specInfo = DbFactory.Repository<SpecInfoRepository>().GetData(WorkInfo.SpecID);
            if (ProductInfo == null || StationInfo == null || specInfo == null)
            {
                IsLogin = false;
                return false;
            }

            ProductType = DbFactory.Repository<ProductTypeRepository>().GetData(ProductInfo.ProductTypeID);
            if (ProductType == null)
            {
                IsLogin = false;
                return false;
            }

            SpecData = new MeasurementJobSpec(specInfo, ProductInfo.ProductClassID);
            ReferenceData = new ReferenceData(ProductInfo.ProductClassID); 
            IsLogin = workInfoRepository.SaveData(WorkInfo);
            return IsLogin;
        }

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public bool Logout()
        {
            if (!IsLogin)
                return true;

            return workInfoRepository.Logout(WorkInfo.WorkInfoID);
        }

        public T CreateTask<T>(Guid batchID, string sn, int order, int saveType) where T : class, IMeasurementTask, new()
        {
            var task = new T();
            task.Start(this, batchID, sn, order, saveType);
            return task;
        }

    }
}
