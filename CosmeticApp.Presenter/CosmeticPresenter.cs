using System;
using System.Linq;
using CosmeticApp.Logic;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.Presenter
{
    /// <summary>
    /// Presenter для управления взаимодействием между View и бизнес-логикой
    /// </summary>
    public class CosmeticPresenter
    {
        private readonly ICosmeticView _view;
        private readonly ICosmeticLogic _cosmeticLogic;

        /// <summary>
        /// Инициализирует новый экземпляр класса CosmeticPresenter
        /// </summary>
        /// <param name="view">Представление для отображения данных</param>
        /// <param name="cosmeticLogic">Бизнес-логика для работы с косметическими продуктами</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если view или cosmeticLogic равны null</exception>
        public CosmeticPresenter(ICosmeticView view, ICosmeticLogic cosmeticLogic)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _cosmeticLogic = cosmeticLogic ?? throw new ArgumentNullException(nameof(cosmeticLogic));

            SubscribeToViewEvents();
        }

        /// <summary>
        /// Подписывается на события представления
        /// </summary>
        private void SubscribeToViewEvents()
        {
            _view.LoadCosmeticsRequested += OnLoadCosmeticsRequested;
            _view.CosmeticSelected += OnCosmeticSelected;
            _view.CosmeticCreateRequested += OnCosmeticCreateRequested;
            _view.CosmeticUpdateRequested += OnCosmeticUpdateRequested;
            _view.CosmeticDeleteRequested += OnCosmeticDeleteRequested;
            _view.FilterByBrandRequested += OnFilterByBrandRequested;
            _view.FilterExpensiveRequested += OnFilterExpensiveRequested;
        }

        /// <summary>
        /// Обрабатывает событие запроса загрузки всех косметических продуктов
        /// </summary>
        private void OnLoadCosmeticsRequested(object? sender, EventArgs eventArgs)
        {
            try
            {
                var cosmetics = _cosmeticLogic.GetAllCosmetics();
                _view.DisplayCosmetics(cosmetics);
                _view.DisplayMessage("Данные успешно загружены");
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка загрузки: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие выбора конкретного косметического продукта
        /// </summary>
        private void OnCosmeticSelected(object? sender, int cosmeticId)
        {
            try
            {
                var cosmetic = _cosmeticLogic.ReadById(cosmeticId);
                if (cosmetic != null)
                {
                    _view.PopulateForm(cosmetic);
                }
                else
                {
                    _view.DisplayError("Продукт не найден");
                }
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка поиска: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса создания нового косметического продукта
        /// </summary>
        private void OnCosmeticCreateRequested(object? sender, Cosmetic cosmetic)
        {
            try
            {
                ValidateCosmetic(cosmetic);
                _cosmeticLogic.Create(cosmetic);
                _view.ClearForm();
                _view.DisplayMessage("Продукт успешно создан");
                RefreshCosmeticsList();
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка создания: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса обновления существующего косметического продукта
        /// </summary>
        private void OnCosmeticUpdateRequested(object? sender, Cosmetic cosmetic)
        {
            try
            {
                ValidateCosmetic(cosmetic);
                _cosmeticLogic.Update(cosmetic);
                _view.ClearForm();
                _view.DisplayMessage("Продукт успешно обновлен");
                RefreshCosmeticsList();
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка обновления: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса удаления косметического продукта
        /// </summary>
        private void OnCosmeticDeleteRequested(object? sender, int cosmeticId)
        {
            try
            {
                _cosmeticLogic.Delete(cosmeticId);
                _view.ClearForm();
                _view.DisplayMessage("Продукт успешно удален");
                RefreshCosmeticsList();
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка удаления: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие фильтрации продуктов по бренду
        /// </summary>
        private void OnFilterByBrandRequested(object? sender, Brand brand)
        {
            try
            {
                var cosmetics = _cosmeticLogic.GetCosmeticsByBrand(brand);
                _view.DisplayCosmetics(cosmetics);
                _view.DisplayMessage($"Отфильтровано по бренду: {brand}");
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка фильтрации: {exception.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие фильтрации дорогих продуктов
        /// </summary>
        private void OnFilterExpensiveRequested(object? sender, decimal priceThreshold)
        {
            try
            {
                var cosmetics = _cosmeticLogic.GetExpensiveCosmetics(priceThreshold);
                _view.DisplayCosmetics(cosmetics);
                _view.DisplayMessage($"Отфильтрованы дорогие продукты (>{priceThreshold:C})");
            }
            catch (Exception exception)
            {
                _view.DisplayError($"Ошибка фильтрации: {exception.Message}");
            }
        }

        /// <summary>
        /// Обновляет список косметических продуктов в представлении
        /// </summary>
        private void RefreshCosmeticsList()
        {
            var cosmetics = _cosmeticLogic.GetAllCosmetics();
            _view.DisplayCosmetics(cosmetics);
        }

        /// <summary>
        /// Проверяет валидность данных косметического продукта
        /// </summary>
        /// <param name="cosmetic">Косметический продукт для проверки</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если cosmetic равен null</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если данные продукта невалидны</exception>
        private void ValidateCosmetic(Cosmetic cosmetic)
        {
            if (cosmetic == null)
                throw new ArgumentNullException(nameof(cosmetic), "Продукт не может быть null");

            if (string.IsNullOrWhiteSpace(cosmetic.Name))
                throw new ArgumentException("Название продукта не может быть пустым");

            if (cosmetic.Price <= 0)
                throw new ArgumentException("Цена продукта должна быть положительной");

            if (cosmetic.ExpiryInMonths <= 0)
                throw new ArgumentException("Срок годности должен быть положительным");
        }
    }
}