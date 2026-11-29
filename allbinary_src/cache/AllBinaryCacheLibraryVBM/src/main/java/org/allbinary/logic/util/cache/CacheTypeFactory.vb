' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class CacheTypeFactory
        Public f_NO_CACHE As CacheType
        Public f_CACHE As CacheType
        Public f_SET As CacheType
        Public f_CACHE_VECTOR As CacheType
        Public Shared f_instance As CacheTypeFactory

        Shared Sub New()
            CacheTypeFactory.f_instance = New CacheTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_CacheTypeFactory()
        End Sub

        Private Sub jfields_CacheTypeFactory()
            Me.f_NO_CACHE = New CacheType(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_CACHE = New CacheType(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_SET = New CacheType(StringUtil.getInstance().f_EMPTY_STRING, "Set")
            Me.f_CACHE_VECTOR = New CacheType(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Shared Overloads Function getInstance() As CacheTypeFactory
        Return CacheTypeFactory.f_instance
        End Function
    End Class

End Namespace

