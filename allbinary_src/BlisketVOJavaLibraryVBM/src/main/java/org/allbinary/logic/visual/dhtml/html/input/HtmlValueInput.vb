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

    Public Class HtmlValueInput
        Inherits HtmlInput
        Public f_value_u0 As String
        Public f_VALUE_u5 As String

        Private Sub jfields_HtmlValueInput()
            Me.f_VALUE_u5 = "VALUE"
        End Sub
    

        Public Sub New(ByVal before As String, ByVal type As String, ByVal name As String, ByVal value As String, ByVal after As String)
            MyBase.New(before, type, name, after)
            Me.jfields_HtmlValueInput()
        
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_value_u0 = stringUtil_.f_EMPTY_STRING
        Me.addAttribute(Me.f_VALUE_u5, value)
        End Sub
    End Class

End Namespace

