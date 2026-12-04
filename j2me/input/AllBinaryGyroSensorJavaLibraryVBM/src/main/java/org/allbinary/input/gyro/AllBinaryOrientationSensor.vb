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

    Public Class AllBinaryOrientationSensor
        Inherits AllBinarySensor
        Public f_sensorDataFloatArray As Single()
        Public f_listener As CompleteMotionGestureInputEventListenerInterface
        Public Shared f_NULL_ALLBINARY_ORIENTATION_SENSOR As AllBinaryOrientationSensor

        Shared Sub New()
            AllBinaryOrientationSensor.f_NULL_ALLBINARY_ORIENTATION_SENSOR = New AllBinaryOrientationSensor()
        End Sub

        Private Sub jfields_AllBinaryOrientationSensor()
            Me.f_sensorDataFloatArray = PrimitiveFloatUtil.getArrayInstance()
            Me.f_listener = NoCompleteMotionGestureInputEventListener.getInstance()
        End Sub
    

        Public Overridable Overloads Sub setCompleteMotionGestureInputEventListener(ByVal completeMotionGestureInputEventListenerInterface_ As CompleteMotionGestureInputEventListenerInterface)
        Me.f_listener = completeMotionGestureInputEventListenerInterface_
        End Sub
    

        Public Sub New()
            Me.jfields_AllBinaryOrientationSensor()
        End Sub
    

        Public Overridable Overloads Function getOrientation() As Orientation
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    End Class

End Namespace

