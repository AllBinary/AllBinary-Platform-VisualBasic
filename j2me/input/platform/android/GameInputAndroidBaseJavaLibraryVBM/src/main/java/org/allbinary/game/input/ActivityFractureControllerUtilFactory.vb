' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ActivityFractureControllerUtilFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidKeyFactory
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        If SDK_VERSION <= 8 Then
            Return AndroidAPI1KeyFactory.getInstance()
        ElseIf SDK_VERSION <= 11 Then
            Return AndroidAPI9KeyFactory.getInstance()
        Else
            Return AndroidAPI12KeyFactory.getAPI12Instance()
        End If
        End Function
    End Class

End Namespace

