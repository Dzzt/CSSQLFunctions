using System;
using System.Text.RegularExpressions;
using System.Data.SqlTypes;
using Microsoft.SqlServer.Server;
using Microsoft.VisualBasic;


public class SQLCLR
{
    //StrConvをT-SQLで使う
    [SqlFunction]
    public static SqlString SQLStrConv(SqlString strArg,int argType)
    {
        SqlString strConverted=string.Empty;

        try
        {
            VbStrConv enumStrConv = (VbStrConv)argType;
            strConverted = Strings.StrConv(strArg.ToString(), enumStrConv, 0x411);
        }
        catch (Exception)
        {
            return strArg;
        }


        return strConverted;
    }

    //------------------------------------
    //正規表現置換関数
    //input:検査したい文字列
    //pattern :正規表現パターン
    //replacement:置換後文字列
    //------------------------------------
    [SqlFunction(IsDeterministic = true, IsPrecise = true, DataAccess = DataAccessKind.None)]
    public static bool RegExIsMatch(string StringToParse, string RegEx)
    {
        return Regex.IsMatch(StringToParse, RegEx);
    }

    [SqlFunction(IsDeterministic = true, IsPrecise = true, DataAccess = DataAccessKind.None)]
    public static string RegExReplace(string StringToParse, string RegEx, string ReplacementText)
    {
        return Regex.Replace(StringToParse, RegEx, ReplacementText);
    }
}