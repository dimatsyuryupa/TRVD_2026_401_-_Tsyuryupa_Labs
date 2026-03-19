# Валідація даних користувача

## 🔐 Вимоги до пароля

### Правила валідації:
- **Мінімальна довжина:** 8 символів
- **Максимальна довжина:** 100 символів
- **Обов'язкові символи:**
  - ✅ Хоча б одна маленька літера (a-z)
  - ✅ Хоча б одна велика літера (A-Z)
  - ✅ Хоча б одна цифра (0-9)
  - ✅ Хоча б один спеціальний символ (@ $ ! % * ? &)

### Приклади правильних паролів:
```
✅ Password123!
✅ MySecure@Pass
✅ Test1234$
✅ AdminPass*2024
```

### Приклади неправильних паролів:
```
❌ password (немає великих літер та спеціальних символів)
❌ PASSWORD (немає маленьких літер та спеціальних символів)
❌ Password123 (немає спеціального символу)
❌ Pass! (замало символів)
❌ MyPasswordThatIsWayTooLongAndExceedsTheMaximumAllowedLengthOfOneHundredCharacters
```

---

## 👤 Вимоги до нікнейму (Username)

### Правила валідації:
- **Мінімальна довжина:** 3 символи
- **Максимальна довжина:** 20 символів
- **Дозволені символи:**
  - ✅ Латинські літери (a-z, A-Z)
  - ✅ Цифри (0-9)
  - ✅ Підкреслення (_)

### Приклади правильних нікнеймів:
```
✅ john_doe
✅ user123
✅ admin_2024
✅ test_user
✅ player1
```

### Приклади неправильних нікнеймів:
```
❌ jo (замало символів)
❌ this_username_is_way_too_long_for_the_system (забагато символів)
❌ john.doe (крапка не дозволена)
❌ user-name (дефіс не дозволений)
❌ юзер (кирилиця не дозволена)
❌ user@name (символ @ не дозволений)
```

---

## 📧 Вимоги до Email

### Правила валідації:
- **Максимальна довжина:** 100 символів
- **Формат:** стандартний email формат
- **Унікальність:** кожен email може бути використаний тільки один раз

### Приклади правильних email:
```
✅ user@example.com
✅ john.doe@domain.org
✅ test_user123@company.co.uk
```

---

## 🔒 Безпека

### Хешування паролів:
- **Алгоритм:** PBKDF2 з SHA256
- **Ітерації:** 10,000
- **Сіль:** 16 байт випадкових даних
- **Зберігання:** Base64 закодований рядок

### Перевірка унікальності:
- **Username:** перевірка без урахування регістру
- **Email:** перевірка без урахування регістру
- **Помилки:** детальні повідомлення про помилки

---

## 🚨 Повідомлення про помилки

### Приклади відповідей API:

#### Невалідний пароль:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Password": [
      "Password must be at least 8 characters long",
      "Password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character"
    ]
  }
}
```

#### Невалідний нікнейм:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Username": [
      "Username must be at least 3 characters long",
      "Username can only contain letters, numbers and underscores"
    ]
  }
}
```

#### Існуючий нікнейм/email:
```json
{
  "message": "Username already exists"
}
```

---

## 🧪 Тестування

### Тестові дані для адміністратора:
- **Username:** `admin`
- **Email:** `admin@ecoforum.com`
- **Password:** `Admin123!`

### Рекомендації для тестування:
1. Спробуйте зареєструвати користувача з коротким паролем
2. Спробуйте зареєструвати користувача з простим паролем
3. Спробуйте зареєструвати користувача з недозволеними символами в нікнеймі
4. Спробуйте зареєструвати користувача з існуючим нікнеймом/email
