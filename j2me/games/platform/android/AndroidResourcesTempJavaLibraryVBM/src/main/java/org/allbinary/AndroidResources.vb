' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidResources
        Public f_drawable As drawable
        Public f_id As id
        Public f_layout As layout
        Public f_raw As raw
        Public f_string As [string]
        Public Shared f_instance As AndroidResources

        Shared Sub New()
            AndroidResources.f_instance = New AndroidResources()
        End Sub

        Public Sub New()
            Me.jfields_AndroidResources()
        End Sub

        Private Sub jfields_AndroidResources()
            Me.f_drawable = New drawable()
            Me.f_id = New id()
            Me.f_layout = New layout()
            Me.f_raw = New raw()
            Me.f_string = New [string]()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidResources
        Return AndroidResources.f_instance
        End Function
    End Class

End Namespace

