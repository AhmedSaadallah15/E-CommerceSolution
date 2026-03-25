using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace E_Commerce.Persistence;

internal static class SpecificationEvaluator
{

    public static IQueryable<TEntity> CreateQuery<TEntity , TKey>(IQueryable<TEntity> EntryPoint ,
        ISpecifications<TEntity, TKey> specifications)where TEntity : BaseEntity<TKey>
    {
        var Query = EntryPoint;

        if (specifications is not null)
        {
            if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
            {
                if(specifications.Criteria is not null)
                {
                    Query.Where(specifications.Criteria);
                }
                Query = specifications.IncludeExpressions.Aggregate(Query,
                    (CurrentQuery, Includes) => CurrentQuery.Include(Includes));
            }

            if(specifications.OrderBy is not null)
            {
                Query = Query.OrderBy(specifications.OrderBy);
            }
            if(specifications.OrderByDescending is not null)
            {
                Query = Query.OrderByDescending(specifications.OrderByDescending);
            }

            if (specifications.IsPaginated)
            {
                Query = Query.Skip(specifications.Skip).Take(specifications.Take);
            }
        }
        return Query;
    }



    
}
