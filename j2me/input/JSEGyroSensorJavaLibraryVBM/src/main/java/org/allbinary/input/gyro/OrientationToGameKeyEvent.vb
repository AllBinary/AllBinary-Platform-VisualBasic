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

    Public Class OrientationToGameKeyEvent
        Public f_allBinaryGyroSensor As AllBinaryOrientationSensor
        Public f_MIN As Integer

        Private Sub jfields_OrientationToGameKeyEvent()
            Me.f_MIN = 15
        End Sub
    

        Public Sub New()
            Me.jfields_OrientationToGameKeyEvent()
        If Features.getInstance().isFeature(SensorFeatureFactory.getInstance().f_NO_ORIENTATION) Then
            Me.f_allBinaryGyroSensor = New NoGyroSensor()
        Else
            Throw JR.toThrow(New JException("Not Such Feature"))
        End If
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGyroSensor(ByVal allBinaryGyroSensor As AllBinaryOrientationSensor)
        Me.f_allBinaryGyroSensor = allBinaryGyroSensor
        End Sub
    

        Public Overridable Overloads Function getAllBinaryGyroSensor() As AllBinaryOrientationSensor
        Return Me.f_allBinaryGyroSensor
        End Function
    

        Public Overridable Overloads Sub process()
        End Sub
    

        Public Overloads Sub updateGameKeyEvents(ByVal orientation_ As Orientation, ByVal yaw As Integer, ByVal pitch As Integer, ByVal roll As Integer)
        End Sub
    End Class

End Namespace

