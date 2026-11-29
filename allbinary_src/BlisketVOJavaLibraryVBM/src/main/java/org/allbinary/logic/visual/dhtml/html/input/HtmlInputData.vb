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

    Public Class HtmlInputData
        Public f_TEXT As String
        Public f_RADIO As String
        Public f_CHECKBOX As String
        Public f_HIDDEN As String
        Public f_IMAGE As String
        Public f_PASSWORD As String
        Public f_RESET As String
        Public f_SUBMIT As String
        Public f_TYPES As String()
        Public Shared f_instance As HtmlInputData

        Shared Sub New()
            HtmlInputData.f_instance = New HtmlInputData()
        End Sub

        Public Sub New()
            Me.jfields_HtmlInputData()
        End Sub

        Private Sub jfields_HtmlInputData()
            Me.f_TEXT = "text"
            Me.f_RADIO = "radio"
            Me.f_CHECKBOX = "checkbox"
            Me.f_HIDDEN = "hidden"
            Me.f_IMAGE = "image"
            Me.f_PASSWORD = "password"
            Me.f_RESET = "reset"
            Me.f_SUBMIT = "submit"
            Me.f_TYPES = New String() {Me.f_TEXT, Me.f_RADIO, Me.f_CHECKBOX, Me.f_HIDDEN, Me.f_IMAGE, Me.f_PASSWORD, Me.f_RADIO, Me.f_RESET, Me.f_SUBMIT}
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlInputData
        Return HtmlInputData.f_instance
        End Function
    End Class

End Namespace

