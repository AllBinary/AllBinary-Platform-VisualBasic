' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class BufferedImagePoolSingleton
        Public Shared f_poolInterface As PoolInterface

        Shared Sub New()
            BufferedImagePoolSingleton.f_poolInterface = Nothing
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim STATIC_BLOCK As String = "Static Block"
        Dim instance As String = "BufferedImagePoolSingleton"
        Try
            logUtil_.putF(commonStrings_.f_START, instance, STATIC_BLOCK)
            BufferedImagePoolSingleton.f_poolInterface = PoolInterfaceFactory.getInstance(New BufferedImageCacheableFactory(), PoolTypeFactory.getInstance().f_VECTOR_POOL, CachePolicyFactory.getInstance().f_MAX_TIME_THOUSAND_MAX)
            logUtil_.putF(commonStrings_.f_END, instance, STATIC_BLOCK)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            logUtil_.put(commonStrings_.f_EXCEPTION, instance, STATIC_BLOCK, e)
            Else
                Throw
            End If
        End Try
        End Sub
    
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PoolInterface
        Return BufferedImagePoolSingleton.f_poolInterface
        End Function
    End Class

End Namespace

