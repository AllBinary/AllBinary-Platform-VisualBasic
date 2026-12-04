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

    Public Class AccelerometerSensorUpdateProcessor
        Inherits Processor

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process()
        Dim sensorFeatureFactory_ As SensorFeatureFactory = SensorFeatureFactory.getInstance()
        If Features.getInstance().isFeature(sensorFeatureFactory_.f_ORIENTATION_SENSORS) Then
            AccelerometerSensorFactory.getInstance().setCompleteMotionGestureInputEventListener(New SingleKeyPressGameKeyFromMotionGestureEventListener())
        ElseIf Features.getInstance().isFeature(sensorFeatureFactory_.f_SIMULATED_ORIENTATION_SENSORS) Then
            AccelerometerSensorFactory.getInstance().setCompleteMotionGestureInputEventListener(New SingleKeyPressGameKeyFromMotionGestureEventListener())
        ElseIf Features.getInstance().isFeature(sensorFeatureFactory_.f_NO_ORIENTATION) Then
            AccelerometerSensorFactory.getInstance().setCompleteMotionGestureInputEventListener(NoCompleteMotionGestureInputEventListener.getInstance())
        Else
            Throw JR.toThrow(New JException("Sensor Feature Not Set"))
        End If
        End Sub
    End Class

End Namespace

