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

    Public Class CamelCaseUtil
        Public f_commonSeps As CommonSeps
        Public Shared f_instance As CamelCaseUtil

        Shared Sub New()
            CamelCaseUtil.f_instance = New CamelCaseUtil()
        End Sub

        Public Sub New()
            Me.jfields_CamelCaseUtil()
        End Sub

        Private Sub jfields_CamelCaseUtil()
            Me.f_commonSeps = CommonSeps.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CamelCaseUtil
        Return CamelCaseUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getAsCamelCase(ByVal string_ As String, ByVal stringBuilder As StringMaker) As String
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        stringBuilder.delete(0, stringBuilder.length())
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim tokenizer_ As Tokenizer = New Tokenizer(Me.f_commonSeps.f_UNDERSCORE)
        tokenizer_.getTokensFromString(string_, list)
        Dim size As Integer = list.size()
        Dim word As String = Nothing
        If True Then
        Dim i As Integer = 0
        Do While i < size
            word = CType(list.[get](i), String)
            word = If(stringValidationUtil_.isEmpty(word), word, JR.toString(New StringMaker().appendchar(JCharacter.toUpperCase(JString.charAt(word, 0))).append(JString.toLowerCase(JString.substring(word, 1)))))
            stringBuilder.append(word)
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuilder)
        End Function
    End Class

End Namespace

