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

    Public Class LocalPlayerInputIdFactory
        Public f_logUtil As LogUtil
        Public f_MAX_NUMBER_OF_PLAYERS As Integer
        Public f_MAX_FAST_DEVICEID As Integer
        Public f_deviceIdToplayerId As Integer()
        Public f_playerIdToDeviceId As Integer()
        Public f_playersInPlay As Boolean()
        Public f_totalDevicesMapped As Integer
        Public Shared f_instance As LocalPlayerInputIdFactory

        Shared Sub New()
            LocalPlayerInputIdFactory.f_instance = New LocalPlayerInputIdFactory()
        End Sub

        Private Sub jfields_LocalPlayerInputIdFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_MAX_NUMBER_OF_PLAYERS = 6
            Me.f_MAX_FAST_DEVICEID = 65
            Me.f_deviceIdToplayerId = New Integer((Me.f_MAX_FAST_DEVICEID) - 1) {}
            Me.f_playerIdToDeviceId = New Integer((Me.f_MAX_NUMBER_OF_PLAYERS) - 1) {}
            Me.f_playersInPlay = New Boolean((Me.f_MAX_NUMBER_OF_PLAYERS) - 1) {}
            Me.f_totalDevicesMapped = 0
        End Sub
    

        Public Sub New()
            Me.jfields_LocalPlayerInputIdFactory()
        If True Then
        Dim index As Integer = Me.f_deviceIdToplayerId.Length - 1
        Do While index >= 0
            Me.f_deviceIdToplayerId(index) = -1
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Shared Overloads Function getInstance() As LocalPlayerInputIdFactory
        Return LocalPlayerInputIdFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getDeviceId(ByVal playerInputId As Integer) As Integer
        Return Me.f_playerIdToDeviceId(playerInputId)
        End Function
    

        Public Overridable Overloads Function getPlayerForDevice(ByVal deviceId As Integer) As Integer
        Dim index As Integer = 0
        If deviceId < Me.f_MAX_FAST_DEVICEID Then
            Dim playerInputId As Integer = Me.f_deviceIdToplayerId(deviceId)
            If playerInputId <> (-1) Then
                Return playerInputId
            End If
        Else
            index = Me.f_totalDevicesMapped - 1
            Do While index >= 0
                If Me.f_playerIdToDeviceId(index) = deviceId Then
                    Return index
                End If
            jcontinue2:
                index -= 1
            Loop
            jbreak2:
        End If
        index = Me.f_totalDevicesMapped
        If deviceId < Me.f_MAX_FAST_DEVICEID Then
            Me.f_deviceIdToplayerId(deviceId) = index
        Else
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Added DeviceId: ").appendint(deviceId).append(" beyond fast Id list")), Me, "getPlayerForDevice")
        End If
        Me.f_playerIdToDeviceId(index) = deviceId
        AnalogLocationInputFactory.getInstance().addPlayer(Me.f_totalDevicesMapped)
        Me.f_totalDevicesMapped += 1
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Added DeviceId: ").appendint(deviceId).append(" at: ").appendint(index).append(" Total: ").appendint(Me.f_totalDevicesMapped)), Me, "getPlayerForDevice")
        Return index
        End Function
    

        Public Overridable Overloads Function getTotalDevicesInPlay() As Integer
        Dim total As Integer = 0
        If True Then
        Dim index As Integer = Me.f_totalDevicesMapped - 1
        Do While index >= 0
            If Me.f_playersInPlay(index) = True Then
                total += 1
            End If
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return total
        End Function
    

        Public Overridable Overloads Function isPlayerInPlay(ByVal playerInputId As Integer) As Boolean
        Return Me.f_playersInPlay(playerInputId)
        End Function
    

        Public Overridable Overloads Sub setPlayerInPlay(ByVal playerInputId As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Setting PlayerInPlay with playerInputId: ").appendint(playerInputId)), Me, "setPlayerInPlay")
        Me.f_playersInPlay(playerInputId) = True
        End Sub
    

        Public Overridable Overloads Sub setPlayerOutOfPlay(ByVal playerInputId As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Setting PlayerOutOfPlay with playerInputId: ").appendint(playerInputId)), Me, "setPlayerOutOfPlay")
        Me.f_playersInPlay(playerInputId) = False
        End Sub
    

        Public Overridable Overloads Function getPlayersInPlay() As Boolean()
        Return Me.f_playersInPlay
        End Function
    End Class

End Namespace

