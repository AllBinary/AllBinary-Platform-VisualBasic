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

    Public Class StoreValidationTransformTag
        Inherits ValidationTransformTag
        Public f_logUtil As LogUtil
        Public f_storeName As String

        Private Sub jfields_StoreValidationTransformTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New()
            Me.jfields_StoreValidationTransformTag()
        
        End Sub
    

        Public Overloads Overrides Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        Me.getPropertiesHashMap().put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF("Tag Start", Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            Return MyBase.doStartTag()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return StoreValidationTransformTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

