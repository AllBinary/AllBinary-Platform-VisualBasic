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

    Public Class BasicWorkFlowTag
        Inherits StoreWorkFlowTag
        Public f_logUtil As LogUtil

        Private Sub jfields_BasicWorkFlowTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicWorkFlowTag()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            Me.getPropertiesHashMap().put(DynamicObjectData.f_NAME, "workflows.template.data.BasicStoreWorkFlow")
            Return MyBase.doStartTag()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return BasicWorkFlowTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

