using Incht.BusinessLogic.Repository;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("数据源控制器", LifetimeStyle.Singleton)]
    public class DataSourceController : IController
    {
        public ActionResult<List<KeyValuePair<Guid, string>>> GetProductTypeDataSource(Guid typeID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<ProductTypeRepository>().GetDataSource(typeID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }


        public ActionResult<List<KeyValuePair<Guid, string>>> GetProductTypeDataSourceByProductID(Guid productID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<ProductTypeRepository>().GetDataSourceByProductID(productID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }


        public ActionResult<List<KeyValuePair<Guid, string>>> GetProductClassDataSource(Guid typeID, Guid classID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<ProductClassRepository>().GetDataSource(typeID, classID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }

        public ActionResult<List<KeyValuePair<Guid, string>>> GetStationDataSource(Guid typeID, Guid stationID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<StationInfoRepository>().GetDataSource(typeID, stationID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }

        public ActionResult<List<KeyValuePair<Guid, string>>> GetProductDataSource(Guid productType, Guid classID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<ProductInfoRepository>().GetDataSource(productType, classID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }

        public ActionResult<List<DomainModel.ProductInfo>> GetProductList(Guid productType, Guid classID, Guid productID)
        {
            try
            {
                return ActionResult<List<DomainModel.ProductInfo>>.SetSuccess("", DbFactory.Repository<ProductInfoRepository>().GetList(productType, classID, productID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<DomainModel.ProductInfo>>.SetError(ex.Message);
            }
        }

        public ActionResult<List<KeyValuePair<Guid, string>>> GetSpecDataSource(Guid productID, Guid stationID, bool showAll)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<SpecInfoRepository>().GetDataSource(productID, stationID, showAll));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }
    }
}
