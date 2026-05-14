using Incht.BusinessLogic.DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using Incht.BusinessLogic;
using Incht.BusinessLogic.Repository;

namespace Incht.MeasurementSystem.Framework.BaseSettings
{
    public class SystemGroupSetting : IEnumerable<TestSystemGroup>, IBaseSetting
    {
        /// <summary>
        /// 温度排序分割
        /// </summary>
        public const int TempGroupDivide = 100;
        public static Dictionary<int, List<TestSystemGroup>> GroupSystemByTempGroup(IEnumerable<TestSystemGroup> group)
        {
            return group.GroupBy(q => (q.OrderID / TempGroupDivide)).ToDictionary(q => q.Key, q => q.ToList());
        }
        
        private readonly List<TestSystemGroup> settings;
        private readonly List<TestSystem> testSystems;

        public SystemGroupSetting()
        {
            settings = DbFactory.Repository<TestSystemGroupRepository>().GetList();
            testSystems = DbFactory.Repository<TestSystemRepository>().GetList();
        }

        public IEnumerator<TestSystemGroup> GetEnumerator()
        {
            return settings.GetEnumerator();
        }

        public TestSystemGroup GetTestSystemGroup(Guid groupID)
        {
            return settings.FirstOrDefault(q => q.TestGroupID == groupID);
        }

        public List<TestSystemGroup> GetTestGroupByProductClass(Guid classID)
        {
            return settings
                .Where(q => q.ProductClassID == classID)
                .OrderBy(q => q.OrderID)
                .ToList();
        }

        public Dictionary<int, List<TestSystemGroup>> GetTempTestGroupByProductClass(Guid classID)
        {
            return GroupSystemByTempGroup(settings
                .Where(q => q.ProductClassID == classID)
                .OrderBy(q => q.OrderID));
        }


        public List<TestSystem> GetTestItemByGroup(Guid testGroupID)
        {
            return testSystems.Where(q => q.TestGroupID == testGroupID).ToList();
        }
        
        public int[] GetPorts(Guid classID)
        {
            var ports = new List<int>();
            var orders = settings.Where(q => q.ProductClassID == classID).ToList();
            foreach (var order in orders)
            {
                var systems = testSystems.Where(q => q.TestGroupID == order.TestGroupID);
                foreach (var system in systems)
                {
                    if (ports.Contains(system.PortSetting))
                        continue;

                    ports.Add(system.PortSetting);
                }
            }
            ports.Sort();
            return ports.ToArray();
        }

        public TestSystem GetTestSystemItem(Guid testSystemID)
        {
            return testSystems.FirstOrDefault(q => q.SystemID == testSystemID);
        }

        public TestSystem GetTestSystemItem(Guid classID, string name, int port = int.MinValue)
        {
            var groups = settings.Where(q => q.ProductClassID == classID).ToList();
            return testSystems.FirstOrDefault(
                q => groups.Any(g => g.TestGroupID == q.TestGroupID) && 
                q.SystemName == name  &&
                (port == int.MinValue || q.PortSetting == port));
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return settings.GetEnumerator();
        }
    }
}
