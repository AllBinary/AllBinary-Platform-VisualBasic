' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class SpecialCharacterUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getHashMap() As HashMap
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put("!", stringUtil_.f_EMPTY_STRING)
        hashMap.put("@", stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonPhoneStrings_.f_POUND, stringUtil_.f_EMPTY_STRING)
        hashMap.put("$", stringUtil_.f_EMPTY_STRING)
        hashMap.put("%", stringUtil_.f_EMPTY_STRING)
        hashMap.put("^", stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_AMPERSAND, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonPhoneStrings_.f_STAR, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_PARENTHESIS_OPEN, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_PARENTHESIS_CLOSE, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_DASH, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_UNDERSCORE, stringUtil_.f_EMPTY_STRING)
        hashMap.put(MathData.getInstance().f_PLUS, stringUtil_.f_EMPTY_STRING)
        hashMap.put(commonSeps_.f_EQUALS, stringUtil_.f_EMPTY_STRING)
        hashMap.put(("" & "\" & ""), stringUtil_.f_EMPTY_STRING)
        hashMap.put("|", stringUtil_.f_EMPTY_STRING)
        hashMap.put(AbPathData.getInstance().f_EXTENSION_SEP, stringUtil_.f_EMPTY_STRING)
        hashMap.put(",", stringUtil_.f_EMPTY_STRING)
        hashMap.put("<", stringUtil_.f_EMPTY_STRING)
        hashMap.put(">", stringUtil_.f_EMPTY_STRING)
        hashMap.put("?", stringUtil_.f_EMPTY_STRING)
        hashMap.put(AbPathData.getInstance().f_SEPARATOR, stringUtil_.f_EMPTY_STRING)
        hashMap.put("~", stringUtil_.f_EMPTY_STRING)
        hashMap.put("`", stringUtil_.f_EMPTY_STRING)
        Return hashMap
        End Function
    End Class

End Namespace

