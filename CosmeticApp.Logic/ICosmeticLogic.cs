using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CosmeticApp.Model;

namespace CosmeticApp.Logic
{
    /// <summary>
    /// Определяет контракт бизнес-логики для работы с косметическими продуктами
    /// </summary>
    public interface ICosmeticLogic
    {
        /// <summary>
        /// Создает новый косметический продукт
        /// </summary>
        /// <param name="cosmetic">Объект Cosmetic для создания</param>
        void Create(Cosmetic cosmetic);

        /// <summary>
        /// Удаляет косметический продукт по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор удаляемого продукта</param>
        void Delete(int id);

        /// <summary>
        /// Получает косметический продукт по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор искомого продукта</param>
        /// <returns>Найденный объект Cosmetic</returns>
        Cosmetic ReadById(int id);

        /// <summary>
        /// Обновляет данные существующего косметического продукта
        /// </summary>
        /// <param name="cosmetic">Объект Cosmetic с обновленными данными</param>
        void Update(Cosmetic cosmetic);

        /// <summary>
        /// Получает все косметические продукты
        /// </summary>
        /// <returns>Коллекция всех косметических продуктов</returns>
        IEnumerable<Cosmetic> GetAllCosmetics();

        /// <summary>
        /// Получает косметические продукты указанного бренда
        /// </summary>
        /// <param name="brand">Бренд для фильтрации продуктов</param>
        /// <returns>Коллекция продуктов отфильтрованная по бренду</returns>
        IEnumerable<Cosmetic> GetCosmeticsByBrand(Brand brand);

        /// <summary>
        /// Получает косметические продукты, цена которых превышает заданный порог
        /// </summary>
        /// <param name="threshold">Пороговая стоимость</param>
        /// <returns>Коллекция дорогих продуктов</returns>
        IEnumerable<Cosmetic> GetExpensiveCosmetics(decimal threshold);
    }
}