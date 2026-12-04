' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullCanvas
        Inherits Canvas
        Public Shared f_NULL_CANVAS As NullCanvas

        Shared Sub New()
            NullCanvas.f_NULL_CANVAS = New NullCanvas()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub setFullScreenMode(ByVal mode As Boolean)
        End Sub
    

        Public Overloads Overrides Sub sizeChanged(ByVal w As Integer, ByVal h As Integer)
        End Sub
    

        Public Overridable Overloads Function getCommandStack() As Stack
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isCommand(ByVal command_ As Command) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overloads Overrides Sub addCommand(ByVal command_ As Command)
        End Sub
    

        Public Overloads Overrides Sub removeCommand(ByVal command_ As Command)
        End Sub
    

        Public Overridable Overloads Sub removeAllCommands()
        End Sub
    

        Public Overloads Overrides Sub setCommandListener(ByVal l As CommandListener)
        End Sub
    

        Public Overridable Overloads Function getCustomCommandListener() As CommandListener
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isPaused() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub removePauseCommand()
        End Sub
    

        Public Overridable Overloads Sub pause()
        End Sub
    

        Public Overridable Overloads Sub unPause()
        End Sub
    

        Public Overridable Overloads Sub process()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub destroy()
        End Sub
    

        Public Overridable Overloads Sub setPaused(ByVal isPaused As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overloads Overrides Sub pointerDragged(ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overloads Overrides Sub pointerPressed(ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overloads Overrides Sub pointerReleased(ByVal x As Integer, ByVal y As Integer)
        End Sub
    End Class

End Namespace

