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

    Public Class SingleSensorGameUpdateProcessor
        Inherits SensorGameUpdateProcessor
        Public f_accelerometerSensorUpdateProcessor As Processor
        Public f_gyroSensorUpdateProcessor As Processor

        Public Sub New()
            Me.jfields_SingleSensorGameUpdateProcessor()
        End Sub

        Private Sub jfields_SingleSensorGameUpdateProcessor()
            Me.f_accelerometerSensorUpdateProcessor = New AccelerometerSensorUpdateProcessor()
            Me.f_gyroSensorUpdateProcessor = New GyroSensorUpdateProcessor()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal anyType As Object)
        Me.setNoSensors()
        End Sub
    

        Public Overloads Overrides Sub sendNotifications(ByVal anyType As Object)
        End Sub
    End Class

End Namespace

