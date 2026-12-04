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

    Public Class RequestWorkFlowFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal request As ServletRequest, ByVal response As ServletResponse, ByVal servletConfig As ServletConfig, ByVal servletContext As ServletContext) As WorkFlowInterface
        Dim httpRequest As HttpServletRequest = CType(request, HttpServletRequest)
        Dim requestCommand As String = httpRequest.getPathInfo()
        Dim index As Integer = JString.indexOf(requestCommand, AbPathData.getInstance().f_SEPARATOR)
        Dim storeName As String = JString.substring(requestCommand, 0, index)
        Dim requestName As String = JString.substring(requestCommand, index, JString.length(requestCommand))
        Return WorkFlowEntityFactory.getInstance().create2().[get](requestName, storeName)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap, ByVal pageContext As PageContext) As WorkFlowInterface
        Dim workFlowName As String = CType(pageContext.getRequest().getParameter(WorkFlowData.getInstance().f_NAME), String)
        Dim weblisketSession_ As WeblisketSession = New WeblisketSession(hashMap, pageContext)
        Dim storeName As String = weblisketSession_.getStoreName()
        Return WorkFlowEntityFactory.getInstance().create2().[get](workFlowName, storeName)
        End Function
    End Class

End Namespace

