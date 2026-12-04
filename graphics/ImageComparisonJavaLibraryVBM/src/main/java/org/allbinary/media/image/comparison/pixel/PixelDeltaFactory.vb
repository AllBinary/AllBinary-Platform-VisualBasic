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

    Public Class PixelDeltaFactory
        Public f_logUtil As LogUtil
        Public Shared f_cacheInterface As AutomaticCacheInterface

        Shared Sub New()
            PixelDeltaFactory.f_cacheInterface = Nothing
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim STATIC_BLOCK As String = "Static Block"
        Dim instance As String = "PixelDeltaFactory"
        Try
            logUtil_.putF(commonStrings_.f_START, instance, STATIC_BLOCK)
            PixelDeltaFactory.f_cacheInterface = CType(CacheInterfaceFactory.getInstance(CacheTypeFactory.getInstance().f_CACHE, CachePolicyFactory.getInstance().f_THIRTY_MINUTES_TEN_THOUSAND_MAX), AutomaticCacheInterface)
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

        Private Sub jfields_PixelDeltaFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    
    

        Public Sub New()
            Me.jfields_PixelDeltaFactory()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal x As Integer, ByVal y As Integer, ByVal rgb1 As Integer, ByVal rgb2 As Integer) As PixelDelta
        Dim point_ As GPoint = PointFactory.getInstance().createXY(x, y)
        Dim colorDelta_ As ColorDelta = ColorDeltaFactory.getInstance(rgb1, rgb2)
        Dim pixelDelta_ As PixelDelta = CType(PixelDeltaFactory.f_cacheInterface.[get](PixelDelta.getKey(point_, colorDelta_)), PixelDelta)
        If pixelDelta_ Is Nothing Then
            pixelDelta_ = New PixelDelta(point_, colorDelta_)
        End If
        Return pixelDelta_
        End Function
    End Class

End Namespace

