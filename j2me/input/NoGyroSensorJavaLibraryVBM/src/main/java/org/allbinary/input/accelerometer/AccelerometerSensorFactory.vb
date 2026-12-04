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

    Public Class AccelerometerSensorFactory
        Public Shared f_allBinaryAccelerometerSensor As AllBinaryOrientationSensor

        Shared Sub New()
            AccelerometerSensorFactory.f_allBinaryAccelerometerSensor = AllBinaryOrientationSensor.f_NULL_ALLBINARY_ORIENTATION_SENSOR
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init()
        Dim features_ As Features = Features.getInstance()
        Dim sensorFeatureFactory_ As SensorFeatureFactory = SensorFeatureFactory.getInstance()
        If features_.isFeature(sensorFeatureFactory_.f_ORIENTATION_SENSORS) Then
            Throw JR.toThrow(New JException("No Orientation Sensors"))
        ElseIf features_.isFeature(sensorFeatureFactory_.f_SIMULATED_ORIENTATION_SENSORS) Then
            Throw JR.toThrow(New JException("No Simulation Sensors"))
        ElseIf features_.isFeature(sensorFeatureFactory_.f_NO_ORIENTATION) Then
            AccelerometerSensorFactory.f_allBinaryAccelerometerSensor = New NoAccelerometerSensor()
        Else
            Throw JR.toThrow(New JException("Not Such SensorFeature"))
        End If
        End Sub
    

        Public Shared Overloads Function getInstance() As AllBinaryOrientationSensor
        Return AccelerometerSensorFactory.f_allBinaryAccelerometerSensor
        End Function
    End Class

End Namespace

