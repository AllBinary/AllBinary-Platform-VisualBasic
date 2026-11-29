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

    Public Class CommonPhoneStrings
        Public f_UP As String
        Public f_DOWN As String
        Public f_LEFT As String
        Public f_RIGHT As String
        Public f_ZERO As String
        Public f_ONE As String
        Public f_TWO As String
        Public f_THREE As String
        Public f_FOUR As String
        Public f_FIVE As String
        Public f_SIX As String
        Public f_SEVEN As String
        Public f_EIGHT As String
        Public f_NINE As String
        Public f_POUND As String
        Public f_STAR As String
        Public f_FIRE As String
        Public Shared f_instance As CommonPhoneStrings

        Shared Sub New()
            CommonPhoneStrings.f_instance = New CommonPhoneStrings()
        End Sub

        Public Sub New()
            Me.jfields_CommonPhoneStrings()
        End Sub

        Private Sub jfields_CommonPhoneStrings()
            Me.f_UP = "UP"
            Me.f_DOWN = "DOWN"
            Me.f_LEFT = "LEFT"
            Me.f_RIGHT = "RIGHT"
            Me.f_ZERO = "0"
            Me.f_ONE = "1"
            Me.f_TWO = "2"
            Me.f_THREE = "3"
            Me.f_FOUR = "4"
            Me.f_FIVE = "5"
            Me.f_SIX = "6"
            Me.f_SEVEN = "7"
            Me.f_EIGHT = "8"
            Me.f_NINE = "9"
            Me.f_POUND = "#"
            Me.f_STAR = "*"
            Me.f_FIRE = "FIRE"
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonPhoneStrings
        Return CommonPhoneStrings.f_instance
        End Function
    End Class

End Namespace

