using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;

public class SQLCLR
{
    // StrConvをT-SQLで使う（決定性・NULL安全性・LCID 1041=日本語 を明示）
    [SqlFunction(IsDeterministic = true, IsPrecise = true, DataAccess = DataAccessKind.None)]
    public static SqlString SQLStrConv(SqlString strArg, SqlInt32 argType)
    {
        if (strArg.IsNull || argType.IsNull)
            return SqlString.Null;

        try
        {
            VbStrConv enumStrConv = (VbStrConv)argType.Value;
            // 0x0411 (1041) = Japanese
            string converted = Strings.StrConv(strArg.Value, enumStrConv, 0x0411);
            return new SqlString(converted);
        }
        catch (Exception)
        {
            return strArg;
        }
    }

    // 正規表現マッチ
    [SqlFunction(IsDeterministic = true, IsPrecise = true, DataAccess = DataAccessKind.None)]
    public static SqlBoolean RegExIsMatch(SqlString stringToParse, SqlString regEx)
    {
        if (stringToParse.IsNull || regEx.IsNull)
            return SqlBoolean.Null;

        return new SqlBoolean(Regex.IsMatch(stringToParse.Value, regEx.Value));
    }

    // 正規表現置換
    [SqlFunction(IsDeterministic = true, IsPrecise = true, DataAccess = DataAccessKind.None)]
    public static SqlString RegExReplace(SqlString stringToParse, SqlString regEx, SqlString replacementText)
    {
        if (stringToParse.IsNull || regEx.IsNull || replacementText.IsNull)
            return SqlString.Null;

        string replaced = Regex.Replace(stringToParse.Value, regEx.Value, replacementText.Value);
        return new SqlString(replaced);
    }
}