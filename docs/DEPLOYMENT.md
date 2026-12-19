# Deploying FixWise to MonsterASP.NET (free plan)

The API also serves the React website, so there is one site and one address. You build one ZIP file on your computer and upload it in the browser.

**Keep secrets out of files and chats.** The database password and JWT key are typed only into the MonsterASP control panel.

## 1. Create the site and the database

In the [MonsterASP.NET](https://www.monsterasp.net/) control panel:

1. Create a **free** website. Note its address, which ends in `.runasp.net` or `.tryasp.net`.
2. Go to **Databases → Add database → Select FREE database**. Choose **SQL Server 2025** and the EU datacenter.

## 2. Create the tables

1. Open the database and choose **Import**.
2. Click **Upload SQL file** and choose [`db/schema.sql`](../db/schema.sql) from this project.
3. Click **Import SQL file**, then **Start import**. The log should show no errors.

## 3. Add the settings

Open the website, then **Scripting → Environment variables**, and add these:

| Name | Value |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__BankDb` | The **local** connection string, from the database's **Users → Connection string** |
| `Jwt__Key` | A long random value (see below) |
| `Seed__DemoData` | `true` to create the demo logins |
| `Https__Redirect` | `false` until the site has HTTPS |

Create the random value in your terminal and paste it only into the panel:

```bash
openssl rand -base64 48
```

Optional: `Demo__AllowClockAdvance` = `true` lets an admin move the bank date. Any visitor with the demo admin login could then move it too, so it is safer to leave it out.

## 4. Build and upload

1. Build the package:

   ```bash
   ./scripts/publish-monsterasp.sh
   ```

2. Open the website's **Files** page, click **Upload file** and choose `publish/savings-portal.zip`.
3. Click **Unzip** and select `/wwwroot` as the target folder. Tick both **Overwrite existing files** and **Restart application pool**.
4. Delete the ZIP file from the server.

To update the site later, repeat this step. If the database structure changed, import `db/schema.sql` again first; it skips what is already there.

## 5. Check it

1. Open the site. The first visit can take a little longer.
2. Sign in with a demo login from the [README](../README.md#demo-logins).
3. If you see "HTTP Error 500", check the names and values in step 3, then click **Restart application**.

## Limits to know about

- **HTTPS:** MonsterASP's pricing page lists HTTPS as not included in the free plan, but its help says you can ask support to turn it on. Until then, traffic is not encrypted, so use only the demo logins. Once HTTPS works, delete `Https__Redirect`.
- **Public demo logins:** the demo passwords are in this repository, so anyone can sign in and change the demo data.
- **Sleep:** a free site stops after 3 hours without visitors. The interest job catches up when the next visitor wakes it.
- **Runtime:** if the host cannot run .NET 11, include the runtime in the package: `./scripts/publish-monsterasp.sh -r win-x64 --self-contained`.
