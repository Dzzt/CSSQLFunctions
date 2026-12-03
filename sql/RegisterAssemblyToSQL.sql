USE work;
GO

-- 1. 既存の関数を削除
IF OBJECT_ID('dbo.SqlStrConv', 'FS') IS NOT NULL DROP FUNCTION dbo.SqlStrConv;
IF OBJECT_ID('dbo.SqlStrConvByNumber', 'FS') IS NOT NULL DROP FUNCTION dbo.SqlStrConvByNumber;
IF OBJECT_ID('dbo.RegExIsMatch', 'FS') IS NOT NULL DROP FUNCTION dbo.RegExIsMatch;
IF OBJECT_ID('dbo.RegExReplace', 'FS') IS NOT NULL DROP FUNCTION dbo.RegExReplace;
GO

-- 2. 既存のアセンブリを削除
IF EXISTS (SELECT 1 FROM sys.assemblies WHERE name = 'CSSQLFunctions')
    DROP ASSEMBLY CSSQLFunctions;
GO

-- 3. 新しいDLLを登録
CREATE ASSEMBLY CSSQLFunctions
FROM 'Phisical absolute path to dll'
WITH PERMISSION_SET = SAFE;
GO

-- 4. 関数を作成

--StrConv(set mode by name)
CREATE FUNCTION dbo.SqlStrConv(
    @str nvarchar(max),
    @typeName nvarchar(50)
)
RETURNS nvarchar(max)
AS EXTERNAL NAME CSSQLFunctions.SQLCLR.SQLStrConv;
GO

--StrConv(set mode by number)
CREATE FUNCTION dbo.SqlStrConvByNumber(
    @str nvarchar(max),
    @type int
)
RETURNS nvarchar(max)
AS EXTERNAL NAME CSSQLFunctions.SQLCLR.SQLStrConvByNumber;
GO

--regex for match
CREATE FUNCTION dbo.RegExIsMatch(
    @StringToParse nvarchar(max),
    @RegEx nvarchar(max)
)
RETURNS bit
AS EXTERNAL NAME CSSQLFunctions.SQLCLR.RegExIsMatch;
GO

--regex for replace
CREATE FUNCTION dbo.RegExReplace(
    @StringToParse nvarchar(max),
    @RegEx nvarchar(max),
    @ReplacementText nvarchar(max)
)
RETURNS nvarchar(max)
AS EXTERNAL NAME CSSQLFunctions.SQLCLR.RegExReplace;
GO