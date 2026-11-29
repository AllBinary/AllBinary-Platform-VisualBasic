' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PoolTypeFactory
        Public f_VECTOR_POOL As PoolType
        Public Shared f_instance As PoolTypeFactory

        Shared Sub New()
            PoolTypeFactory.f_instance = New PoolTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_PoolTypeFactory()
        End Sub

        Private Sub jfields_PoolTypeFactory()
            Me.f_VECTOR_POOL = New PoolType(CacheTypeFactory.getInstance().f_NO_CACHE)
        End Sub
    

        Public Shared Overloads Function getInstance() As PoolTypeFactory
        Return PoolTypeFactory.f_instance
        End Function
    End Class

End Namespace

