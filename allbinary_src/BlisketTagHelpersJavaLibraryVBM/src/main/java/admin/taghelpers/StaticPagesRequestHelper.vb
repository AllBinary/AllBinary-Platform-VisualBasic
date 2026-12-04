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

    Public Class StaticPagesRequestHelper
        Inherits AbContext
        Implements TagHelperInterface
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_request As HttpServletRequest
        Public f_storeName As String
        Public f_searchParams As SearchParams
        Public f_xslFile As String

        Private Sub jfields_StaticPagesRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
            Me.jfields_StaticPagesRequestHelper()
        
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_xslFile = CType(propertiesHashMap.[get](TransformInfoData.getInstance().f_TEMPLATEFILENAME), String)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_storeName = Me.f_request.getParameter(StoreFrontData.getInstance().f_NAME)
        Me.f_searchParams = New SearchParams(Me.f_request)
        End Sub
    

        Public Overloads Sub email()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Generated Static Pages Notification Email", Me, "email")
            End If
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.f_storeName)
            Dim adminEmailSubject As String = "Generated Static Pages Email Notification"
            Dim adminEmailTextBody As String = "Generated static pages for store: " & JR.str(Me.f_storeName)
            Dim adminBasicEmailInfo As BasicEmailInfo = CType(New AdminEmailInfo(adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
            Dim storeAdminBasicEmailInfo As BasicEmailInfo = CType(New StoreEmailInfo(storeFrontInterface_, adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
            Dim storeAdminEmailInfo As EmailInfo = New EmailInfo(storeAdminBasicEmailInfo)
            Dim adminEmailInfo_ As EmailInfo = New EmailInfo(adminBasicEmailInfo)
            Dim adminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_STOREGENERATINGSTATICPAGES)
            Dim storeAdminUserEmailEventHandler As UserEmailEventHandler = StoreAdminUserEmailEventHandlerSingletons.getInstance().getInstance(UserEmailEventNameData.f_STOREGENERATINGSTATICPAGES, Me.f_abeClientInformation, storeFrontInterface_)
            storeAdminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_STOREGENERATINGSTATICPAGES, storeAdminEmailInfo)
            adminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_STOREGENERATINGSTATICPAGES, adminEmailInfo_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "email", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function generateStaticPages() As String
        Try
            Dim contentType As String = AcceptableResponseGenerator.getInstance().[get](Me.f_request)
            Dim searchRequest_ As SearchRequest = New SearchRequest(Nothing, Me.f_searchParams, Me.f_xslFile, contentType, Me.getPropertiesHashMap(), Me.getPageContext())
            Dim success As String = ProductListingFactory.getInstance(searchRequest_).generateAll(Me.f_storeName)
            Me.email()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "generateStaticPages()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to generate staticpages table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateStaticPages()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function makePublic() As String
        Try
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.f_storeName)
            Dim fromAbPath As AbPath = New AbPath(JR.str(storeFrontInterface_.getTestHtmlPath()) & JR.str(storeFrontInterface_.getStaticPath()), StringUtil.getInstance().f_EMPTY_STRING)
            Dim toAbPath As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(storeFrontInterface_.getName()) & JR.str(AbPathData.getInstance().f_SEPARATOR) & JR.str(storeFrontInterface_.getStaticPath()), StringUtil.getInstance().f_EMPTY_STRING)
            FileUtil.getInstance().copy(fromAbPath, toAbPath)
            Dim success As String = "Made Public"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "makePublic()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to makePublic"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "makePublic()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

