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

    Public Class MotionEventFactory
        Implements AllBinaryEventObjectFactoryInterface
        Public f_source As Object
        Public f_id As Integer
        Public Shared f_index As Integer

        Shared Sub New()
            MotionEventFactory.f_index = 0
        End Sub
    

        Public Sub New(ByVal source As Object, ByVal id_ As Integer)
        Me.f_source = source
        Me.f_id = id_
        MotionEventFactory.f_index = TouchMotionGestureFactory.getInstance().f_LAST_MOTION.getId()
        End Sub
    

        Public Overridable Overloads Function getInstance() As AllBinaryEventObject
        Dim inputFactory_ As InputFactory = InputFactory.getInstance()
        Dim input_ As Input = inputFactory_.getInstanceById(JR.postInc(MotionEventFactory.f_index))
        If JR.same(input_, inputFactory_.f_NO_INPUT) Then
            Return New MotionGestureEvent(Me.f_source, Me.f_id, CType(TouchMotionGestureFactory.getInstance().f_NO_MOTION, MotionGestureInput))
        Else
            Return New MotionGestureEvent(Me.f_source, Me.f_id, CType(input_, MotionGestureInput))
        End If
        End Function

        Private Function jimpl_AllBinaryEventObjectFactoryInterface_getInstance_1() As AllBinaryEventObject Implements AllBinaryEventObjectFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

