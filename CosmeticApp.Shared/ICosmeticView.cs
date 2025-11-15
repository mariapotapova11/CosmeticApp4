using System;
using System.Collections.Generic;
using CosmeticApp.Model;

namespace CosmeticApp.Shared
{
    /// <summary>
    /// Интерфейс представления для работы с косметическими продуктами
    /// </summary>
    public interface ICosmeticView
    {
        /// <summary>
        /// Событие запроса загрузки всех косметических продуктов
        /// </summary>
        event EventHandler LoadCosmeticsRequested;

        /// <summary>
        /// Событие выбора конкретного косметического продукта
        /// </summary>
        event EventHandler<int> CosmeticSelected;

        /// <summary>
        /// Событие запроса создания нового косметического продукта
        /// </summary>
        event EventHandler<Cosmetic> CosmeticCreateRequested;

        /// <summary>
        /// Событие запроса обновления существующего косметического продукта
        /// </summary>
        event EventHandler<Cosmetic> CosmeticUpdateRequested;

        /// <summary>
        /// Событие запроса удаления косметического продукта
        /// </summary>
        event EventHandler<int> CosmeticDeleteRequested;

        /// <summary>
        /// Событие фильтрации продуктов по бренду
        /// </summary>
        event EventHandler<Brand> FilterByBrandRequested;

        /// <summary>
        /// Событие фильтрации дорогих продуктов
        /// </summary>
        event EventHandler<decimal> FilterExpensiveRequested;

        /// <summary>
        /// Отображает список косметических продуктов
        /// </summary>
        /// <param name="cosmetics">Коллекция косметических продуктов для отображения</param>
        void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics);

        /// <summary>
        /// Отображает информационное сообщение для пользователя
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        void DisplayMessage(string message);

        /// <summary>
        /// Отображает сообщение об ошибке
        /// </summary>
        /// <param name="error">Текст ошибки</param>
        void DisplayError(string error);

        /// <summary>
        /// Очищает форму ввода данных
        /// </summary>
        void ClearForm();

        /// <summary>
        /// Заполняет форму данными выбранного косметического продукта
        /// </summary>
        /// <param name="cosmetic">Косметический продукт для отображения в форме</param>
        void PopulateForm(Cosmetic cosmetic);
    }
}