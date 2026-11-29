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

    Public Class CanvasUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getKeyName(ByVal key As Integer) As String
        Dim commonPhoneStrings As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        If key = Canvas.f_UP Then
            Return commonPhoneStrings.f_UP
        ElseIf key = Canvas.f_DOWN Then
            Return commonPhoneStrings.f_DOWN
        ElseIf key = Canvas.f_RIGHT Then
            Return commonPhoneStrings.f_RIGHT
        ElseIf key = Canvas.f_LEFT Then
            Return commonPhoneStrings.f_LEFT
        ElseIf key = Canvas.f_FIRE Then
            Return commonPhoneStrings.f_FIRE
        End If
        Return "UNKNOWN KEY"
        End Function
    End Class

End Namespace

