' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullCommandListener
        Implements CommandListener
        Public Shared f_NULL_COMMAND_LISTENER As NullCommandListener

        Shared Sub New()
            NullCommandListener.f_NULL_COMMAND_LISTENER = New NullCommandListener()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub commandAction(ByVal c As Command, ByVal d As Displayable)
        End Sub

        Private Sub jimpl_CommandListener_commandAction_1(ByVal jp0 As Command, ByVal jp1 As Displayable) Implements CommandListener.commandAction
            Me.commandAction(jp0, jp1)
        End Sub
    End Class

End Namespace

