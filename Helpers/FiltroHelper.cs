using System.Linq.Expressions;

namespace HelpDesk.Helpers
{
    public static class FiltroHelper
    {
        public static IQueryable<T> FiltrarPorId<T>(
            IQueryable<T> query,
            object? id) where T : class
        {
            if (id == null)
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, "Id");

            var convertedValue = Convert.ChangeType(id, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            var equality = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

            return query.Where(lambda);
        }

        public static IQueryable<T> FiltrarPorIds<T>(
            IQueryable<T> query,
            List<object>? ids) where T : class
        {
            if (ids == null || !ids.Any())
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, "Id");

            var idsConvertidos = ids
                .Select(id => Convert.ChangeType(id, property.Type))
                .ToList();

            var listType = typeof(List<>).MakeGenericType(property.Type);
            var typedList = Activator.CreateInstance(listType);
            var addMethod = listType.GetMethod("Add");

            if (addMethod != null)
            {
                foreach (var id in idsConvertidos)
                {
                    addMethod.Invoke(typedList, new[] { id });
                }
            }

            var containsMethod = listType.GetMethod("Contains", new[] { property.Type });
            if (containsMethod == null)
                return query;

            var constant = Expression.Constant(typedList);
            var containsCall = Expression.Call(constant, containsMethod, property);
            var lambda = Expression.Lambda<Func<T, bool>>(containsCall, parameter);

            return query.Where(lambda);
        }

        public static IQueryable<T> FiltrarPorDescricao<T>(
            IQueryable<T> query,
            string? descricao) where T : class
        {
            if (string.IsNullOrWhiteSpace(descricao))
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");

            try
            {
                var property = Expression.Property(parameter, "Descricao");

                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);

                if (containsMethod == null || toLowerMethod == null)
                    return query;

                var propertyToLower = Expression.Call(property, toLowerMethod);
                var valueToLower = descricao.ToLower();
                var constant = Expression.Constant(valueToLower);

                var containsExpression = Expression.Call(propertyToLower, containsMethod, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(containsExpression, parameter);

                return query.Where(lambda);
            }
            catch
            {
                return query;
            }
        }

        public static IQueryable<T> FiltrarPorAtivo<T>(
            IQueryable<T> query,
            bool? ativo) where T : class
        {
            if (!ativo.HasValue)
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");

            try
            {
                var property = Expression.Property(parameter, "Ativo");
                var constant = Expression.Constant(ativo.Value);
                var equality = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

                return query.Where(lambda);
            }
            catch
            {
                return query;
            }
        }

        public static IQueryable<T> FiltrarPorPeriodoCadastro<T>(
            IQueryable<T> query,
            DateTime? dataInicio,
            DateTime? dataFim) where T : class
        {
            var parameter = Expression.Parameter(typeof(T), "x");

            try
            {
                var property = Expression.Property(parameter, "DataCadastro");
                Expression? filterExpression = null;

                if (dataInicio.HasValue)
                {
                    var dataInicioNormalizada = dataInicio.Value.Date;
                    var constantInicio = Expression.Constant(dataInicioNormalizada, typeof(DateTime));
                    var greaterThanOrEqual = Expression.GreaterThanOrEqual(property, constantInicio);
                    filterExpression = greaterThanOrEqual;
                }

                if (dataFim.HasValue)
                {
                    var dataFimNormalizada = dataFim.Value.Date.AddDays(1).AddTicks(-1);
                    var constantFim = Expression.Constant(dataFimNormalizada, typeof(DateTime));
                    var lessThanOrEqual = Expression.LessThanOrEqual(property, constantFim);

                    filterExpression = filterExpression == null
                        ? lessThanOrEqual
                        : Expression.AndAlso(filterExpression, lessThanOrEqual);
                }

                if (filterExpression != null)
                {
                    var lambda = Expression.Lambda<Func<T, bool>>(filterExpression, parameter);
                    return query.Where(lambda);
                }
            }
            catch
            { }

            return query;
        }

        public static IQueryable<T> AplicarFiltrosCompletos<T>(
            IQueryable<T> query,
            int? id = null,
            string? descricao = null,
            bool? ativo = null,
            DateTime? dataInicio = null,
            DateTime? dataFim = null) where T : class
        {
            if (id.HasValue)
                query = FiltrarPorId(query, id.Value);

            if (!string.IsNullOrWhiteSpace(descricao))
                query = FiltrarPorDescricao(query, descricao);

            if (ativo.HasValue)
                query = FiltrarPorAtivo(query, ativo);

            if (dataInicio.HasValue || dataFim.HasValue)
                query = FiltrarPorPeriodoCadastro(query, dataInicio, dataFim);

            return query;
        }

        public static IQueryable<T> AplicarFiltroGenerico<T>(
            IQueryable<T> query,
            string nomeCampo,
            object? valor,
            TipoFiltro tipo = TipoFiltro.Igual) where T : class
        {
            if (string.IsNullOrEmpty(nomeCampo) || valor == null)
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");

            try
            {
                var property = Expression.Property(parameter, nomeCampo);

                Expression expression = tipo switch
                {
                    TipoFiltro.Igual => CriarExpressaoIgual(property, valor),
                    TipoFiltro.Contem => CriarExpressaoContem(property, valor),
                    TipoFiltro.MaiorQue => CriarExpressaoMaiorQue(property, valor),
                    TipoFiltro.MenorQue => CriarExpressaoMenorQue(property, valor),
                    TipoFiltro.MaiorOuIgual => CriarExpressaoMaiorOuIgual(property, valor),
                    TipoFiltro.MenorOuIgual => CriarExpressaoMenorOuIgual(property, valor),
                    _ => CriarExpressaoIgual(property, valor)
                };

                var lambda = Expression.Lambda<Func<T, bool>>(expression, parameter);
                return query.Where(lambda);
            }
            catch
            {
                return query;
            }
        }

        private static Expression CriarExpressaoIgual(
            MemberExpression property,
            object valor)
        {
            var convertedValue = Convert.ChangeType(valor, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            return Expression.Equal(property, constant);
        }

        private static Expression CriarExpressaoContem(
            MemberExpression property,
            object valor)
        {
            if (property.Type != typeof(string))
                throw new InvalidOperationException("Contains só funciona com strings");

            var method = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            if (method == null)
                throw new InvalidOperationException("Método Contains não encontrado");

            var constant = Expression.Constant(valor);
            return Expression.Call(property, method, constant);
        }

        private static Expression CriarExpressaoMaiorQue(
            MemberExpression property,
            object valor)
        {
            var convertedValue = Convert.ChangeType(valor, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            return Expression.GreaterThan(property, constant);
        }

        private static Expression CriarExpressaoMenorQue(
            MemberExpression property,
            object valor)
        {
            var convertedValue = Convert.ChangeType(valor, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            return Expression.LessThan(property, constant);
        }

        private static Expression CriarExpressaoMaiorOuIgual(
            MemberExpression property,
            object valor)
        {
            var convertedValue = Convert.ChangeType(valor, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            return Expression.GreaterThanOrEqual(property, constant);
        }

        private static Expression CriarExpressaoMenorOuIgual(
            MemberExpression property,
            object valor)
        {
            var convertedValue = Convert.ChangeType(valor, property.Type);
            var constant = Expression.Constant(convertedValue, property.Type);
            return Expression.LessThanOrEqual(property, constant);
        }
    }

    public enum TipoFiltro
    {
        Igual,
        Contem,
        MaiorQue,
        MenorQue,
        MaiorOuIgual,
        MenorOuIgual
    }
}
