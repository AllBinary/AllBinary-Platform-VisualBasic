' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ScreenInfo
        Public f_SMALL_WIDTH As Integer
        Public f_SMALL_HEIGHT As Integer
        Public f_MEDIUM_WIDTH As Integer
        Public f_MEDIUM_HEIGHT As Integer
        Public Shared f_instance As ScreenInfo

        Shared Sub New()
            ScreenInfo.f_instance = New ScreenInfo()
        End Sub

        Public Sub New()
            Me.jfields_ScreenInfo()
        End Sub

        Private Sub jfields_ScreenInfo()
            Me.f_SMALL_WIDTH = 320
            Me.f_SMALL_HEIGHT = 240
            Me.f_MEDIUM_WIDTH = 800
            Me.f_MEDIUM_HEIGHT = 600
        End Sub
    

        Public Shared Overloads Function getInstance() As ScreenInfo
        Return ScreenInfo.f_instance
        End Function
    End Class

End Namespace

