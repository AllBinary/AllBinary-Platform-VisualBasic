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

    Public Class DiagonalUpRightTouchInputToGameKeyEventAction
        Inherits GameKeyCompleteMotionGestureInputEvent
        Public Shared f_instance As Object

        Shared Sub New()
            DiagonalUpRightTouchInputToGameKeyEventAction.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyCompleteMotionGestureInputEvent
        If JR.same(DiagonalUpRightTouchInputToGameKeyEventAction.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            DiagonalUpRightTouchInputToGameKeyEventAction.f_instance = New DiagonalUpRightTouchInputToGameKeyEventAction()
        End If
        Return CType(DiagonalUpRightTouchInputToGameKeyEventAction.f_instance, GameKeyCompleteMotionGestureInputEvent)
        End Function
    

        Public Sub New()
            MyBase.New("Diagonal Up Right Action", TouchMotionGestureFactory.getInstance().f_DIAGONAL_UP_RIGHT, PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping())
        
        End Sub
    End Class

End Namespace

