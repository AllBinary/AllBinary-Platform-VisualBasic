' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BasicGameInfoFactory
        Public f_currentReleaseIndex As Integer
        Public f_currentDestroyIndex As Integer
        Public f_total As Integer
        Public Shared f_SINGLETON As BasicGameInfoFactory

        Shared Sub New()
            BasicGameInfoFactory.f_SINGLETON = New BasicGameInfoFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicGameInfoFactory
        Return BasicGameInfoFactory.f_SINGLETON
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal total As Integer)
        Me.f_currentReleaseIndex = 0
        Me.f_currentDestroyIndex = 0
        Me.f_total = total
        End Sub
    

        Public Overridable Overloads Function isPeaked() As Boolean
        If Me.f_currentDestroyIndex >= Me.f_total Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function howManyLeft() As Integer
        Return Me.f_total - Me.f_currentDestroyIndex
        End Function
    End Class

End Namespace

