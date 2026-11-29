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

    Public Class AllBinarySensorManager
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_ORIENTATION_SENSOR_INPUT As String
        Public f_ORIENTATION_TYPE As String
        Public f_list As BasicArrayList
        Public Shared f_instance As Object

        Shared Sub New()
            AllBinarySensorManager.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_AllBinarySensorManager()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ORIENTATION_SENSOR_INPUT = "Orientation Sensor Input"
            Me.f_ORIENTATION_TYPE = "Orientation Type"
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As AllBinarySensorManager
        If JR.same(AllBinarySensorManager.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            AllBinarySensorManager.f_instance = New AllBinarySensorManager()
        End If
        Return CType(AllBinarySensorManager.f_instance, AllBinarySensorManager)
        End Function
    

        Public Sub New()
            Me.jfields_AllBinarySensorManager()
        Try
            GyroSensorFactory.init()
            AccelerometerSensorFactory.init()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function getSensorNamesList() As BasicArrayList
        Return Me.f_list
        End Function
    

        Public Overridable Overloads Sub shutdown()
        End Sub
    End Class

End Namespace

