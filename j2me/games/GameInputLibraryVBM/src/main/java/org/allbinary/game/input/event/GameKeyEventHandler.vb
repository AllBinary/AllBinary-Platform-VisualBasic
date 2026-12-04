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

    Public Class GameKeyEventHandler
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_pressGameKeyEventHandler As PressGameKeyEventHandler
        Public f_upGameKeyEventHandler As UpGameKeyEventHandler
        Public f_downGameKeyEventHandler As DownGameKeyEventHandler
        Public Shared f_instance As GameKeyEventHandler

        Shared Sub New()
            GameKeyEventHandler.f_instance = New GameKeyEventHandler()
        End Sub

        Public Sub New()
            Me.jfields_GameKeyEventHandler()
        End Sub

        Private Sub jfields_GameKeyEventHandler()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_pressGameKeyEventHandler = PressGameKeyEventHandler.getInstance()
            Me.f_upGameKeyEventHandler = UpGameKeyEventHandler.getInstance()
            Me.f_downGameKeyEventHandler = DownGameKeyEventHandler.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyEventHandler
        Return GameKeyEventHandler.f_instance
        End Function
    

        Public Overridable Overloads Sub removeAllListeners()
        Me.f_pressGameKeyEventHandler.removeAllListeners()
        Me.f_upGameKeyEventHandler.removeAllListeners()
        Me.f_downGameKeyEventHandler.removeAllListeners()
        End Sub
    

        Public Overridable Overloads Sub addListenerForPlayer(ByVal eventListenerInterface_ As EventListenerInterface, ByVal playerInputId As Integer)
        Me.f_logUtil.putF(JR.toString(eventListenerInterface_), Me, Me.f_commonStrings.f_ADD_LISTENER)
        Me.f_pressGameKeyEventHandler.addListenerSingleThreaded(eventListenerInterface_)
        Me.f_upGameKeyEventHandler.getInstanceForPlayer(playerInputId).addListenerSingleThreaded(eventListenerInterface_)
        Me.f_downGameKeyEventHandler.getInstanceForPlayer(playerInputId).addListenerSingleThreaded(eventListenerInterface_)
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_logUtil.putF(JR.toString(eventListenerInterface_), Me, Me.f_commonStrings.f_ADD_LISTENER)
        Me.f_pressGameKeyEventHandler.addListenerSingleThreaded(eventListenerInterface_)
        Me.f_upGameKeyEventHandler.addListenerSingleThreaded(eventListenerInterface_)
        Me.f_downGameKeyEventHandler.addListenerSingleThreaded(eventListenerInterface_)
        End Sub
    

        Public Overridable Overloads Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_logUtil.putF(JR.toString(eventListenerInterface_), Me, Me.f_commonStrings.f_REMOVE_LISTENER)
        Me.f_pressGameKeyEventHandler.removeListenerSingleThreaded(eventListenerInterface_)
        Me.f_upGameKeyEventHandler.removeListenerSingleThreaded(eventListenerInterface_)
        Me.f_downGameKeyEventHandler.removeListenerSingleThreaded(eventListenerInterface_)
        End Sub
    End Class

End Namespace

