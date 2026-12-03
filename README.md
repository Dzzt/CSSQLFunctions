# CSSQLFunctions

SQL Server の T-SQL から **全角・半角変換（Visual Basic の `StrConv` 相当）** および **正規表現による検索・置換** を呼び出すための SQLCLR ライブラリです。

T-SQL 標準機能だけでは扱いづらい「濁点・半濁点の結合を含むカタカナの全角・半角変換」や「柔軟な正規表現パターンマッチ・置換」を、軽量・高速なインプロセス関数として利用できます。

---

## 機能一覧（提供される T-SQL 関数）

| 関数名 | 引数 | 戻り値 | 概要 |
| :--- | :--- | :--- | :--- |
| **`dbo.SqlStrConv`** | `@str nvarchar(max)`<br>`@typeName nvarchar(50)` | `nvarchar(max)` | 変換モードを**文字列**（`vbWide` など）で指定して文字列変換を実行 |
| **`dbo.SqlStrConvByNumber`** | `@str nvarchar(max)`<br>`@type int` | `nvarchar(max)` | 変換モードを**数値**（`4` など）で指定して文字列変換を実行[cite: 15, 17] |
| **`dbo.RegExIsMatch`** | `@StringToParse nvarchar(max)`<br>`@RegEx nvarchar(max)` | `bit` | 正規表現パターンに一致するかどうかを判定（一致：`1` / 不一致：`0`）[cite: 15, 17] |
| **`dbo.RegExReplace`** | `@StringToParse nvarchar(max)`<br>`@RegEx nvarchar(max)`<br>`@ReplacementText nvarchar(max)` | `nvarchar(max)` | 正規表現パターンに一致した部分を置換文字列へ置換[cite: 15, 17] |

* すべての関数は `IsDeterministic = true` / `IsPrecise = true` で定義されており、`NULL` が渡された場合は安全に `NULL` を返します[cite: 15]。
* `SqlStrConv` / `SqlStrConvByNumber` のロケール（LCID）は日本語（`0x0411` / `1041`）に固定されています[cite: 15]。

---

## 動作要件

* **データベース:** Microsoft SQL Server（SQL Server 2017 / 2019 以降推奨）
* **ターゲットフレームワーク:** .NET Framework 4.8（`net48`） ※SQLCLR の仕様上、.NET Core / .NET 5+ ではなく .NET Framework 4.8 を使用します
* **ビルド環境:** .NET SDK（VSCode + C# Dev Kit または `dotnet` CLI）

---

## ビルドと SQL Server への登録手順

### 1. DLL のビルド  

プロジェクトのルート（または `.csproj` のあるディレクトリ）で以下を実行し、Release ビルドの DLL を生成します[cite: 16]。

```bash
dotnet build -c Release
dotnet build -c Release
```

ビルドが成功すると、`bin\Release\net48\CSSQLFunctions.dll` が生成されます。生成された DLL を SQL Server インスタンスからアクセス可能な任意のフォルダ（例：`C:\SQLCLR\CSSQLFunctions.dll` 等）へ配置してください。

---

### 2. SQL Server 側の事前設定（初回のみ）

対象インスタンスで CLR 統合が有効になっていない場合は、あらかじめ有効化します。

```sql
EXEC sp_configure 'clr enabled', 1;
RECONFIGURE;
```

> **補足（セキュリティ設定について）：**
> SQL Server 2017 以降では既定で `clr strict security` が有効になっています。本プロジェクトのアセンブリは `PERMISSION_SET = SAFE` で登録しますが、環境のセキュリティポリシーに応じて以下のいずれかで許可を与えてください。
> 
> 
> * **推奨（署名ベース）：** DLL に厳密名（`.snk`）または証明書で署名し、`master` データベースに非対称キー／証明書と `UNSAFE ASSEMBLY` 権限を持つログインを作成する。
> * **検証・開発環境向け：** 対象データベースに対して `ALTER DATABASE [対象DB名] SET TRUSTWORTHY ON;` を実行する。
> 
> 

---

### 3. `RegisterAssemblyToSQL.sql` の編集と実行

添付の `RegisterAssemblyToSQL.sql` を開き、以下の2箇所を環境に合わせて書き換えてから SSMS 等で実行します。

