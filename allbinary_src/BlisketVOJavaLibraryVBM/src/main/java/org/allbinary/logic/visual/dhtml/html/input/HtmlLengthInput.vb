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

    Public Class HtmlLengthInput
        Inherits HtmlValueInput
        Public f_MAXLENGTH As String
        Public f_SIZE_u4 As String
        Public f_length As String
        Public f_size_u0 As String

        Private Sub jfields_HtmlLengthInput()
            Me.f_MAXLENGTH = "MAXLENGTH"
            Me.f_SIZE_u4 = "SIZE"
        End Sub
    

        Public Sub New(ByVal before As String, ByVal type As String, ByVal name As String, ByVal value As String, ByVal after As String)
            MyBase.New(before, type, name, value, after)
            Me.jfields_HtmlLengthInput()
        
        End Sub
    

        Public Overridable Overloads Sub setMaxLength(ByVal length As Object)
        Me.Length = JString.newString(JR.toString(length))
        Me.addAttribute(Me.f_MAXLENGTH, Me.Length)
        End Sub
    

        Public Overridable Overloads Sub setSize(ByVal size_ As Object)
        Me.f_size_u0 = JString.newString(JR.toString(size_))
        Me.addAttribute(Me.f_MAXLENGTH, Me.f_size_u0)
        End Sub
    End Class

End Namespace

