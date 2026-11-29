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

    Public Class AllBinarySensor
        Implements AllBinarySensorListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_NULL_ALLBINARY_SENSOR As AllBinarySensor
        Public Shared f_max As Integer

        Shared Sub New()
            AllBinarySensor.f_NULL_ALLBINARY_SENSOR = New AllBinarySensor()
            AllBinarySensor.f_max = 100
        End Sub

        Private Sub jfields_AllBinarySensor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_AllBinarySensor()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Sub update()
        End Sub
    

        Public Shared Overloads Sub setMax(ByVal max As Integer)
        AllBinarySensor.f_max = max
        End Sub
    

        Public Shared Overloads Function getMax() As Integer
        Return AllBinarySensor.f_max
        End Function
    

        Public Overridable Overloads Function getId() As Integer
        Return AllBinarySensor.getMax()
        End Function
    

        Public Overridable Overloads Sub shutdown()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "shutdown")
        End Sub
    

        Public Overridable Overloads Sub onSensorChange()
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub

        Private Sub jimpl_AllBinarySensorListener_onSensorChange_1() Implements AllBinarySensorListener.onSensorChange
            Me.onSensorChange()
        End Sub
    End Class

End Namespace

