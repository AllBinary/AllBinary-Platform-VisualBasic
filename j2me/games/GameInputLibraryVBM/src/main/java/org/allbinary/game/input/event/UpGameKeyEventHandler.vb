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

    Public Class UpGameKeyEventHandler
        Inherits UpGameKeyEventHandlerBase
        Public f_playerInputIdFactory As LocalPlayerInputIdFactory
        Public Shared f_instance As UpGameKeyEventHandler
        Public Shared f_instanceArray As UpGameKeyEventHandlerBase()

        Shared Sub New()
            UpGameKeyEventHandler.f_instance = New UpGameKeyEventHandler()
            UpGameKeyEventHandler.f_instanceArray = New UpGameKeyEventHandlerBase() {New UpGameKeyEventHandlerBase(), New UpGameKeyEventHandlerBase(), New UpGameKeyEventHandlerBase(), New UpGameKeyEventHandlerBase(), New UpGameKeyEventHandlerBase(), New UpGameKeyEventHandlerBase()}
        End Sub

        Private Sub jfields_UpGameKeyEventHandler()
            Me.f_playerInputIdFactory = LocalPlayerInputIdFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As UpGameKeyEventHandler
        Return UpGameKeyEventHandler.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceForDevice(ByVal deviceId As Integer) As UpGameKeyEventHandlerBase
        Dim playerInputId As Integer = Me.f_playerInputIdFactory.getPlayerForDevice(deviceId)
        Return UpGameKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Overridable Overloads Function getInstanceForPlayer(ByVal playerInputId As Integer) As UpGameKeyEventHandlerBase
        Return UpGameKeyEventHandler.f_instanceArray(playerInputId)
        End Function
    

        Public Sub New()
            Me.jfields_UpGameKeyEventHandler()
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        MyBase.removeAllListeners()
        If True Then
        Dim index As Integer = UpGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpGameKeyEventHandler.f_instanceArray(index).removeAllListeners()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub removeListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListenerSingleThreaded(eventListenerInterface_)
        If True Then
        Dim index As Integer = UpGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpGameKeyEventHandler.f_instanceArray(index).removeListenerSingleThreaded(eventListenerInterface_)
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        MyBase.removeListener(eventListenerInterface_)
        If True Then
        Dim index As Integer = UpGameKeyEventHandler.f_instanceArray.Length - 1
        Do While index >= 0
            UpGameKeyEventHandler.f_instanceArray(index).removeListener(eventListenerInterface_)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

