# AWS: Elastic Beanstalk + Amazon RDS for SQL Server

Це інструкція, а не звіт про хмарне розгортання. Застосунок навчальний, без автентифікації. Не відкривайте його в Інтернет; для демонстрації використовуйте тунель AWS Systems Manager і вигадані записи.

## 1. Підписка, кошторис і дозвіл

Перевірте профіль `aws sts get-caller-identity`, виберіть регіон та перевірте Free Tier/залишок кредитів у Billing. У [AWS Pricing Calculator](https://calculator.aws/) оцініть один Linux EC2 (`t3.micro` або `t3.small`) з EBS gp3 та публічною IPv4 для вихідних з'єднань, приватний Single-AZ RDS SQL Server Express (`db.t3.micro`, якщо доступний), gp3, резервні копії, Secrets Manager, S3 для пакета та журналів і передавання даних. ALB і NAT Gateway не потрібні для цього сценарію. [Elastic Beanstalk не має окремої плати](https://aws.amazon.com/elasticbeanstalk/pricing/), але оплачується інфраструктура, зокрема [RDS](https://aws.amazon.com/rds/sqlserver/pricing/) і [публічна IPv4](https://aws.amazon.com/vpc/pricing/). Free Tier залежить від облікового запису та не гарантує нульовий рахунок. Зафіксуйте регіон, оцінку, граничний бюджет і час очищення; платні ресурси створюйте лише після окремої згоди власника.

## 2. Мережа й база

1. Додайте до виділених ресурсів теги `Project=ScooterServiceCRM` і `Purpose=ITSTEP-demo`. Запишіть їхні ідентифікатори та регіон.
2. В одній VPC створіть приватну групу підмереж RDS у щонайменше двох AZ. Створіть окремий [RDS for SQL Server Express](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/CHAP_GettingStarted.CreatingConnecting.SQLServer.html) з `Public access: No`, шифруванням сховища і захистом від видалення. Не прив'язуйте його життєвий цикл до EB. Дозвольте в SG бази TCP 1433 **виключно** від SG застосунку.
3. У EB виберіть `Single instance`, [.NET 10 на Amazon Linux 2023](https://docs.aws.amazon.com/elasticbeanstalk/latest/platforms/platforms-supported.html), ту саму VPC та підмережу з вихідним доступом до AWS API. Використовуйте власну SG без публічних вхідних правил: у `aws:autoscaling:launchconfiguration` задайте `DisableDefaultEC2SecurityGroup=true` і `SecurityGroups=<SG застосунку>` ([довідка](https://docs.aws.amazon.com/elasticbeanstalk/latest/dg/using-features.managing.ec2.aws-cli.html)). Не відкривайте 22/80/5000. Для тунелю призначте EC2 instance profile з `AmazonSSMManagedInstanceCore` і надайте операторам лише потрібні дозволи на SSM.
4. Спершу можна запустити зразок EB, щоб отримати керований SSM вузол. Через [SSM port forwarding до RDS](https://docs.aws.amazon.com/systems-manager/latest/userguide/session-manager-working-with-sessions-start.html) підключіться до endpoint бази через EC2: документ `AWS-StartPortForwardingSessionToRemoteHost`, віддалений порт 1433, локальний 11433. Не вимикайте перевірку сертифіката: для клієнта, що підключається до `127.0.0.1,11433`, можна задати [`HostNameInCertificate`](https://learn.microsoft.com/en-us/sql/connect/ado-net/encryption-and-certificate-validation) із фактичним DNS-ім'ям RDS.
5. Створіть БД `ScooterServiceCRM` адміністратором та застосуйте [database/migrations.sql](../database/migrations.sql) в цій БД обліковим записом мігратора. Web-акаунт має лише читати й змінювати записи в трьох таблицях цієї БД; не використовуйте master login або права на зміну схеми для роботи сайту.

## 3. Пакет та запуск

Встановіть довіру до чинного [кореневого CA RDS](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/UsingWithRDS.SSL.html) на клієнті міграції й EC2. Перевірте вибраний CA в RDS → **Connectivity & security**, завантажте відповідний AWS root PEM, не використовуйте проміжний сертифікат як кореневий. Скрипт додає його до системного сховища AL2023 через EB predeploy hook:

```bash
RDS_CA_CERT=/path/to/verified-root.pem ./scripts/package-eb.sh
```

Корінь ZIP містить DLL, `wwwroot`, `Procfile` (порт 5000) і hook. Див. [AWS — Procfile для .NET](https://docs.aws.amazon.com/elasticbeanstalk/latest/dg/dotnet-linux-procfile.html).

Збережіть повний рядок як plaintext **усередині AWS Secrets Manager**, не в ZIP, Git, аргументах команд чи звичайних EB properties. Нижче лише формат:

```text
Server=tcp:<RDS-DNS>,1433;Database=ScooterServiceCRM;User ID=<app-login>;Password=<secret>;Encrypt=True;TrustServerCertificate=False;
```

Прив'яжіть ARN секрету до `ConnectionStrings__Scooter` у `aws:elasticbeanstalk:application:environmentsecrets` ([довідка AWS](https://docs.aws.amazon.com/elasticbeanstalk/latest/dg/AWSHowTo.secrets.env-vars.html)). Дозвольте EC2 instance profile `secretsmanager:GetSecretValue` лише для цього ARN і `kms:Decrypt`, якщо використали власний KMS-ключ. Після ротації оновіть середовище, щоб EB перечитав значення. Завантажте ZIP через **Upload and deploy**.

Зі встановленим Session Manager plugin:

```bash
aws ssm start-session --region "$AWS_REGION" --target "$EB_INSTANCE_ID" \
  --document-name AWS-StartPortForwardingSession \
  --parameters 'portNumber=[80],localPortNumber=[8080]'
```

Відкрийте `http://127.0.0.1:8080`: через тунель відповідає віддалений EC2. Перевірте `/health/ready`, CRUD, динаміку трьох KPI та збереження запису після перезапуску. Збережіть реальний знімок браузера `Screenshots/aws-site.png` і стан середовища `Screenshots/aws-eb-health.png`. Не публікуйте дані акаунта, паролі, токени та значення секретів.

## 4. Вибіркове очищення

1. Звірте профіль, регіон, теги та точні ідентифікатори. Переконайтеся, що інші застосунки не підключені й у БД лише одноразові демонстраційні дані. Якщо є сумнів, зупиніться й уточніть у власника; за потреби узгодьте резервну копію.
2. [Завершіть саме виділене EB-середовище](https://docs.aws.amazon.com/elasticbeanstalk/latest/dg/using-features.terminating.html) та дочекайтеся `Terminated`. Не видаляйте спільну VPC, S3, IAM чи чужі правила. Інші лабораторні об'єкти, що можуть мати залишкову вартість, перевірте окремо; без дозволу не видаляйте їх.
3. Зніміть deletion protection лише для перевіреної лабораторної БД і [видаліть цей точний RDS-інстанс](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/USER_DeleteInstance.html). Відмова від final snapshot та збереження automated backups припустима лише для підтверджених одноразових даних.
4. Перевірте завершення: `aws rds wait db-instance-deleted --region "$AWS_REGION" --db-instance-identifier "$DEMO_DB_ID"`. Відфільтруйте **RDS → Databases** за цим ідентифікатором та збережіть `Screenshots/aws-rds-deleted.png`, коли запис фактично зникне. Статус `deleting` недостатній; за потреби додайте подію `DeleteDBInstance` в CloudTrail.
