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

    Public Class TransformStoreDocument
        Inherits TransformHttpRequestDocument
        Public f_logUtil As LogUtil

        Private Sub jfields_TransformStoreDocument()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal pageContext As PageContext, ByVal weblisketSession_ As WeblisketSession)
            MyBase.New(pageContext, weblisketSession_)
            Me.jfields_TransformStoreDocument()
        
        Try
            Dim storeName As String = weblisketSession_.getStoreName()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Using Session StoreName: " & JR.str(storeName), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            End If
            Me.getBaseNode().appendChild(StoreFrontViewFactory.getInstance(storeName).toXmlNode(Me.getDoc()))
            Me.getBaseNode().appendChild(New RequestParams(CType(pageContext.getRequest(), HttpServletRequest)).toXmlNode(Me.getDoc()))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal searchRequest_ As SearchRequest)
            MyBase.New(searchRequest_)
            Me.jfields_TransformStoreDocument()
        
        Try
            Me.getBaseNode().appendChild(StoreFrontViewFactory.getInstance(searchRequest_.getStoreFront().getName()).toXmlNode(Me.getDoc()))
            Me.getBaseNode().appendChild(searchRequest_.getParams().getParamsNode(Me.getDoc()))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

