# Enterprise DataBridge backlog

Replaces the seven-task prototype plan. All entries are Planned. The current in-memory preview remains a foundation only.

## DBE01

### Connection profiles and secret references

**Milestone** M1 · **Sprint** E01 · **Dependency** —

**User story** بصفتي مسؤول بيانات أحتاج اتصالات SQL وWindows وEntra وAzure SQL مع مراجع أسرار واختبار اتصال حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Connections(Id,Provider,Endpoint,SecretRef,Owner,Version). ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE01-T1 • جرّب رمزًا منتهيًا وTLS غير صالح وتغيير مالك الاتصال. لا تُرجع السر للمتصفح.
- DBE01-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE01-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE01-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): connection profiles and secret references`

## DBE02

### Metadata inventory and type capabilities

**Milestone** M1 · **Sprint** E01 · **Dependency** DBE01

**User story** بصفتي مسؤول بيانات أحتاج اكتشاف الجداول والعروض والأعمدة والأنواع ودقة القيم حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** SchemaSnapshots(Id,ConnectionId,Hash,MetadataJson). ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE02-T1 • اختبر identity وcomputed وrowversion وLOB وcollation وأنواعًا غير مدعومة. اعرض سبب الاستثناء.
- DBE02-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE02-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE02-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): metadata inventory and type capabilities`

## DBE03

### Versioned mapping and comparison policies

**Milestone** M1 · **Sprint** E02 · **Dependency** DBE02

**User story** بصفتي مسؤول بيانات أحتاج خرائط يدوية وآلية للأسماء والمفاتيح المركبة والسياسات حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Projects وMappings وMappingVersions مع Unique(Project,Version). ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE03-T1 • اختبر اختلاف الأسماء ومفتاحًا مركبًا وNULL ومسافات وحالة الأحرف وهامش decimal.
- DBE03-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE03-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE03-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): versioned mapping and comparison policies`

## DBE04

### Enterprise workspace and permissions

**Milestone** M1 · **Sprint** E02 · **Dependency** DBE03

**User story** بصفتي مسؤول بيانات أحتاج صلاحيات للمشاهدة والمقارنة والتصدير والتطبيق والاعتماد حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Workspaces وMemberships وAuditEntries. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE04-T1 • اختبر اعتراض معرف مشروع ورفع صلاحية في DTO. التصدير والتنفيذ يحتاجان صلاحيات المورد.
- DBE04-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE04-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE04-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): enterprise workspace and permissions`

## DBE05

### Stable source adapters and capability report

**Milestone** M2 · **Sprint** E03 · **Dependency** DBE04

**User story** بصفتي مسؤول بيانات أحتاج قراءة SQL وAzure SQL وصادرات snapshots بعقود محددة حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** SourceVersions وCapabilitiesJson. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE05-T1 • ابدأ SQL إلى SQL. دعم backups يحتاج adapter لاستعادة نسخة معزولة وترخيصًا موثقًا. لا تقرأ backup خامًا كمجرد جدول.
- DBE05-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE05-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE05-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): stable source adapters and capability report`

## DBE06

### Streaming composite key comparison

**Milestone** M2 · **Sprint** E03 · **Dependency** DBE05

**User story** بصفتي مسؤول بيانات أحتاج مقارنة بترتيب مفاتيح مركبة وذاكرة محدودة حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Runs وRunPartitions وComparisonSpecHash. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE06-T1 • اختبر مفاتيح سالبة وصفر وGUID وNULL وcollation. ترتيب CLR يجب أن يطابق SQL أو يستعمل مقارنة canonical واضحة.
- DBE06-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE06-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE06-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): streaming composite key comparison`

## DBE07

### Column diff and large object handling

**Milestone** M2 · **Sprint** E04 · **Dependency** DBE06

