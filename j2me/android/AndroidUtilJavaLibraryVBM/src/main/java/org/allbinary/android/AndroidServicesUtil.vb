' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2019 AllBinary 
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

    Public Class AndroidServicesUtil
        Public f_logUtil As LogUtil
        Public f_resourceUtil As ResourceUtil
        Public f_SERVICE_LIMIT_MAX As Integer
        Public f_IS_SERVICE_RUNNING As String
        Public f_SERVICE_NOT_FOUND_RUNNING As String
        Public Shared f_instance As AndroidServicesUtil

        Shared Sub New()
            AndroidServicesUtil.f_instance = New AndroidServicesUtil()
        End Sub

        Public Sub New()
            Me.jfields_AndroidServicesUtil()
        End Sub

        Private Sub jfields_AndroidServicesUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_resourceUtil = ResourceUtil.getInstance()
            Me.f_SERVICE_LIMIT_MAX = 1000
            Me.f_IS_SERVICE_RUNNING = "isServiceRunning"
            Me.f_SERVICE_NOT_FOUND_RUNNING = "Service not found Running: "
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidServicesUtil
        Return AndroidServicesUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isServiceRunning(ByVal name As String) As Boolean
        Dim activityManager As ActivityManager = CType(Me.f_resourceUtil.getContext().getSystemService(Context.f_ACTIVITY_SERVICE), ActivityManager)
        Dim runningServicesList As List = activityManager.getRunningServices(Me.f_SERVICE_LIMIT_MAX)
        Dim runningServiceInfo As RunningServiceInfo = Nothing
        Dim serviceComponent As ComponentName = Nothing
        Dim serviceName As String = Nothing
        Dim size As Integer = runningServicesList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            runningServiceInfo = runningServicesList.[get](index)
            serviceComponent = runningServiceInfo.f_service
            serviceName = JR.toString(serviceComponent)
            If JString.indexOf(serviceName, name) >= 0 Then
                Return True
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF(JR.str(Me.f_SERVICE_NOT_FOUND_RUNNING) & JR.str(name), Me, Me.f_IS_SERVICE_RUNNING)
        Return False
        End Function
    End Class

End Namespace

