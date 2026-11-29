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

    Public Class ScreenEmptyListener
        Implements ScreenListenerInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onFullScreen(ByVal isFullScreen As Boolean)
        End Sub
    

        Public Overridable Overloads Sub onFullScreenDisplay()
        End Sub

        Private Sub jimpl_ScreenListenerInterface_onFullScreen_1(ByVal jp0 As Boolean) Implements ScreenListenerInterface.onFullScreen
            Me.onFullScreen(jp0)
        End Sub

        Private Sub jimpl_ScreenListenerInterface_onFullScreenDisplay_2() Implements ScreenListenerInterface.onFullScreenDisplay
            Me.onFullScreenDisplay()
        End Sub
    End Class

End Namespace