**User story** بصفتي مسؤول بيانات أحتاج فروق على مستوى الخلية مع مقارنة LOB محدودة الذاكرة حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Differences وDifferenceCells مع فهرس Run,Kind,Key. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE07-T1 • اختبر Unicode وXML وJSON وbinary. hash يفحص المرشحين مع تحقق قيم كامل عند الحاجة ولا يعد برهان تطابق بلا سياسة معلنة.
- DBE07-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE07-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE07-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): column diff and large object handling`

## DBE08

### Partition scheduling and checkpoint recovery

**Milestone** M2 · **Sprint** E04 · **Dependency** DBE07

**User story** بصفتي مسؤول بيانات أحتاج تقسيم نطاقات وإيقاف واستكمال وضغط رجوعي حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Checkpoints وWorkerLeases وPartitionBoundaries. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE08-T1 • أوقف قبل وبعد commit. لا تتقدم بالمفتاح المقروء غير المستهلك. تغيير النسخة الثابتة يمنع استكمالًا مضللًا.
- DBE08-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE08-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE08-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): partition scheduling and checkpoint recovery`

## DBE09

### Virtualized diff review and reports

**Milestone** M2 · **Sprint** E05 · **Dependency** DBE08

**User story** بصفتي مسؤول بيانات أحتاج واجهة Angular افتراضية واختيار صفوف وأعمدة وتصدير CSV وHTML وJSON حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Selections وReportExports. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE09-T1 • اختبر مليون فرق بدون تحميله للمتصفح وفلترًا بلا نتائج وتصديرًا يعيد التفويض عند التنزيل.
- DBE09-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE09-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE09-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): virtualized diff review and reports`

## DBE10

### Dependency aware patch planner

**Milestone** M3 · **Sprint** E05 · **Dependency** DBE09

**User story** بصفتي مسؤول بيانات أحتاج خطة INSERT UPDATE DELETE اختيارية وترتيب العلاقات حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** PatchPlans وPatchSteps وSchemaDependencyEdges. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE10-T1 • إدراج الأب قبل الابن وحذف الابن قبل الأب. افحص FK cycles واعرض معالجة صريحة. الحذف معطّل افتراضيًا حتى اختياره.
- DBE10-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE10-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE10-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): dependency aware patch planner`

## DBE11

### Standalone SQL and portable patch bundles

**Milestone** M3 · **Sprint** E06 · **Dependency** DBE10

**User story** بصفتي مسؤول بيانات أحتاج ملف SQL واحد أو ZIP دفعات مع manifest وتوقيع وبصمات حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** PatchArtifacts وContentHashes. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE11-T1 • اختبر علامات اقتباس وNULL وbinary ودقة decimal. افحص قابلية التنفيذ المستقل وسلامة الحزمة بعد تعديل بايت.
- DBE11-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE11-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE11-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): standalone sql and portable patch bundles`

## DBE12

### Direct synchronization executor

**Milestone** M3 · **Sprint** E06 · **Dependency** DBE11

**User story** بصفتي مسؤول بيانات أحتاج تنفيذ مباشر أو من حزمة مع حدود معاملات وإلغاء حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Executions وExecutionBatches وRequestKeys. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE12-T1 • اختبر نقص صلاحية وفشل دفعة وطلب مكرر. لا تدّع ذرية تشغيل متعدد المعاملات. اعرض ما ثبت وما يمكن استكماله.
- DBE12-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE12-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE12-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): direct synchronization executor`

## DBE13

### Conflict policies and guarded writes

**Milestone** M3 · **Sprint** E07 · **Dependency** DBE12

**User story** بصفتي مسؤول بيانات أحتاج Skip وFail وRecompare عند تغير الهدف حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Conflicts وExpectedTargetFingerprints. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE13-T1 • اختبر كاتبًا متزامنًا وقيمة هدف تغيرت ثم رجعت وrowversion مختلفًا. افصل سياسة overwrite المعتمدة عن الإعداد الافتراضي.
- DBE13-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE13-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE13-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): conflict policies and guarded writes`

## DBE14

### Before images rollback and reconciliation

**Milestone** M3 · **Sprint** E07 · **Dependency** DBE13

**User story** بصفتي مسؤول بيانات أحتاج صور قبلية وخطة عكس والتحقق بعد التنفيذ حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** BeforeImages وVerificationRuns وRetentionPolicy. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE14-T1 • أثبت الاستعادة على نسخة معزولة. العكس قد يتعارض مع كتابات لاحقة أو آثار triggers فلا تعد باسترجاع شامل تلقائي.
- DBE14-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE14-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE14-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): before images rollback and reconciliation`

