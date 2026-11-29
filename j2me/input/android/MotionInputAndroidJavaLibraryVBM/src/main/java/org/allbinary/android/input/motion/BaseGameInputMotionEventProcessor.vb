' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2009 AllBinary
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

    Public Class BaseGameInputMotionEventProcessor
        Inherits MotionEventProcessor
        Public f_commonStrings As CommonStrings
        Public f_gameMotionGestureListener As GameMotionGestureListener

        Private Sub jfields_BaseGameInputMotionEventProcessor()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BaseGameInputMotionEventProcessor()
        Me.f_gameMotionGestureListener = New GameMotionGestureListener(MotionGestureReceiveInterfaceFactory.getInstance())
        Me.addListener()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal motionEvent As MotionEvent)
        End Sub
    

        Public Overridable Overloads Sub addListener()
        Dim motionGesturesHandler As BasicMotionGesturesHandler = BasicMotionGesturesHandler.getInstance()
        motionGesturesHandler.addListenerInterface(Me.f_gameMotionGestureListener)
        End Sub
    End Class

End Namespace

