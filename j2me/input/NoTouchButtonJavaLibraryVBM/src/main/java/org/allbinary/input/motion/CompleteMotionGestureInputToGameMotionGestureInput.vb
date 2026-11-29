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

    Public Class CompleteMotionGestureInputToGameMotionGestureInput
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As CompleteMotionGestureInputToGameMotionGestureInput

        Shared Sub New()
            CompleteMotionGestureInputToGameMotionGestureInput.f_instance = New CompleteMotionGestureInputToGameMotionGestureInput()
        End Sub

        Public Sub New()
            Me.jfields_CompleteMotionGestureInputToGameMotionGestureInput()
        End Sub

        Private Sub jfields_CompleteMotionGestureInputToGameMotionGestureInput()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CompleteMotionGestureInputToGameMotionGestureInput
        Return CompleteMotionGestureInputToGameMotionGestureInput.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        PreLogUtil.put("No Touch Button = No Compound Motion Gestures", Me, Me.f_commonStrings.f_INIT)
        End Sub
    End Class

End Namespace