## DBE15

### Identity constraints triggers and temporal tables

**Milestone** M3 · **Sprint** E08 · **Dependency** DBE14

**User story** بصفتي مسؤول بيانات أحتاج سياسات صريحة للميزات الخاصة في SQL Server حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** ExecutionOptions وCapabilityDecisions. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE15-T1 • اختبر IDENTITY_INSERT وFK وtriggers والتاريخ الزمني. لا تعطل constraints أو triggers بصمت وامنع خيارات لا يمكن التحقق منها.
- DBE15-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE15-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE15-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): identity constraints triggers and temporal tables`

## DBE16

### Schema object comparison and drift

**Milestone** M4 · **Sprint** E08 · **Dependency** DBE15

**User story** بصفتي مسؤول بيانات أحتاج الجداول والأعمدة والفهارس والقيود والعروض والإجراءات والدوال حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** SchemaObjects وSchemaDiffs. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE16-T1 • اختبر إعادة تسمية مقابل حذف وإضافة واعتماد إجراء على view. لا تفترض أن النص المختلف يعني اختلافًا وظيفيًا.
- DBE16-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE16-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE16-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): schema object comparison and drift`

## DBE17

### Schema deployment expand and contract

**Milestone** M4 · **Sprint** E09 · **Dependency** DBE16

**User story** بصفتي مسؤول بيانات أحتاج سكربت DDL مرتب مع بيان أثر وفحص ما قبل التنفيذ حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** SchemaPlans وPreflightResults. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE17-T1 • اختبر تغيير نوع يفقد بيانات وNOT NULL مع صفوف قديمة. افصل backfill عن القيد واختبر downgrade وحدود الرجوع.
- DBE17-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE17-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE17-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): schema deployment expand and contract`

## DBE18

### CLI API and scheduled comparisons

**Milestone** M4 · **Sprint** E09 · **Dependency** DBE17

**User story** بصفتي مسؤول بيانات أحتاج CLI بعقود exit codes وAPI وجدولة وسياسة retries حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Schedules وScheduleRuns وWebhookDeliveries. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE18-T1 • اختبر missed run وDST وoverlap وidempotency. أرسل webhook بمعرف تسليم وتوقيع وامنع SSRF بإعداد وجهات موثوقة.
- DBE18-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE18-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE18-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): cli api and scheduled comparisons`

## DBE19

### Review approvals and deployment gates

**Milestone** M4 · **Sprint** E10 · **Dependency** DBE18

**User story** بصفتي مسؤول بيانات أحتاج اعتماد مستقل للحزمة قبل تطبيقها على بيئة حساسة حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Approvals وEnvironmentPolicies. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE19-T1 • اختبر رفض صاحب الحزمة وموافقة نسخة قديمة وتغيير الحزمة بعد الاعتماد. اربط الموافقة ببصمة المحتوى والبيئة.
- DBE19-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE19-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE19-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): review approvals and deployment gates`

## DBE20

### Schema snapshots backup adapters and provider extensions

**Milestone** M4 · **Sprint** E10 · **Dependency** DBE19

**User story** بصفتي مسؤول بيانات أحتاج واجهات adapters لإضافة PostgreSQL وMySQL لاحقًا حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** ProviderRegistry وAdapterVersions. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE20-T1 • ابدأ باختبارات عقد SQL Server. سجل اختلاف semantics لكل موفر. دعم المنافسين لنسخ backup وscript folders هدف تحقق مستقل قبل إعلان التكافؤ.
- DBE20-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE20-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE20-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): schema snapshots backup adapters and provider extensions`

## DBE21

### Hundred million row benchmark suite

