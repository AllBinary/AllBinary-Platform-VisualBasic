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

    Public Class ConsolidatedMotionRectanglesResultsCacheSingleton
        Public f_logUtil As LogUtil
        Public Shared f_cacheInterface As CacheInterface

        Shared Sub New()
            ConsolidatedMotionRectanglesResultsCacheSingleton.f_cacheInterface = Nothing
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim STATIC_BLOCK As String = "Static Block"
        Dim instance As String = "MotionRectanglesResultsCacheSingleton"
        Try
            logUtil_.putF(commonStrings_.f_START, instance, STATIC_BLOCK)
            ConsolidatedMotionRectanglesResultsCacheSingleton.f_cacheInterface = CacheInterfaceFactory.getInstance(CacheTypeFactory.getInstance().f_CACHE, CachePolicyFactory.getInstance().f_ONE_MINUTE_FIVE_MAX)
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

        Private Sub jfields_ConsolidatedMotionRectanglesResultsCacheSingleton()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    
    

        Public Sub New()
            Me.jfields_ConsolidatedMotionRectanglesResultsCacheSingleton()
        End Sub
    

        Public Shared Overloads Function getInstance() As CacheInterface
        Return ConsolidatedMotionRectanglesResultsCacheSingleton.f_cacheInterface
        End Function
    End Class

End Namespace

