' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullEmulatorView
        Implements EmulatorViewInterface
        Public Shared f_NULL_EMULATOR_VIEW As NullEmulatorView

        Shared Sub New()
            NullEmulatorView.f_NULL_EMULATOR_VIEW = New NullEmulatorView()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setMidlet(ByVal midlet_ As MIDlet)
        End Sub
    

        Public Overridable Overloads Sub onEmulatorInitComplete(ByVal midletActivity As Object)
        End Sub
    

        Public Overridable Overloads Sub onSetDisplayable(ByVal displayable_ As Displayable)
        End Sub

        Private Sub jimpl_EmulatorViewInterface_setMidlet_1(ByVal jp0 As MIDlet) Implements EmulatorViewInterface.setMidlet
            Me.setMidlet(jp0)
        End Sub

        Private Sub jimpl_EmulatorViewInterface_onEmulatorInitComplete_2(ByVal jp0 As Object) Implements EmulatorViewInterface.onEmulatorInitComplete
            Me.onEmulatorInitComplete(jp0)
        End Sub

        Private Sub jimpl_EmulatorViewInterface_onSetDisplayable_3(ByVal jp0 As Displayable) Implements EmulatorViewInterface.onSetDisplayable
            Me.onSetDisplayable(jp0)
        End Sub
    End Class

End Namespace