**Milestone** M5 · **Sprint** E11 · **Dependency** DBE20

**User story** بصفتي مسؤول بيانات أحتاج قياسات 100K و1M و10M و100M مع توزيع فروق منحاز حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** BenchmarkRuns وHardwareManifest. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE21-T1 • سجل RAM وGC وIO وtempdb والقراءات. نفذ 100M فقط على موارد كافية وسم النتائج غير المنفذة بوضوح.
- DBE21-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE21-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE21-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): hundred million row benchmark suite`

## DBE22

### Search audit and operational telemetry

**Milestone** M5 · **Sprint** E11 · **Dependency** DBE21

**User story** بصفتي مسؤول بيانات أحتاج بحث Elasticsearch في سجل التشغيل وتتبع OpenTelemetry حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** Outbox وAuditProjectionVersion. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE22-T1 • SQL مرجع بيانات المقارنة. لا تفهرس قيم الخلايا الحساسة. اختبر إصدارًا قديمًا وإعادة بناء alias وتأخر الفهرسة.
- DBE22-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE22-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE22-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): search audit and operational telemetry`

## DBE23

### Explainable plans and resource budgets

**Milestone** M5 · **Sprint** E12 · **Dependency** DBE22

**User story** بصفتي مسؤول بيانات أحتاج تفسير تكلفة الخطة وتوقع الحجم وحدود CPU وIO والتزامن حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** ResourceBudgets وPlanEstimates. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE23-T1 • افصل التقدير عن القياس. اختبر throttling وقرصًا ممتلئًا ووقتًا متبقيًا غير موثوق. لا تستخدم توقعًا دقيقًا بلا عينة.
- DBE23-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE23-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE23-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): explainable plans and resource budgets`

## DBE24

### Product release and competitor acceptance evidence

**Milestone** M5 · **Sprint** E12 · **Dependency** DBE23

**User story** بصفتي مسؤول بيانات أحتاج إصدار موثق ومصفوفة قدرات وقابلية إعادة الإنتاج حتى أستطيع مراجعة البيانات وإصلاحها بصورة قابلة للتتبع.

**Database** ReleaseEvidence وCapabilityStatus. ترحيل EF مراجع مع فحص upgrade على نسخة سابقة وخطة rollback حسب أثر البيانات.

**Backend** ASP.NET Core handlers typed DTOs، EF Core وLINQ للإعدادات وسجلات التحكم. القراءة الضخمة تحتاج projections وstreaming. يسمح ADO.NET أو SqlBulkCopy داخل adapter موثق عندما يتطلب الحجم ذلك. لا SQL حر من المتصفح.

**Frontend** Angular feature component مع loading وempty وerror وcancel وحالة صلاحيات. افصل التحديد في الصفحة عن تحديد كل النتائج. اعرض مصدر الحقيقة وحداثة البيانات.

**API** /api/v1/projects/{id} أو /api/v1/runs/{id} حسب المورد. وثّق OpenAPI وProblemDetails وحدود الطلب وETag وIdempotency-Key عند الكتابة. افحص النطاق قبل القراءة والتنفيذ.

**Acceptance and tests**

- DBE24-T1 • نفّذ قبول UI وCLI وAPI والاستعادة والتزامن. لا تعلن أن كل ميزات المنافسين مكتملة قبل اجتياز مصفوفة المقارنة.
- DBE24-T2 • طلب من مؤسسة أخرى يُرفض دون تعديل SQL أو ملفات المخرجات.
- DBE24-T3 • إلغاء واعادة محاولة لا يكرر الأثر، وتظهر نتيجة الفشل بدقة في UI وCLI.
- DBE24-T4 • دليل الأداء على بيانات معلومة وتقرير حالة قبل وبعد، مع اختبارات العقد للأجزاء المتأثرة.

**Definition of done** اختبارات ذات بيانات ثابتة، migration SQL مراجع، قرار تصميم عند الحاجة، نتيجة أداء، وثائق تشغيل ورابط PR في TRACKER.

**Commit** `feat(databridge): product release and competitor acceptance evidence`

