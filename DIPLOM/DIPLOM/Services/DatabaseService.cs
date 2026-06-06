using DIPLOM.Models;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DIPLOM.Services;

public class DatabaseService
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public DatabaseService()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("http://10.0.2.2:5000/");
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    private int GetCurrentUserId() => Preferences.Default.Get("UserId", 0);

    // ==========================================
    // 1. АВТОРИЗАЦИЯ И ПОЛЬЗОВАТЕЛИ
    // ==========================================
    public async Task<User> Login(string login, string password)
    {
        var data = new { Login = login, Password = password };
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("api/auth/login", content);
        if (response.IsSuccessStatusCode)
        {
            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(resultJson, _jsonOptions);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            return null;

        throw new Exception($"Сервер вернул: {response.StatusCode}");
    }

    public async Task<bool> IsLoginExists(string login)
    {
        var response = await _client.GetAsync($"api/auth/check/{login}");
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return bool.Parse(json);
        }
        throw new Exception("Не удалось проверить логин");
    }

    public async Task<User> Register(User user)
    {
        var json = JsonSerializer.Serialize(user);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("api/auth/register", content);
        if (response.IsSuccessStatusCode)
        {
            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(resultJson, _jsonOptions);
        }

        throw new Exception($"Ошибка регистрации: {response.StatusCode}");
    }

    // ==========================================
    // 2. КАТАЛОГ И ТОВАРЫ
    // ==========================================
    public async Task<List<Product>> GetProducts()
    {
        try
        {
            var response = await _client.GetAsync("api/products");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Product>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Product>();
    }

    public async Task AddProduct(Product p)
    {
        var json = JsonSerializer.Serialize(p);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/products", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteProduct(Product p)
    {
        if (p == null) return;
        var response = await _client.DeleteAsync($"api/products/{p.Id}");
        response.EnsureSuccessStatusCode();
    }

    // ==========================================
    // 3. ИЗБРАННОЕ (СЮДА ДОБАВЛЕНЫ ОБА ОБРАБОТЧИКА)
    // ==========================================
    public async Task<List<Favorite>> GetFavorites()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return new List<Favorite>();

        try
        {
            var response = await _client.GetAsync($"api/favorites/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Favorite>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Favorite>();
    }

    public async Task AddFavorite(Favorite fav)
    {
        var json = JsonSerializer.Serialize(fav);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/favorites", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveFavorite(Favorite fav)
    {
        if (fav == null) return;
        var response = await _client.DeleteAsync($"api/favorites/{fav.Id}");
        response.EnsureSuccessStatusCode();
    }

    // Вариант 1: Если вивмодель проверяет по ID (число)
    public async Task<bool> IsFavorite(int productId)
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return false;
        try
        {
            var response = await _client.GetAsync($"api/favorites/check?userId={userId}&productId={productId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return bool.Parse(json);
            }
        }
        catch { }
        return false;
    }

    // Вариант 2: Если вивмодель передает весь товар целиком (объект Product)
    public async Task<bool> IsFavorite(Product p)
    {
        if (p == null) return false;
        return await IsFavorite(p.Id);
    }

    // ==========================================
    // 4. КОРЗИНА
    // ==========================================
    public async Task<List<CartItem>> GetCartItems()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return new List<CartItem>();

        try
        {
            var response = await _client.GetAsync($"api/cart/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<CartItem>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<CartItem>();
    }

    public async Task AddToCart(CartItem item)
    {
        var json = JsonSerializer.Serialize(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/cart", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateCartItem(CartItem item)
    {
        var json = JsonSerializer.Serialize(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PutAsync($"api/cart/{item.Id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveCartItem(CartItem item)
    {
        if (item == null) return;
        var response = await _client.DeleteAsync($"api/cart/{item.Id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task ClearCart()
    {
        int userId = GetCurrentUserId();
        var response = await _client.DeleteAsync($"api/cart/clear/{userId}");
        response.EnsureSuccessStatusCode();
    }
    // ==========================================
    // 5. ОТЗЫВЫ (Работа с сетевым API)
    // ==========================================

    // Получить все отзывы для конкретного товара
    public async Task<List<Review>> GetProductReviews(int productId)
    {
        try
        {
            var response = await _client.GetAsync($"api/reviews/product/{productId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Review>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Review>();
    }

    // Получить отзывы конкретного пользователя (вкладка "Мои отзывы")
    public async Task<List<Review>> GetUserReviews()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return new List<Review>();

        try
        {
            var response = await _client.GetAsync($"api/reviews/user/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Review>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Review>();
    }

    // Получить товары, на которые пользователь еще не оставил отзыв (вкладка "Ждут отзыва")
    public async Task<List<Product>> GetProductsAwaitingReview()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return new List<Product>();

        try
        {
            var response = await _client.GetAsync($"api/reviews/user/{userId}/awaiting");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Product>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Product>();
    }

    // Отправить новый отзыв на сервер
    public async Task AddReview(Review review)
    {
        review.UserId = GetCurrentUserId(); // Гарантируем, что отзыв от текущего юзера
        var json = JsonSerializer.Serialize(review);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/reviews", content);
        response.EnsureSuccessStatusCode();
    }

    // ==========================================
    // 6. ВОПРОСЫ ПОКУПАТЕЛЕЙ
    // ==========================================
    public async Task<List<Question>> GetProductQuestions(int productId)
    {
        try
        {
            // Отправляем ID юзера, чтобы сервер вспомнил его лайки
            int userId = Preferences.Default.Get("UserId", 0);
            var response = await _client.GetAsync($"api/questions/product/{productId}?userId={userId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Question>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Question>();
    }

    public async Task AddQuestion(Question q)
    {
        q.UserId = GetCurrentUserId();
        var json = JsonSerializer.Serialize(q);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/questions", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task VoteQuestion(int questionId, int value)
    {
        // Передаем серверу, КТО именно жмет кнопку
        int userId = Preferences.Default.Get("UserId", 0);
        var response = await _client.PostAsync($"api/questions/{questionId}/vote?userId={userId}&value={value}", null);
        response.EnsureSuccessStatusCode();
    }

    // Получить историю покупок
    public async Task<List<Order>> GetUserOrders()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return new List<Order>();
        try
        {
            var response = await _client.GetAsync($"api/orders/user/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Order>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Order>();
    }

    // Создать заказ
    public async Task CreateOrder(Order order)
    {
        var json = JsonSerializer.Serialize(order);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/orders", content);
        response.EnsureSuccessStatusCode();
    }

    // Получить ВСЕ заказы для админа
    public async Task<List<Order>> GetAllOrders()
    {
        try
        {
            var response = await _client.GetAsync("api/orders/all");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Order>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Order>();
    }

    // Изменить статус заказа
    public async Task UpdateOrderStatus(int orderId, int statusId)
    {
        var response = await _client.PutAsync($"api/orders/{orderId}/status?statusId={statusId}", null);
        response.EnsureSuccessStatusCode();
    }

    // Получить ВСЕ вопросы для панели админа
    public async Task<List<Question>> GetAllQuestions()
    {
        try
        {
            var response = await _client.GetAsync("api/questions/all");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Question>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Question>();
    }

    // Отправить ответ админа на сервер
    public async Task AnswerQuestion(int questionId, string answerText)
    {
        var data = new { AnswerText = answerText }; // Совпадает с AnswerDto на сервере
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PutAsync($"api/questions/{questionId}/answer", content);
        response.EnsureSuccessStatusCode();
    }

    // ==========================================
    // 📢 НОВЫЕ МЕТОДЫ ДЛЯ МОДЕРАЦИИ ВОПРОСОВ
    // ==========================================

    // Удалить вопрос, сохранив причину модерации на сервере
    public async Task DeleteQuestionWithReason(int questionId, int reasonId)
    {
        // Отправляем ID причины в Query string
        var response = await _client.DeleteAsync($"api/questions/{questionId}?reasonId={reasonId}");
        response.EnsureSuccessStatusCode();
    }

    // Забанить пользователя
    public async Task BanUser(int userId, int durationId, string reasonText)
    {
        // Собираем данные для бана
        var banData = new { UserId = userId, DurationId = durationId, Reason = reasonText };
        var json = JsonSerializer.Serialize(banData);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("api/auth/ban-user", content);
        response.EnsureSuccessStatusCode();
    }

    // ==========================================
    // 📢 УПРАВЛЕНИЕ ОТЗЫВАМИ ДЛЯ АДМИНА
    // ==========================================
    public async Task<List<Review>> GetAllReviews()
    {
        try
        {
            var response = await _client.GetAsync("api/reviews/all");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Review>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Review>();
    }

    public async Task DeleteReview(int reviewId)
    {
        var response = await _client.DeleteAsync($"api/reviews/{reviewId}");
        response.EnsureSuccessStatusCode();
    }

    public async Task AnswerReview(int reviewId, string answerText)
    {
        var data = new { AnswerText = answerText };
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PutAsync($"api/reviews/{reviewId}/answer", content);
        response.EnsureSuccessStatusCode();
    }
    // ==========================================
    // 📢 УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ ДЛЯ АДМИНА
    // ==========================================

    public async Task<List<User>> GetAllUsers()
    {
        try
        {
            var response = await _client.GetAsync("api/auth/users");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<User>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<User>();
    }

    public async Task UpdateUserRole(int userId, int roleId)
    {
        var response = await _client.PutAsync($"api/auth/users/{userId}/role?roleId={roleId}", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteUser(int userId)
    {
        var response = await _client.DeleteAsync($"api/auth/users/{userId}");
        response.EnsureSuccessStatusCode();
    }

    // Админское создание нового пользователя
    public async Task AdminCreateUser(User user)
    {
        var json = JsonSerializer.Serialize(user);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        // Стучимся в твой готовый метод регистрации
        var response = await _client.PostAsync("api/auth/register", content);
        response.EnsureSuccessStatusCode();
    }

    // ==========================================
    // 📢 УПРАВЛЕНИЕ ПВЗ
    // ==========================================
    public async Task<List<Pvz>> GetAllPvzs()
    {
        try
        {
            var response = await _client.GetAsync("api/pvz");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Pvz>>(json, _jsonOptions) ?? new();
            }
        }
        catch { }
        return new List<Pvz>();
    }

    public async Task AddPvz(Pvz pvz)
    {
        var json = JsonSerializer.Serialize(pvz);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("api/pvz", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePvz(int id)
    {
        var response = await _client.DeleteAsync($"api/pvz/{id}");
        response.EnsureSuccessStatusCode();
    }

}