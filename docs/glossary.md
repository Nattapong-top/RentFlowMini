# อภิธานศัพท์

**สถานะ:** ใช้งานอยู่
**อัปเดตล่าสุด:** 2026-11-28
**ผู้อ่าน:** เจ้าของโปรเจ็กต์และ AI ที่ช่วยพัฒนา

แหล่งอ้างอิงคำศัพท์กลางของโปรเจ็กต์ ใช้คำในคอลัมน์ "คำที่ใช้" ในหน้าจอและเอกสาร และใช้ชื่อในคอลัมน์ "ชื่อในโค้ด" ในโค้ด

- เพิ่มคำเมื่อเจ้าของโปรเจ็กต์ยืนยันความหมายแล้วเท่านั้น
- คำทั่วไปของ framework ให้ใส่ในหัวข้อคำศัพท์ทางเทคนิค และอย่าตีความเป็นกติกาธุรกิจ กติกาธุรกิจอยู่ใน [business-rules.md](business-rules.md)

## คำศัพท์ของงาน

| คำที่ใช้ | คำพ้อง / ภาษาอื่น | ความหมายในโปรเจ็กต์ | ชื่อในโค้ด |
| --- | --- | --- | --- |
| เลขที่ห้อง | หมายเลขห้อง, เลขห้อง, ห้องที่, Room Number | รหัสของห้องพักที่ผู้ใช้กำหนด ห้ามซ้ำและห้ามมีช่องว่าง (คำพ้องห้ามใช้ในหน้าจอและเอกสารทางการ) | `RoomNumber` |
| น้ำประปา | น้ำ, Tap Water | สาธารณูปโภคน้ำประปาในห้องพัก (คำย่อ "น้ำ" ห้ามใช้ในข้อความที่ผู้ใช้เห็นในแอป เอกสารใช้ได้) | `WaterMeter`, `WaterRate` |
| ไฟฟ้า | ไฟ, Electricity | สาธารณูปโภคไฟฟ้าในห้องพัก (คำย่อ "ไฟ" ห้ามใช้ในข้อความที่ผู้ใช้เห็นในแอป เอกสารใช้ได้) | `ElectricityMeter`, `ElectricityRate` |
| รอบบิล | Billing Period | เดือนที่ใช้คำนวณและออกบิล รูปแบบ `YYYY-MM` หน้าจอแสดงเป็นเดือนภาษาไทยและปี พ.ศ. | `BillingPeriod` |
| ผู้เช่า | Tenant | ผู้ที่ผูกกับห้องและรับผิดชอบบิล รวมถึงเจ้าของที่อยู่เองตาม ADR-005 | `Tenant` |
| ห้องว่าง | Vacant Room | ห้องที่ไม่มีผู้เช่า ออกบิลไม่ได้ | ไม่มีชื่อเฉพาะ ดูจาก `ITenantRepository` ว่าห้องมีผู้เช่าหรือไม่ |
| ย้ายออก | Move Out | บันทึกว่าผู้เช่าออกจากห้อง ห้องว่างทันทีและยกเลิกไม่ได้ | `MoveOutTenantService`, `Tenant.MoveOut` |
| เงินประกัน | Security Deposit | ยอดที่ผู้เช่าวางไว้ บันทึกเฉพาะยอด | `SecurityDeposit` |
| เลขมิเตอร์ | Meter Reading | เลขที่อ่านจากมิเตอร์น้ำประปาหรือไฟฟ้า แต่ละรอบมีเลขก่อนหน้าและเลขปัจจุบัน | `MeterReading`, `MonthlyMeterReading` |
| เลขก่อนหน้า | Previous Reading | เลขมิเตอร์ต้นรอบ ปกติเท่ากับเลขปัจจุบันของรอบก่อนหน้า | `PreviousWaterMeter`, `PreviousElectricityMeter` |
| เลขปัจจุบัน | Current Reading | เลขมิเตอร์ที่จดในรอบนี้ | `CurrentWaterMeter`, `CurrentElectricityMeter` |
| ราคากลาง | Billing Settings | อัตราที่ใช้กับทุกห้อง 5 อัตรา ตั้งที่แท็บตั้งค่าพื้นฐาน | `BillingSettings` |
| ยกเว้น Cable TV | Cable TV Exempt | ห้องที่ไม่คิดค่า Cable TV ตั้งที่ห้อง | `IsCableTvExempt` |
| บิล | Bill | ยอดเรียกเก็บของหนึ่งห้องในหนึ่งรอบบิล มี 6 รายการ | `Bill` |
| ร่างบิล | Bill Draft | ผลคำนวณให้ดูก่อนออกบิล ไม่บันทึกและไม่จองเลขใบแจ้งหนี้ | `MonthlyBillDraft`, `CreateMonthlyBillService.Preview` |
| ใบแจ้งหนี้ | Invoice | เอกสารพิมพ์ของบิลสำหรับให้ผู้เช่า | `MonthlyInvoice`, `MonthlyInvoicePrintDocument` |
| เลขใบแจ้งหนี้ | Invoice Number | เลขของบิลรูปแบบ `N001` เริ่มใหม่ทุกรอบบิล | `InvoiceNumber` |
| วันครบกำหนด | Due Date | วันสุดท้ายที่ชำระได้โดยไม่เกินกำหนด คือวันที่ 5 ของเดือนถัดจากรอบบิล | `DueDate` |
| เกินกำหนด | Overdue | บิลที่ยังไม่ชำระและเลยวันครบกำหนดแล้ว ไม่ใช่สถานะที่เก็บไว้ | `Bill.IsOverdue` |
| ดึงข้อมูลห้องใหม่ | Refresh Room Data | ปุ่มที่บิลยังไม่ชำระ ใช้ดึงค่าเช่า สถานะยกเว้น Cable TV และเลขมิเตอร์ล่าสุดเข้าบิล (ADR-003) | `LatestRoomDataForBillService` |
| รับชำระ | Record Payment | บันทึกว่าบิลชำระเต็มจำนวนแล้ว พร้อมวันที่และช่องทาง | `BillPaymentService`, `BillPayment` |
| ยอดค้างชำระ | Outstanding, Unpaid | ยอดรวมของบิลที่ยังไม่ชำระ | `OutstandingBillRow`, `UnpaidTotal` |
| ข้อมูลหอพัก | Invoice Settings | ชื่อ ที่อยู่ และบัญชีสำหรับโอน ที่พิมพ์บนใบแจ้งหนี้ | `InvoiceSettings` |

