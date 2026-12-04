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

    Public Class AbResponseHandler
        Public f_logUtil As LogUtil

        Private Sub jfields_AbResponseHandler()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_AbResponseHandler()
        End Sub
    

        Public Shared Overloads Sub sendJspTagRedirect(ByVal pageContext As PageContext, ByVal e As JException)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                logUtil_.put("Jsp Tag Exception", "AbResponseHandler", "sendJspRedirect()", e)
            End If
            AbResponseHandler.sendRedirect(pageContext, FREEBLISKET_PATH_GLOBALS.getInstance().f_ERRORPAGE)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e2 As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                logUtil_.put("Exception in Redirect Handling", "AbResponseHandler", "sendJspRedirect", e)
            End If
            Throw JR.toThrow(New JspTagException())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub sendServletRedirect(ByVal pageContext As PageContext, ByVal e As JException)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                logUtil_.put("Jsp Tag Exception", "AbResponseHandler", "sendJspRedirect()", e)
            End If
            AbResponseHandler.sendRedirect(pageContext, FREEBLISKET_PATH_GLOBALS.getInstance().f_ERRORPAGE)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e2 As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                logUtil_.put("Exception in Redirect Handling", "AbResponseHandler", "sendJspRedirect", e)
            End If
            Throw JR.toThrow(New ServletException())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub sendJspTagLicensingRedirect(ByVal pageContext As PageContext, ByVal e As JException)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                logUtil_.put("Licensing Exception", "AbResponseHandler", "sendJspTagLicensingRedirect()", e)
            End If
            AbResponseHandler.sendRedirect(pageContext, FREEBLISKET_PATH_GLOBALS.getInstance().f_LICENSEERRORPAGE)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e2 As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                logUtil_.put("Exception in Redirect Handling", "AbResponseHandler", "sendJspTagLicensingRedirect", e)
            End If
            Throw JR.toThrow(New JspTagException())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub sendServletLicensingRedirect(ByVal pageContext As PageContext, ByVal e As JException)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                logUtil_.put("Licensing Exception", "AbResponseHandler", "sendServletLicensingRedirect()", e)
            End If
            AbResponseHandler.sendRedirect(pageContext, FREEBLISKET_PATH_GLOBALS.getInstance().f_LICENSEERRORPAGE)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e2 As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                logUtil_.put("Exception in Redirect Handling", "AbResponseHandler", "sendServletLicensingRedirect", e)
            End If
            Throw JR.toThrow(New ServletException())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub sendRedirect(ByVal pageContext As PageContext, ByVal page As String)
        Dim request As HttpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
        Dim response As HttpServletResponse = CType(pageContext.getResponse(), HttpServletResponse)
        Dim requestDispatcher As RequestDispatcher = request.getRequestDispatcher(page)
        If response.isCommitted() Then
            response.sendRedirect(page)
        Else
            Try
                requestDispatcher.forward(request, response)
            Catch jex5 As System.Exception
                Dim jt5 As Object = JR.throwable(jex5)
                If TypeOf jt5 Is JException Then
                    Dim e As JException = jt5
                pageContext.getOut().print("Error: " & JR.str(page))
                Else
                    Throw
                End If
            End Try
        End If
        End Sub
    End Class

End Namespace

