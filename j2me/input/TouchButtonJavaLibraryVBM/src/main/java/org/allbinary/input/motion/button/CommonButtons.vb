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

    Public Class CommonButtons
        Public f_STANDARD_BUTTON_SIZE As Integer
        Public f_NORMAL_BUTTON As Rectangle
        Public f_LARGE_BUTTON As Rectangle
        Public Shared f_instance As CommonButtons

        Shared Sub New()
            CommonButtons.f_instance = New CommonButtons()
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonButtons
        Return CommonButtons.f_instance
        End Function
    

        Public Sub New()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim commonButtonSize As Integer = 128
        Do While commonButtonSize > 64
            Dim totalColumns As Integer = displayInfo.getLastWidth() \ commonButtonSize
            Dim totalRows As Integer = displayInfo.getLastHeight() \ commonButtonSize
            Dim max As Integer = totalColumns
            If totalRows > max Then
                max = totalRows
            End If
            If max > 9 Then
                GoTo jbreak1
            End If
            commonButtonSize = commonButtonSize >> 1
        jcontinue1:
        Loop
        jbreak1:
        Me.f_STANDARD_BUTTON_SIZE = commonButtonSize
        Me.f_NORMAL_BUTTON = New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, Me.f_STANDARD_BUTTON_SIZE, Me.f_STANDARD_BUTTON_SIZE)
        Me.f_LARGE_BUTTON = New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, Me.f_STANDARD_BUTTON_SIZE << 1, Me.f_STANDARD_BUTTON_SIZE << 1)
        End Sub
    End Class

End Namespace

