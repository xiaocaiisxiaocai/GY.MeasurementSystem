using Incht.Data;
using Incht.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Repository
{
    public abstract class BaseRepository<T, TKey> where T : class, new()
    {
        protected T data;
        public ModifyType RepositoryModifyType { protected set; get; }
        protected IDbManager dbManager;

        public BaseRepository()
        {
            RepositoryModifyType = ModifyType.Add;
        }

        public virtual T GetData(TKey id, bool getDataOnly = false)
        {
            var d = default(T);
            if (!IsKeyEmpty(id))
                d = dbManager.ExecuteList<T>(CreateQuerySql(id), GetConverter()).FirstOrDefault();

            if (d == null)
            {
                if (!getDataOnly)
                    RepositoryModifyType = ModifyType.Add;
                data = CreateEmptyData();
            }
            else
            {
                if (!getDataOnly)
                    RepositoryModifyType = ModifyType.Update;
                data = d;
            }
            return data;
        }

        public virtual bool SaveData(T d)
        {
            var sql = new List<ISqlInstruction>();
            if (RepositoryModifyType == ModifyType.Add)
                sql.AddRange(CreateInsertSql(d));
            else
                sql.AddRange(CreateUpdateSql(d, data));

            if (sql.Count > 0)
                return dbManager.ExecuteBatch(sql) > 0;

            return true;
        }

        public virtual bool Delete(TKey id)
        {
            var sql = new List<ISqlInstruction>();
            sql.AddRange(CreateDeleteSql(id));

            if (sql.Count > 0)
                return dbManager.ExecuteBatch(sql) > 0;

            return true;
        }

        public virtual bool Delete(List<TKey> ids)
        {
            var sql = new List<ISqlInstruction>();
            foreach (var id in ids)
            {
                sql.AddRange(CreateDeleteSql(id));
            }
            if (sql.Count > 0)
                return dbManager.ExecuteBatch(sql) > 0;

            return true;
        }

        protected abstract T CreateEmptyData();
        protected abstract bool IsKeyEmpty(TKey id);
        protected abstract ISqlInstruction CreateQuerySql(TKey id);
        protected abstract IList<ISqlInstruction> CreateInsertSql(T d);
        protected abstract IList<ISqlInstruction> CreateUpdateSql(T newD, T oldD);
        protected abstract IList<ISqlInstruction> CreateDeleteSql(TKey id);

        protected abstract Converter<IDataRecord, T> GetConverter();


    }
}
