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

    Public Class OnlyTouchButtonRecognizer
        Inherits MotionRecognizer
        Public f_touchButtonRecognizer As TouchButtonRecognizer
        Public f_touchButtonProcessing As Boolean

        Private Sub jfields_OnlyTouchButtonRecognizer()
            Me.f_touchButtonProcessing = False
        End Sub
    

        Public Sub New()
            Me.jfields_OnlyTouchButtonRecognizer()
        Me.f_touchButtonRecognizer = New TouchButtonRecognizer()
        End Sub
    

        Public Overloads Overrides Sub processStartMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonRecognizer.pressTouchButtonInput(x, y, deviceId) Then
            Me.f_touchButtonProcessing = True
        End If
        End Sub
    

        Public Overloads Overrides Sub processEndMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonProcessing Then
            Me.f_touchButtonProcessing = False
        End If
        If Me.f_touchButtonRecognizer.releaseTouchButtonInput(x, y, deviceId) Then
            Return
        End If
        End Sub
    

        Public Overloads Overrides Sub processDraggedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonProcessing Then
            Me.f_touchButtonRecognizer.pressTouchButtonInput(x, y, deviceId)
        End If
        End Sub
    End Class

End Namespace