## คำศัพท์ทางเทคนิค

| คำศัพท์ | ความหมายที่ใช้ในโปรเจ็กต์ | หมายเหตุ |
| --- | --- | --- |
| Repository | ออบเจ็กต์สำหรับอ่านและเก็บข้อมูล | interface (`I*Repository`) อยู่ใน Application ตัวจริงอยู่ใน Infrastructure ดู [architecture.md](architecture.md) |
| Snapshot | ค่าที่บิลเก็บไว้ตอนออกบิล | ไม่เปลี่ยนตามข้อมูลห้องหรือผู้เช่าที่แก้ทีหลัง (ADR-003) |
| ADR | Architecture Decision Record บันทึกการตัดสินใจ | อยู่ใน [decisions.md](decisions.md) |
| BR | Business Rule กติกาธุรกิจ | อยู่ใน [business-rules.md](business-rules.md) |

## คำย่อ

| คำย่อ | ความหมายเต็ม | บริบทการใช้ |
| --- | --- | --- |
| MVP | Minimum Viable Product | ขอบเขตการพัฒนาระยะแรก ใช้ในเอกสารเก็บประวัติ |

## รูปแบบชื่อไฟล์และ class

| รูปแบบ | ความหมาย | ตัวอย่าง |
| --- | --- | --- |
| `*TabControl.cs` | หน้าจอของแต่ละแท็บในหน้าหลัก | `MeterReadingTabControl.cs` |
| `*PrintDocument.cs` | งานพิมพ์ใบแจ้งหนี้และรายงาน | `MonthlyInvoicePrintDocument.cs` |
| `*Service` | งานหนึ่งเรื่องในชั้น Application | `CreateMonthlyBillService` |
| `Sqlite*` / `InMemory*` | repository ที่เก็บใน SQLite / ในหน่วยความจำสำหรับเทสต์ | `SqliteBillRepository`, `InMemoryBillRepository` |
