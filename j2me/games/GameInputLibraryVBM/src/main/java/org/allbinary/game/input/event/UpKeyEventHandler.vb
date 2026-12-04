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

    Public Class UpKeyEventHandler
        Inherits UpKeyEventHandlerBase
        Public f_playerInputIdFactory As LocalPlayerInputIdFactory
        Public Shared f_instance As UpKeyEventHandler
        Public Shared f_instanceArray As UpKeyEventHandlerBase()

        Shared Sub New()
            UpKeyEventHandler.f_instance = New UpKeyEventHandler()
            UpKeyEventHandler.f_instanceArray = New UpKeyEventHandlerBase() {New UpKeyEventHandlerBase(), New UpKeyEventHandlerBase(), New UpKeyEventHandlerBase(), New UpKeyEventHandlerBase(), New UpKeyEventHandlerBase(), New UpKeyEventHandlerBase()}
        End Sub

        Private Sub jfields_UpKeyEventHandler()
            Me.f_playerInputIdFactory = LocalPlayerInputIdFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As UpKeyEventHandler
        Return UpKeyEventHandler.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceForDevice(ByVal deviceId As Integer) As UpKeyEventHandlerBase
        Dim playerInputId As Integer = Me.f_playerInputIdFactory.getPlayerForDevice(deviceId)
        Return UpKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Overridable Overloads Function getInstanceForPlayer(ByVal playerInputId As Integer) As UpKeyEventHandlerBase
        Return UpKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Sub New()
            Me.jfields_UpKeyEventHandler()
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        MyBase.removeAllListeners()
        If True Then
        Dim index As Integer = UpKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpKeyEventHandler.f_instanceArray(index).removeAllListeners()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub removeListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListenerSingleThreaded(eventListenerInterface_)
        If True Then
        Dim index As Integer = UpKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpKeyEventHandler.f_instanceArray(index).removeListenerSingleThreaded(eventListenerInterface_)
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListener(eventListenerInterface_)
        If True Then
        Dim index As Integer = UpKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpKeyEventHandler.f_instanceArray(index).removeListener(eventListenerInterface_)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

