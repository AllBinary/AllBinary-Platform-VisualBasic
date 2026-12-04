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

    Public Class DownGameKeyEventHandler
        Inherits DownGameKeyEventHandlerBase
        Public f_playerInputIdFactory As LocalPlayerInputIdFactory
        Public Shared f_instance As DownGameKeyEventHandler
        Public Shared f_instanceArray As DownGameKeyEventHandlerBase()

        Shared Sub New()
            DownGameKeyEventHandler.f_instance = New DownGameKeyEventHandler()
            DownGameKeyEventHandler.f_instanceArray = New DownGameKeyEventHandlerBase() {New DownGameKeyEventHandlerBase(), New DownGameKeyEventHandlerBase(), New DownGameKeyEventHandlerBase(), New DownGameKeyEventHandlerBase(), New DownGameKeyEventHandlerBase(), New DownGameKeyEventHandlerBase()}
        End Sub

        Private Sub jfields_DownGameKeyEventHandler()
            Me.f_playerInputIdFactory = LocalPlayerInputIdFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DownGameKeyEventHandler
        Return DownGameKeyEventHandler.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceForDevice(ByVal deviceId As Integer) As DownGameKeyEventHandlerBase
        Dim playerInputId As Integer = Me.f_playerInputIdFactory.getPlayerForDevice(deviceId)
        Return DownGameKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Overridable Overloads Function getInstanceForPlayer(ByVal playerInputId As Integer) As DownGameKeyEventHandlerBase
        Return DownGameKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Sub New()
            Me.jfields_DownGameKeyEventHandler()
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        MyBase.removeAllListeners()
        If True Then
        Dim index As Integer = DownGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            DownGameKeyEventHandler.f_instanceArray(index).removeAllListeners()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub removeListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListenerSingleThreaded(eventListenerInterface_)
        If True Then
        Dim index As Integer = DownGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            DownGameKeyEventHandler.f_instanceArray(index).removeListenerSingleThreaded(eventListenerInterface_)
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListener(eventListenerInterface_)
        If True Then
        Dim index As Integer = DownGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            DownGameKeyEventHandler.f_instanceArray(index).removeListener(eventListenerInterface_)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