1. **登録先データベース名**（1行目）
```sql
USE work; -- 登録したいデータベース名に変更
```


2. **DLL の物理絶対パス**（17行目付近の `'Physical absolute path to dll'`）


```sql
CREATE ASSEMBLY CSSQLFunctions
FROM '' -- 配置した DLL の実際のフルパスを指定

WITH PERMISSION_SET = SAFE;
```


※SQL Server サービスアカウントが読み取り権限を持つローカルパス（または UNC パス）を指定してください。

---

## 使用例

### 全角・半角・かな変換（`dbo.SqlStrConv`）

第2引数には `VbStrConv` 列挙型の名前を指定します（`vb` プレフィックスの有無や大文字・小文字は区別されません）。カンマ区切りで複数条件を同時に指定することも可能です。

```sql
-- 半角カナ・全角英数を「全角」に統一
SELECT dbo.SqlStrConv(N'ｱｲｳｴｵ123ＡＢＣ', N'vbWide');
-- 結果: アイウエオ１２３ＡＢＣ

-- 全角英数・カタカナを「半角」に変換（"vb" 省略も可）
SELECT dbo.SqlStrConv(N'アイウエオ１２３ＡＢＣ', N'narrow');
-- 結果: ｱｲｳｴｵ123ABC

-- 複合指定：半角カタカナを「全角」かつ「ひらがな」に変換（濁点も自動結合）
SELECT dbo.SqlStrConv(N'ｱｲｳｴｵｶﾞｷﾞｸﾞｹﾞｺﾞ', N'vbWide, vbHiragana');
-- 結果: あいうえおがぎぐげご
```

#### 主な `@typeName` 指定値一覧

| 文字列指定（`@typeName`） | 数値指定（`@type`） | 変換内容 |
| --- | --- | --- |
| `vbUpperCase` / `UpperCase` | `1` | 小文字を大文字に変換 |
| `vbLowerCase` / `LowerCase` | `2` | 大文字を小文字に変換 |
| `vbProperCase` / `ProperCase` | `3` | 各単語の先頭文字を大文字に変換 |
| `vbWide` / `Wide` | `4` | 半角文字（1バイト）を全角文字（2バイト）に変換 |
| `vbNarrow` / `Narrow` | `8` | 全角文字（2バイト）を半角文字（1バイト）に変換 |
| `vbKatakana` / `Katakana` | `16` | ひらがなをカタカナに変換 |
| `vbHiragana` / `Hiragana` | `32` | カタカナをひらがなに変換 |
---

### 数値指定での変換（`dbo.SqlStrConvByNumber`）

既存のバッチや定数テーブル等で数値を直接渡したい場合は `SqlStrConvByNumber` を使用します。

```sql
-- 8 = vbNarrow（半角化）
SELECT dbo.SqlStrConvByNumber(N'ＡＢＣ１２３', 8);
-- 結果: ABC123
```

---

### 正規表現による検索・置換（`dbo.RegExIsMatch` / `dbo.RegExReplace`）

.NET の `System.Text.RegularExpressions.Regex` の構文がそのまま利用できます。

```sql
-- 郵便番号形式（3桁-4桁）に一致するか判定
SELECT dbo.RegExIsMatch(N'183-0000', N'^\d{3}-\d{4}$');
-- 結果: 1

-- 文字列中の連続する数字をマスク置換
SELECT dbo.RegExReplace(N'注文番号: ORD-20261203-99', N'\d+', N'***');
-- 結果: 注文番号: ORD-***-***
```

---

## DLL を更新（差し替え）する場合

* **内部ロジックのみ修正した場合（関数の引数・戻り値の型に変更がない場合）：**
新しい DLL を配置したうえで、以下のコマンドのみでオンライン更新が可能です（SQL Server サービスの停止は不要）。
```sql
USE work;
ALTER ASSEMBLY CSSQLFunctions FROM 'C:\SQLCLR\CSSQLFunctions.dll';
```


* **関数の追加・削除や、引数・戻り値の型を変更した場合：**
`RegisterAssemblyToSQL.sql` をそのまま再実行し、関数とアセンブリを再作成してください。
