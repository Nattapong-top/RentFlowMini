# สถาปัตยกรรมของโค้ด

**สถานะ:** ใช้งานอยู่
**อัปเดตล่าสุด:** 2026-11-29
**ผู้อ่าน:** เจ้าของโปรเจ็กต์และ AI ที่ช่วยพัฒนา

เอกสารนี้บอกว่าโค้ดแบ่งเป็นส่วนใด แต่ละส่วนอ้างถึงกันอย่างไร และข้อมูลเก็บที่ไหน การทำงานจากมุมของผู้ใช้อยู่ใน [overview.md](overview.md)

## โปรเจ็กต์ใน solution

Solution คือ `RentFlowMini.slnx` มี 3 โปรเจ็กต์

| โปรเจ็กต์ | Target | หน้าที่ |
| --- | --- | --- |
| `RentFlowMini/RentFlowApp` | `net10.0-windows` (WinForms) | หน้าจอ งานพิมพ์ และ `Program.cs` ที่ประกอบทุกส่วนเข้าด้วยกัน ได้ไฟล์ `RentFlowMiniApp.exe` |
| `RentFlowMini/RentFlow.Core` | `net10.0` | Domain, Application และ Infrastructure รวมถึง schema ของ SQLite |
| `RentFlowApp.Tests` | xUnit | เทสต์ของทุกส่วน แยกโฟลเดอร์ตามชั้น (Domain, Application, Infrastructure, UI) |

`RentFlow.Core` ใช้ `net10.0` ไม่ใช่ `net10.0-windows` เพื่อให้ compiler กันไม่ให้ logic อ้างถึง WinForms (ADR-004) namespace ทั้งหมดยังขึ้นต้นด้วย `RentFlowApp`

## ชั้นของโค้ดและทิศทางการอ้างอิง

```mermaid
flowchart TD
    Program["Program.cs<br/>เปิดฐานข้อมูล สำรองรายวัน สร้าง MainForm"]
    subgraph App["RentFlowApp (WinForms)"]
        UI["UI<br/>MainForm และ *TabControl<br/>งานพิมพ์และ PDF"]
    end
    subgraph Core["RentFlow.Core"]
        Application["Application<br/>*Service และ I*Repository"]
        Domain["Domain<br/>Room, Tenant, Bill, BillingCalculator<br/>Value Objects"]
        Infra["Infrastructure<br/>Sqlite*, InMemory*, JsonFile*<br/>ตัวส่งออก Excel"]
    end
    DB[("rentflow.db<br/>SQLite")]
    Program --> UI
    Program --> Infra
    UI --> Application
    UI --> Domain
    Application --> Domain
    Infra -- "implement I*Repository" --> Application
    Infra --> Domain
    Infra --> DB
```

| ชั้น | อยู่ที่ | หน้าที่ | ห้าม |
| --- | --- | --- | --- |
| Domain | `RentFlow.Core/Domain` | กติกาธุรกิจและการคำนวณเงิน เช่น `BillingCalculator`, `Bill`, `MonthlyMeterReading` และ Value Object เช่น `Money`, `BillingPeriod`, `RoomNumber` | อ้างถึง Application, Infrastructure, ฐานข้อมูล หรือหน้าจอ |
| Application | `RentFlow.Core/Application` | service ของแต่ละงาน เช่น `CreateMonthlyBillService` ประสานการอ่านข้อมูล เรียก Domain และสั่งบันทึก ประกาศ interface ของ repository (`I*Repository`) และคืนข้อมูลล้วน รวมข้อความภาษาไทยที่ผู้ใช้เห็น | อ้างถึง Infrastructure หรือ WinForms |
| Infrastructure | `RentFlow.Core/Infrastructure` | implement repository ด้วย SQLite (`Sqlite*`) และในหน่วยความจำสำหรับเทสต์ (`InMemory*`) อ่านเขียนไฟล์ JSON ส่งออก Excel และสำรองข้อมูล | ใส่กติกาธุรกิจ |
| UI | `RentFlowApp/UI` | รับค่าจากผู้ใช้ เรียก service และแสดงผล รวมถึงงานพิมพ์ (`*PrintDocument`) | เพิ่ม logic ใหม่ลงในหน้าจอ (ADR-004) |

หน้าจอไม่อ้างถึง Infrastructure เลย สิ่งที่มาจาก Infrastructure เช่น repository การสำรองข้อมูล (`IBackupService`) และตัวส่งออก Excel ส่งเข้ามาจาก `Program.cs` เทสต์ `UiLayerBoundaryTests` จะล้มถ้าไฟล์ใน `RentFlowApp/UI` อ้าง `RentFlowApp.Infrastructure`

ข้อยกเว้นที่ยังมีอยู่ตอนนี้:

- บางแท็บสร้าง service เองจาก repository ที่ได้รับมา แทนการรับ service จาก `Program.cs`

## ลำดับการออกบิลหนึ่งใบ

