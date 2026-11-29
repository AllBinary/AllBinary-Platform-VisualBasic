' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidAPI1KeyFactory
        Inherits AndroidKeyFactory
        Public Shared f_instance As Object

        Shared Sub New()
            AndroidAPI1KeyFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidAPI1KeyFactory
        If JR.same(AndroidAPI1KeyFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            AndroidAPI1KeyFactory.f_instance = New AndroidAPI1KeyFactory()
        End If
        Return CType(AndroidAPI1KeyFactory.f_instance, AndroidAPI1KeyFactory)
        End Function
    

        Public Sub New()
        End Sub
    End Class

End Namespace

