' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullDisplayable
        Inherits Canvas
        Public Shared f_SINGLETON As NullDisplayable

        Shared Sub New()
            NullDisplayable.f_SINGLETON = New NullDisplayable()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullDisplayable
        Return NullDisplayable.f_SINGLETON
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    End Class

End Namespace

