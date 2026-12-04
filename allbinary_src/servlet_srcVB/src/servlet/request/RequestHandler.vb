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

    Public Class RequestHandler
        Inherits HttpServlet
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_RequestHandler()
        End Sub

        Private Sub jfields_RequestHandler()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal config As ServletConfig)
        MyBase.init(config)
        End Sub
    

        Public Overridable Overloads Sub destroy()
        End Sub
    

        Public Overridable Overloads Sub processRequest(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Try
            response.setContentType("text/html")
            Dim out As PrintWriter = response.getWriter()
            Dim workflowInterface_ As WorkFlowInterface = RequestWorkFlowFactory.getInstance(CType(request, ServletRequest), CType(response, ServletResponse), Me.getServletConfig(), Me.getServletContext())
            If workflowInterface_ IsNot Nothing Then
                out.print(workflowInterface_.process())
            End If
            out.flush()
            out.close()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SERVLETERROR) Then
                Me.f_logUtil.put("Servlet LicensingException", Me, "processRequest()", e)
            End If
            response.sendRedirect(Me.f_abcs.f_globals.f_URLGLOBALS.f_LICENSEERRORPAGE)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SERVLETERROR) Then
                Me.f_logUtil.put("Servlet Exception", Me, "processRequest()", e)
            End If
            response.sendRedirect(Me.f_abcs.f_globals.f_URLGLOBALS.f_ERRORPAGE)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub doGet(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Me.processRequest(request, response)
        End Sub
    

        Public Overridable Overloads Sub doPost(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Me.processRequest(request, response)
        End Sub
    

        Public Overridable Overloads Function getServletInfo() As String
        Return "WorkFlow Request Handler"
        End Function
    End Class

End Namespace

