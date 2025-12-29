# Person Service (gRPC CRUD)

## 📌 معرفی پروژه

این پروژه به عنوان یک تسک فنی جهت ارزیابی رویکرد طراحی، معماری و شیوه حل مسئله پیاده‌سازی شده است.

در این پروژه یک سرویس مدیریت اشخاص (Person) با عملیات CRUD پیاده‌سازی شده که به جای REST از **gRPC و Protocol Buffers** استفاده می‌کند.

---

## 🎯 اهداف پروژه
- پیاده‌سازی CRUD بر اساس مدل داده مشخص‌شده
- استفاده از gRPC به جای REST
- رعایت اصول Clean Architecture
- رعایت اصول شی‌گرایی (OOP)
- جداسازی Concernها (API / Application / Infrastructure / Domain)
- مدیریت خطاها به صورت استاندارد
- آمادگی برای توسعه‌پذیری و مقیاس‌پذیری

---

## 🧱 مدل داده (Domain Model)

```text
Person
- Id (Guid)
- FirstName
- LastName
- NationalCode
- BirthDate


🏗 معماری پروژه

پروژه بر اساس Clean Architecture پیاده‌سازی شده است:

PersonService
│
├── PersonService.Api            → gRPC Endpoints
├── PersonService.Application    → Business Logic
├── PersonService.Domain         → Entities & Value Objects
├── PersonService.Infrastructure → EF Core, SQLite, Repositories

Design Patterns استفاده‌شده:

Repository Pattern

Dependency Injection

Domain-Driven Design (Entity behavior)

gRPC Contract First Design

⚙️ تکنولوژی‌ها

.NET 8

gRPC

Protocol Buffers

Entity Framework Core

SQLite

Clean Architecture

🔌 gRPC Methods
Method	Description
Create	ایجاد شخص جدید
GetById	دریافت شخص بر اساس Id
GetAll	دریافت لیست اشخاص
Update	بروزرسانی اطلاعات
Delete	حذف شخص

🚀 نحوه اجرا
dotnet restore
dotnet ef database update --project PersonService.Infrastructure --startup-project PersonService.Api
dotnet run --project PersonService.Api

🧪 تست API

برای تست gRPC می‌توان از ابزارهای زیر استفاده کرد:

Postman (gRPC Mode)

BloomRPC

grpcurl

توجه: gRPC نیازمند HTTP/2 است.

⚠️ مدیریت خطاها

در صورت بروز خطا:
خطای NotFound با StatusCode مناسب برگردانده می‌شود
خطاهای Validation قبل از ذخیره بررسی می‌شوند
خطاهای دیتابیس مدیریت شده‌اند

📚 منابع

Microsoft gRPC Docs
Protocol Buffers Documentation
Clean Architecture by Robert C. Martin