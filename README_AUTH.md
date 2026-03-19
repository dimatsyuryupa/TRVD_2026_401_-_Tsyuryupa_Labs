# Система авторизації та ролей EcoForumAPI

## Ролі користувачів

### 1. Гість (Guest)
- **Статус:** Незареєстрований користувач
- **Доступ:** 
  - ✅ Перегляд всіх постів
  - ✅ Перегляд всіх коментарів
  - ❌ Створення постів/коментарів
  - ❌ Редагування/видалення

### 2. Користувач (User)
- **Статус:** Зареєстрований користувач
- **Доступ:**
  - ✅ Перегляд всіх постів/коментарів
  - ✅ Створення власних постів
  - ✅ Створення власних коментарів
  - ✅ Редагування/видалення власних постів
  - ✅ Редагування/видалення власних коментарів
  - ❌ Доступ до інших користувачів (крім профілю)
  - ❌ Управління ролями

### 3. Адміністратор (Admin)
- **Статус:** Повний доступ
- **Доступ:**
  - ✅ Всі можливості користувача
  - ✅ Перегляд всіх користувачів
  - ✅ Видалення будь-яких постів
  - ✅ Видалення будь-яких коментарів
  - ✅ Управління ролями
  - ✅ Видалення користувачів

## API Ендпоінти

### Аутентифікація
- `POST /api/auth/register` - Реєстрація нового користувача
- `POST /api/auth/login` - Вхід в систему
- `POST /api/auth/logout` - Вихід з системи
- `GET /api/auth/current-user` - Отримати поточного користувача

### Пости (`/api/posts`)
- `GET /api/posts` - Всі ролі
- `GET /api/posts/{id}` - Всі ролі
- `POST /api/posts` - User, Admin
- `DELETE /api/posts/{id}` - User (тільки свої), Admin (всі)

### Коментарі (`/api/comments`)
- `GET /api/comments` - Всі ролі
- `GET /api/comments/post/{postId}` - Всі ролі
- `GET /api/comments/{id}` - Всі ролі
- `POST /api/comments` - User, Admin
- `DELETE /api/comments/{id}` - User (тільки свої), Admin (всі)

### Користувачі (`/api/users`)
- `GET /api/users` - Тільки Admin
- `GET /api/users/{id}` - Тільки Admin
- `POST /api/users/register` - Всі ролі
- `DELETE /api/users/{id}` - Тільки Admin
- `GET /api/users/profile` - User, Admin (власний профіль)

### Ролі (`/api/roles`)
- `GET /api/roles` - Тільки Admin
- `GET /api/roles/{id}` - Тільки Admin
- `POST /api/roles` - Тільки Admin
- `DELETE /api/roles/{id}` - Тільки Admin

## Приклади використання

### Реєстрація
```json
POST /api/auth/register
{
  "username": "newuser",
  "email": "user@example.com",
  "password": "password123",
  "roleId": 3  // User role
}
```

### Вхід
```json
POST /api/auth/login
{
  "username": "newuser",
  "email": "user@example.com", 
  "password": "password123"
}
```

### Створення поста (з токеном)
```json
POST /api/posts
{
  "title": "Мій перший пост",
  "content": "Це контент мого поста",
  "userId": 1  // Автоматично встановлюється для звичайних користувачів
}
```

## Механізм авторизації

Система використовує:
1. **Session-based authentication** - зберігання даних у сесії
2. **Custom Authorization Attribute** - `[RequireRole]`
3. **Role-based access control** - перевірка ролей для кожного ендпоінту

### Атрибути доступу
```csharp
[RequireRole(UserRole.Guest, UserRole.User, UserRole.Admin)]  // Всі
[RequireRole(UserRole.User, UserRole.Admin)]                 // Зареєстровані
[RequireRole(UserRole.Admin)]                                // Тільки адміністратори
```

## Безпека

- ✅ Перевірка прав доступу на рівні контролерів
- ✅ Користувачі можуть редагувати тільки власний контент
- ✅ Адміністратори мають повний доступ
- ✅ Сесії з таймаутом 30 хвилин
- ✅ CORS налаштований для Swagger UI
