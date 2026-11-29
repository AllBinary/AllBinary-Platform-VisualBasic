' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LogConfigTypeFactory
        Public f_NO_DESCRIPTION As String
        Public f_AUTHENTICATION As LogConfigType
        Public f_AUTHENTICATIONERROR As LogConfigType
        Public f_CATEGORY As LogConfigType
        Public f_CATEGORYERROR As LogConfigType
        Public f_CRYPT As LogConfigType
        Public f_CRYPTERROR As LogConfigType
        Public f_EMAILLOGGING As LogConfigType
        Public f_EMAILLOGGINGERROR As LogConfigType
        Public f_ENTITYFACTORYERROR As LogConfigType
        Public f_NETBEANS_MODULE As LogConfigType
        Public f_NETBEANS_MODULE_ERROR As LogConfigType
        Public f_FACTORYERROR As LogConfigType
        Public f_FILE As LogConfigType
        Public f_FILEERROR As LogConfigType
        Public f_HTTP As LogConfigType
        Public f_HTTPERROR As LogConfigType
        Public f_HTTPREQUEST As LogConfigType
        Public f_HTTPREQUESTERROR As LogConfigType
        Public f_IDLOGGING As LogConfigType
        Public f_JSPEXTRAOUTPUT As LogConfigType
        Public f_JSPTAGEXTRAOUTPUT As LogConfigType
        Public f_JSPTAG As LogConfigType
        Public f_JSPTAGERROR As LogConfigType
        Public f_LICENSING As LogConfigType
        Public f_LICENSINGERROR As LogConfigType
        Public f_LOADER As LogConfigType
        Public f_LOADERERROR As LogConfigType
        Public f_OS As LogConfigType
        Public f_OSERROR As LogConfigType
        Public f_PAYMENT As LogConfigType
        Public f_PAYMENTERROR As LogConfigType
        Public f_PRELOADER As LogConfigType
        Public f_PRELOADERERROR As LogConfigType
        Public f_PRODUCTSEARCHLOGGING As LogConfigType
        Public f_PRODUCTSEARCHLOGGINGERROR As LogConfigType
        Public f_SERVLET As LogConfigType
        Public f_SERVLETERROR As LogConfigType
        Public f_SHIPPINGERROR As LogConfigType
        Public f_SQLLOGGINGERROR As LogConfigType
        Public f_SQLLOGGING As LogConfigType
        Public f_SQLTAGS As LogConfigType
        Public f_SQLTAGSERROR As LogConfigType
        Public f_STYLE As LogConfigType
        Public f_STYLEERROR As LogConfigType
        Public f_TAGHELPER As LogConfigType
        Public f_TAGHELPERERROR As LogConfigType
        Public f_TAGHELPERFACTORY As LogConfigType
        Public f_TAGHELPERFACTORYERROR As LogConfigType
        Public f_TAX As LogConfigType
        Public f_TAXERROR As LogConfigType
        Public f_VALIDATION As LogConfigType
        Public f_VALIDATIONERROR As LogConfigType
        Public f_VIEW As LogConfigType
        Public f_VIEWERROR As LogConfigType
        Public f_VIEWFACTORYERROR As LogConfigType
        Public f_WORKFLOW As LogConfigType
        Public f_WORKFLOWERROR As LogConfigType
        Public f_XMLLOGGING As LogConfigType
        Public f_XMLLOGGINGERROR As LogConfigType
        Public f_XSLLOGGING As LogConfigType
        Public f_XSLLOGGINGERROR As LogConfigType
        Public f_REPLACE As LogConfigType
        Public f_REPLACE_INFO As LogConfigType
        Public f_REPLACEERROR As LogConfigType
        Public f_SQLLOGGINGPOOL As LogConfigType
        Public f_SQLLOGGINGPOOLERROR As LogConfigType
        Public f_STATICPAGEGENERATIONLOGGING As LogConfigType
        Public f_STATICPAGEGENERATIONLOGGINGERROR As LogConfigType
        Public Shared f_instance As LogConfigTypeFactory

        Shared Sub New()
            LogConfigTypeFactory.f_instance = New LogConfigTypeFactory()
        End Sub

        Private Sub jfields_LogConfigTypeFactory()
            Me.f_NO_DESCRIPTION = "No Description"
            Me.f_AUTHENTICATION = New LogConfigType("Authentication", Me.f_NO_DESCRIPTION)
            Me.f_AUTHENTICATIONERROR = New LogConfigType("Authentication Error", Me.f_NO_DESCRIPTION)
            Me.f_CATEGORY = New LogConfigType("Category", Me.f_NO_DESCRIPTION)
            Me.f_CATEGORYERROR = New LogConfigType("Category Error", Me.f_NO_DESCRIPTION)
            Me.f_CRYPT = New LogConfigType("Crypt", Me.f_NO_DESCRIPTION)
            Me.f_CRYPTERROR = New LogConfigType("Crypt Error", Me.f_NO_DESCRIPTION)
            Me.f_EMAILLOGGING = New LogConfigType("Email", Me.f_NO_DESCRIPTION)
            Me.f_EMAILLOGGINGERROR = New LogConfigType("Email Error", Me.f_NO_DESCRIPTION)
            Me.f_ENTITYFACTORYERROR = New LogConfigType("Entity Factory Error", Me.f_NO_DESCRIPTION)
            Me.f_NETBEANS_MODULE = New LogConfigType("NetBeans Module", Me.f_NO_DESCRIPTION)
            Me.f_NETBEANS_MODULE_ERROR = New LogConfigType("NetBeans Module Error", Me.f_NO_DESCRIPTION)
            Me.f_FACTORYERROR = New LogConfigType("General Factory Error", Me.f_NO_DESCRIPTION)
            Me.f_FILE = New LogConfigType("File", Me.f_NO_DESCRIPTION)
            Me.f_FILEERROR = New LogConfigType("File Error", Me.f_NO_DESCRIPTION)
            Me.f_HTTP = New LogConfigType("HTTP", Me.f_NO_DESCRIPTION)
            Me.f_HTTPERROR = New LogConfigType("HTTP Error", Me.f_NO_DESCRIPTION)
            Me.f_HTTPREQUEST = New LogConfigType("Http Request", Me.f_NO_DESCRIPTION)
            Me.f_HTTPREQUESTERROR = New LogConfigType("Http Request Error", Me.f_NO_DESCRIPTION)
            Me.f_IDLOGGING = New LogConfigType("ID Logging", Me.f_NO_DESCRIPTION)
            Me.f_JSPEXTRAOUTPUT = New LogConfigType("JSP Extra Output", Me.f_NO_DESCRIPTION)
            Me.f_JSPTAGEXTRAOUTPUT = New LogConfigType("JSP Tag Extra Output", Me.f_NO_DESCRIPTION)
            Me.f_JSPTAG = New LogConfigType("JSP Tag", Me.f_NO_DESCRIPTION)
            Me.f_JSPTAGERROR = New LogConfigType("JSP Tag Error", Me.f_NO_DESCRIPTION)
            Me.f_LICENSING = New LogConfigType("Licensing", Me.f_NO_DESCRIPTION)
            Me.f_LICENSINGERROR = New LogConfigType("Licensing Error", Me.f_NO_DESCRIPTION)
            Me.f_LOADER = New LogConfigType("Loader", Me.f_NO_DESCRIPTION)
            Me.f_LOADERERROR = New LogConfigType("Loader Error", Me.f_NO_DESCRIPTION)
            Me.f_OS = New LogConfigType("OS", Me.f_NO_DESCRIPTION)
            Me.f_OSERROR = New LogConfigType("OS Error", Me.f_NO_DESCRIPTION)
            Me.f_PAYMENT = New LogConfigType("Payment", Me.f_NO_DESCRIPTION)
            Me.f_PAYMENTERROR = New LogConfigType("Payment Error", Me.f_NO_DESCRIPTION)
            Me.f_PRELOADER = New LogConfigType("PreLoader", Me.f_NO_DESCRIPTION)
            Me.f_PRELOADERERROR = New LogConfigType("PreLoader Error", Me.f_NO_DESCRIPTION)
            Me.f_PRODUCTSEARCHLOGGING = New LogConfigType("Product Search Logging", Me.f_NO_DESCRIPTION)
            Me.f_PRODUCTSEARCHLOGGINGERROR = New LogConfigType("Product Search Logging Error", Me.f_NO_DESCRIPTION)
            Me.f_SERVLET = New LogConfigType("Servlet", Me.f_NO_DESCRIPTION)
            Me.f_SERVLETERROR = New LogConfigType("Servlet Error", Me.f_NO_DESCRIPTION)
            Me.f_SHIPPINGERROR = New LogConfigType("Shipping Error", Me.f_NO_DESCRIPTION)
            Me.f_SQLLOGGINGERROR = New LogConfigType("SQL Error", Me.f_NO_DESCRIPTION)
            Me.f_SQLLOGGING = New LogConfigType("SQL Logging", Me.f_NO_DESCRIPTION)
            Me.f_SQLTAGS = New LogConfigType("SQL Tag Logging", Me.f_NO_DESCRIPTION)
            Me.f_SQLTAGSERROR = New LogConfigType("SQL Tag Error", Me.f_NO_DESCRIPTION)
            Me.f_STYLE = New LogConfigType("Style", Me.f_NO_DESCRIPTION)
            Me.f_STYLEERROR = New LogConfigType("Style Error", Me.f_NO_DESCRIPTION)
            Me.f_TAGHELPER = New LogConfigType("Tag Helper", Me.f_NO_DESCRIPTION)
            Me.f_TAGHELPERERROR = New LogConfigType("Tag Helper Error", Me.f_NO_DESCRIPTION)
            Me.f_TAGHELPERFACTORY = New LogConfigType("Tag Helper Factory", Me.f_NO_DESCRIPTION)
            Me.f_TAGHELPERFACTORYERROR = New LogConfigType("Tag Helper Factory Error", Me.f_NO_DESCRIPTION)
            Me.f_TAX = New LogConfigType("Tax", Me.f_NO_DESCRIPTION)
            Me.f_TAXERROR = New LogConfigType("Tax Error", Me.f_NO_DESCRIPTION)
            Me.f_VALIDATION = New LogConfigType("Validation", Me.f_NO_DESCRIPTION)
            Me.f_VALIDATIONERROR = New LogConfigType("Validation Error", Me.f_NO_DESCRIPTION)
            Me.f_VIEW = New LogConfigType("View", Me.f_NO_DESCRIPTION)
            Me.f_VIEWERROR = New LogConfigType("View Error", Me.f_NO_DESCRIPTION)
            Me.f_VIEWFACTORYERROR = New LogConfigType("View Factory Error", Me.f_NO_DESCRIPTION)
            Me.f_WORKFLOW = New LogConfigType("Workflow", Me.f_NO_DESCRIPTION)
            Me.f_WORKFLOWERROR = New LogConfigType("Workflow Error", Me.f_NO_DESCRIPTION)
            Me.f_XMLLOGGING = New LogConfigType("XML Logging", Me.f_NO_DESCRIPTION)
            Me.f_XMLLOGGINGERROR = New LogConfigType("XML Logging Error", Me.f_NO_DESCRIPTION)
            Me.f_XSLLOGGING = New LogConfigType("XSL Logging", Me.f_NO_DESCRIPTION)
            Me.f_XSLLOGGINGERROR = New LogConfigType("XSL Logging Error", Me.f_NO_DESCRIPTION)
            Me.f_REPLACE = New LogConfigType("Replace", Me.f_NO_DESCRIPTION)
            Me.f_REPLACE_INFO = New LogConfigType("Replace Info", Me.f_NO_DESCRIPTION)
            Me.f_REPLACEERROR = New LogConfigType("Replace Error", Me.f_NO_DESCRIPTION)
            Me.f_SQLLOGGINGPOOL = New LogConfigType("SQL Pool", Me.f_NO_DESCRIPTION)
            Me.f_SQLLOGGINGPOOLERROR = New LogConfigType("SQL Pool Error", Me.f_NO_DESCRIPTION)
            Me.f_STATICPAGEGENERATIONLOGGING = New LogConfigType("Static Page Generation Logging", Me.f_NO_DESCRIPTION)
            Me.f_STATICPAGEGENERATIONLOGGINGERROR = New LogConfigType("Static Page Generation Logging Error", Me.f_NO_DESCRIPTION)
        End Sub
    

        Public Shared Overloads Function getInstance() As LogConfigTypeFactory
        Return LogConfigTypeFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogConfigTypeFactory()
        PreLogUtil.put("FreeBlisket", Me, CommonStrings.getInstance().f_CONSTRUCTOR)
        End Sub
    End Class

End Namespace

