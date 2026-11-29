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

    Public Class SensorGameUpdateProcessor
        Public f_inputSensor As AllBinarySensor

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setInputSensor(ByVal inputSensor As AllBinarySensor)
        Me.f_inputSensor = inputSensor
        End Sub
    

        Public Overridable Overloads Function getInputSensor() As AllBinarySensor
        Return Me.f_inputSensor
        End Function
    

        Public Overridable Overloads Sub process(ByVal anyType As Object)
        End Sub
    

        Public Overridable Overloads Sub sendNotifications(ByVal anyType As Object)
        End Sub
    

        Public Overridable Overloads Function isAnySensor() As Boolean
        If JR.same(Me.f_inputSensor, NoAllBinarySensor.getInstance()) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Sub setNoSensors()
        GyroSensorFactory.getInstance().setCompleteMotionGestureInputEventListener(NoCompleteMotionGestureInputEventListener.getInstance())
        AccelerometerSensorFactory.getInstance().setCompleteMotionGestureInputEventListener(NoCompleteMotionGestureInputEventListener.getInstance())
        Me.setInputSensor(NoAllBinarySensor.getInstance())
        End Sub
    End Class

End Namespace

