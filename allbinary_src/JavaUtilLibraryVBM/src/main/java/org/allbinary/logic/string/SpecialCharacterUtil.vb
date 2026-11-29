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
        Dim commonSeps As CommonSeps = CommonSeps.getInstance()
        Dim commonPhoneStrings As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put("!", stringUtil.f_EMPTY_STRING)
        hashMap.put("@", stringUtil.f_EMPTY_STRING)
        hashMap.put(commonPhoneStrings.f_POUND, stringUtil.f_EMPTY_STRING)
        hashMap.put("$", stringUtil.f_EMPTY_STRING)
        hashMap.put("%", stringUtil.f_EMPTY_STRING)
        hashMap.put("^", stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_AMPERSAND, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonPhoneStrings.f_STAR, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_PARENTHESIS_OPEN, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_PARENTHESIS_CLOSE, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_DASH, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_UNDERSCORE, stringUtil.f_EMPTY_STRING)
        hashMap.put(MathData.getInstance().f_PLUS, stringUtil.f_EMPTY_STRING)
        hashMap.put(commonSeps.f_EQUALS, stringUtil.f_EMPTY_STRING)
        hashMap.put(("" & "\" & ""), stringUtil.f_EMPTY_STRING)
        hashMap.put("|", stringUtil.f_EMPTY_STRING)
        hashMap.put(AbPathData.getInstance().f_EXTENSION_SEP, stringUtil.f_EMPTY_STRING)
        hashMap.put(",", stringUtil.f_EMPTY_STRING)
        hashMap.put("<", stringUtil.f_EMPTY_STRING)
        hashMap.put(">", stringUtil.f_EMPTY_STRING)
        hashMap.put("?", stringUtil.f_EMPTY_STRING)
        hashMap.put(AbPathData.getInstance().f_SEPARATOR, stringUtil.f_EMPTY_STRING)
        hashMap.put("~", stringUtil.f_EMPTY_STRING)
        hashMap.put("`", stringUtil.f_EMPTY_STRING)
        Return hashMap
        End Function
    End Class

End Namespace

