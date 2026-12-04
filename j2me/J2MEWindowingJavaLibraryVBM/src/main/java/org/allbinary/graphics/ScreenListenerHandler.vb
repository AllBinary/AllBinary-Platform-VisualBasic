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

    Public Class ScreenListenerHandler
        Public f_screenListenerInterface As ScreenListenerInterface
        Public Shared f_instance As ScreenListenerHandler

        Shared Sub New()
            ScreenListenerHandler.f_instance = New ScreenListenerHandler()
        End Sub

        Public Sub New()
            Me.jfields_ScreenListenerHandler()
        End Sub

        Private Sub jfields_ScreenListenerHandler()
            Me.f_screenListenerInterface = New ScreenEmptyListener()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScreenListenerHandler
        Return ScreenListenerHandler.f_instance
        End Function
    

        Public Overridable Overloads Sub setListener(ByVal screenListenerInterface_ As ScreenListenerInterface)
        Me.f_screenListenerInterface = screenListenerInterface_
        End Sub
    

        Public Overridable Overloads Sub fireWithState(ByVal isFullScreen As Boolean)
        Me.f_screenListenerInterface.onFullScreen(isFullScreen)
        End Sub
    

        Public Overridable Overloads Sub fire()
        Me.f_screenListenerInterface.onFullScreenDisplay()
        End Sub
    End Class

End Namespace

