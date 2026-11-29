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

    Public Class MultitouchReleaseHelper
        Inherits ReleaseHelper
    

        Public Sub New(ByVal touchButtonRecognizer As TouchButtonRecognizer)
            MyBase.New(touchButtonRecognizer)
        
        End Sub
    

        Public Overloads Overrides Sub release(ByVal touchButtonInput As TouchButtonInput, ByVal deviceId As Integer)
        Dim cancelTouchButtonInput As TouchButtonInput = CancelTouchButtonInputFactory.getInstance().getCancel(touchButtonInput)
        Dim nextTouchButtonInput As TouchButtonInput = Nothing
        Dim gameKeyEvent As GameKeyEvent = Nothing
        If True Then
        Dim index As Integer = Me.f_touchButtonRecognizer.f_currentlyPressedTouchButtonSingleton.size() - 1
        Do While index >= 0
            nextTouchButtonInput = Me.f_touchButtonRecognizer.f_currentlyPressedTouchButtonSingleton.[get](index)
            If JR.same(cancelTouchButtonInput, nextTouchButtonInput) Then
                gameKeyEvent = nextTouchButtonInput.getGameKeyEvent()
                Me.f_touchButtonRecognizer.f_upGameKeyEventHandler.fireEvent(gameKeyEvent)
                Me.f_touchButtonRecognizer.f_upGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent)
                Me.f_touchButtonRecognizer.f_currentlyPressedTouchButtonSingleton.removeAt(index)
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

