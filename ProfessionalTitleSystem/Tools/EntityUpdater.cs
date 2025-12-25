namespace ProfessionalTitleSystem.Tools
{
    /// <summary>
    /// 忽略null值字段更新
    /// </summary>
    public static class EntityUpdater
    {
        public static void UpdateNotNullProperties<TSource, TTarget>(TSource source, TTarget target)
            where TSource : class
            where TTarget : class
        {
            var sourceProperties = typeof(TSource).GetProperties();
            var targetProperties = typeof(TTarget).GetProperties()
                .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var sourceProp in sourceProperties)
            {
                // 获取源属性值
                var value = sourceProp.GetValue(source);
                if (value == null)
                    continue;

                // 找到目标中对应的属性并更新
                if (targetProperties.TryGetValue(sourceProp.Name, out var targetProp) &&
                    targetProp.CanWrite &&
                    targetProp.PropertyType.IsAssignableFrom(sourceProp.PropertyType))
                {
                    targetProp.SetValue(target, value);
                }
            }
        }
    }
}
