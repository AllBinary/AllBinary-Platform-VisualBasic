' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullDisplayable
        Inherits Canvas
        Public f_baseGameStatistics As BaseGameStatistics
        Public Shared f_SINGLETON As NullDisplayable

        Shared Sub New()
            NullDisplayable.f_SINGLETON = New NullDisplayable()
        End Sub

        Private Sub jfields_NullDisplayable()
            Me.f_baseGameStatistics = GameStatisticsFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullDisplayable
        Return NullDisplayable.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_NullDisplayable()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_baseGameStatistics.nextRefresh()
        End Sub
    End Class

End Namespace