```mermaid
sequenceDiagram
    actor User as ผู้ใช้
    participant UI as MonthlyBillTabControl
    participant Service as CreateMonthlyBillService
    participant Meter as IMonthlyMeterReadingRepository
    participant Calc as BillingCalculator
    participant Bills as IBillRepository
    User->>UI: กด คำนวณและสร้างบิล
    UI->>Service: Create(CreateMonthlyBillRequest)
    Service->>Service: ตรวจว่าห้องมีผู้เช่า
    Service->>Meter: Exists(ห้อง, รอบบิล)
    Meter-->>Service: มีเลขมิเตอร์แล้ว
    Service->>Bills: GetAll() เพื่อหาเลขใบแจ้งหนี้ถัดไป
    Service->>Calc: Calculate(ค่าเช่า, มิเตอร์, อัตรา, ค่าจอดรถ, Cable TV)
    Calc-->>Service: ยอดแต่ละรายการและยอดรวม
    Service->>Bills: Add(bill)
    Service-->>UI: Bill
    UI-->>User: แสดงบิลที่ออกแล้ว
```

ถ้าห้องไม่มีผู้เช่า หรือยังไม่ได้บันทึกมิเตอร์ของรอบนั้น `Create` จะโยน `InvalidOperationException` พร้อมข้อความภาษาไทย ส่วนร่างบิลใช้ `Preview` ซึ่งคืนเหตุผลแทนการโยน exception และไม่บันทึก

## การเก็บข้อมูล

| ข้อมูล | ที่เก็บ | ผู้จัดการ |
| --- | --- | --- |
| ห้อง ผู้เช่า มิเตอร์ บิล อัตราค่าบริการ และข้อมูลใบแจ้งหนี้ | `%LocalAppData%\RentFlowMiniApp\rentflow.db` ตาราง `Rooms`, `Tenants`, `MonthlyMeterReadings`, `Bills`, `BillingSettings`, `InvoiceSettings` | `SqliteAppStorage` และ `Sqlite*Repository` |
| โหมดสี | `%LocalAppData%\RentFlowMiniApp\appearance.json` | `JsonFileAppearanceSettings` |
| ไฟล์สำรอง | `%LocalAppData%\RentFlowMiniApp\Backups\` เก็บล่าสุด 30 ไฟล์ | `SqliteBackupService` |

- schema เริ่มต้นอยู่ที่ `RentFlow.Core/Database/Sqlite/001_InitialSchema.sql` ฝังไว้ใน assembly ส่วนการอัปเดต schema ของฐานข้อมูลเดิมอยู่ใน `SchemaUpdate`
- ถ้าเครื่องมี `settings.json` จากรุ่นก่อนที่เก็บการตั้งค่าเป็นไฟล์ `SqliteAppStorage` จะนำค่าเข้าฐานข้อมูลครั้งเดียว ถ้าอ่านไฟล์ไม่ได้ โปรแกรมจะเตือน ใช้ค่าเริ่มต้นชั่วคราว และไม่แก้ไฟล์เดิม
- โปรแกรมสำรองฐานข้อมูลวันละครั้งตอนเปิดโปรแกรม ถ้าสำรองไม่สำเร็จจะเตือนแล้วเปิดโปรแกรมต่อ ก่อนกู้คืนจะเก็บสำเนาข้อมูลปัจจุบันไว้ในโฟลเดอร์ไฟล์สำรองก่อน
- เหตุผลที่ใช้ SQLite บนเครื่องเดียวอยู่ใน ADR-001

## การจัดการ error

- ข้อความ error ที่ผู้ใช้เห็นเป็นภาษาไทย สร้างใน Domain หรือ Application แล้วหน้าจอนำไปแสดง
- `Program.cs` ดัก exception ที่ไม่มีใครจัดการ แล้วแสดงข้อความกลางแทนกล่อง error ของ WinForms เพื่อไม่ให้ผู้ใช้เห็น stack trace
- ถ้าเปิดฐานข้อมูลไม่ได้ตอนเริ่มโปรแกรม จะแสดงสาเหตุเป็นภาษาไทย (`SqliteAppStorage.DescribeOpenFailure`) แล้วปิดโปรแกรม โดยไม่สร้างไฟล์ใหม่ทับ

## เทสต์

- รันทั้งหมดด้วย `dotnet test RentFlowMini.slnx`
- เทสต์ของ Domain และ Application ใช้ repository แบบ `InMemory*`
- เทสต์ของ Infrastructure ใช้ไฟล์ SQLite ชั่วคราว
- เทสต์ของ UI เปิดหน้าจอจริงในหน้าต่างที่ซ่อนไว้
- CI (`.github/workflows/dotnet.yml`) บน `windows-latest` ทุก pull request และทุก push เข้า `main` ตรวจรูปแบบโค้ดด้วย `dotnet format`, build แบบ warning เป็น error, ตรวจ package ที่มีช่องโหว่ (ตรวจไม่ได้ก็ไม่ผ่าน) แล้วรันเทสต์ เก็บผลเทสต์และ coverage เป็น artifact และสรุปไว้ในหน้าผลรัน
