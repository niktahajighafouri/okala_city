# okala_city - Weather and Air Quality API

این پروژه یک Web API مبتنی بر **.NET 6.0** است که با استفاده از **Clean Architecture** طراحی شده است. هدف آن دریافت نام یک شهر و بازگرداندن اطلاعات آب و هوا و کیفیت هوای فعلی آن شهر با استفاده از **OpenWeatherMap API** است.

## نیازمندی‌ها

*   [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) یا بالاتر.
*   یک ویرایشگر کد (مانند Visual Studio 2022 یا VS Code).

## ساختار پروژه (Clean Architecture)

پروژه به چهار لایه اصلی تقسیم شده است:

1.  **`okala_city.Domain`**: شامل موجودیت‌های اصلی و مدل‌های داده‌ای (مانند `WeatherData` و `Coordinates`).
2.  **`okala_city.Application`**: شامل منطق کسب‌وکار (Use Cases) و اینترفیس‌ها (مانند `IWeatherService` و `IOpenWeatherMapClient`).
3.  **`okala_city.Infrastructure`**: شامل پیاده‌سازی اینترفیس‌های Application برای دسترسی به منابع خارجی (مانند `OpenWeatherMapClient` برای فراخوانی API).
4.  **`okala_city.Api`**: لایه Presentation که شامل کنترلرها و تنظیمات تزریق وابستگی (Dependency Injection) است.
5.  **`okala_city.Tests`**: پروژه یونیت تست برای لایه Application.

## نحوه اجرا

پروژه به گونه‌ای تنظیم شده است که با یک دستور قابل اجرا باشد.

1.  **تنظیم کلید API:**
    کلید OpenWeatherMap API در فایل `src/Api/appsettings.json` تنظیم شده است:
    ```json
    "OpenWeatherMap": {
      "ApiKey": "7bb4d8e83881aa2ca4d557412d8dc752"
    }
    ```
    در صورت نیاز به تغییر، آن را ویرایش کنید.

2.  **اجرای پروژه:**
    از دایرکتوری ریشه پروژه (`okala_city`)، دستور زیر را اجرا کنید:

    ```bash
    dotnet run --project src/Api/okala_city.Api.csproj
    ```

    API بر روی پورت‌های پیش‌فرض (معمولاً `http://localhost:5000` و `https://localhost:5001`) اجرا خواهد شد.

## استفاده از API

API از طریق Swagger UI قابل دسترسی است (معمولاً در `https://localhost:5001/swagger`).

**Endpoint:** `GET /api/Weather`

**پارامتر:** `cityName` (Query Parameter)

**مثال فراخوانی:**

```
GET /api/Weather?cityName=Tehran
```

## اجرای تست‌ها

پروژه شامل یونیت تست برای منطق اصلی برنامه (لایه Application) است.

از دایرکتوری ریشه پروژه (`okala_city`)، دستور زیر را اجرا کنید:

```bash
dotnet test
```

## ملاحظات Clean Code

*   **جداسازی نگرانی‌ها:** هر لایه مسئولیت مشخصی دارد.
*   **تزریق وابستگی (DI):** وابستگی‌ها از طریق سازنده (Constructor Injection) تزریق می‌شوند.
*   **مدل‌های تغییرناپذیر (Records):** از `record` برای مدل‌های داده‌ای Domain استفاده شده تا از تغییرناپذیری اطمینان حاصل شود.
*   **تست‌پذیری:** منطق کسب‌وکار (در `Application`) کاملاً مستقل از زیرساخت (API خارجی) است و با استفاده از Mocking (Moq) قابل تست است.
