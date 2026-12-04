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

    Public Class StoreWorkFlowTag
        Inherits HelperTag
        Public f_logUtil As LogUtil
        Public f_viewName As String
        Public f_viewFile As String

        Private Sub jfields_StoreWorkFlowTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(New StoreTagWorkFlowHelperFactory())
            Me.jfields_StoreWorkFlowTag()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_viewName = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_NAME, Me.f_viewName)
        End Sub
    

        Public Overloads Function process() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
            End If
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_PROCESS, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.getHelper(), Nothing))
            Return JR.intValue(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            Me.setHelper()
            Return Me.process()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return StoreWorkFlowTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return StoreWorkFlowTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

