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

    Public Class AuthenticationHelperUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As AuthenticationHelperUtil

        Shared Sub New()
            AuthenticationHelperUtil.f_instance = New AuthenticationHelperUtil()
        End Sub

        Public Sub New()
            Me.jfields_AuthenticationHelperUtil()
        End Sub

        Private Sub jfields_AuthenticationHelperUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AuthenticationHelperUtil
        Return AuthenticationHelperUtil.f_instance
        End Function
    

        Public Overloads Function isAuthorized(ByVal authenticationHelper_ As AuthenticationHelper, ByVal filePath As String) As Boolean
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(filePath), Me, "isAuthorized()")
        End If
        Dim endIndex As Integer = HttpRequestUtil.getInstance().getLastSeparatorIndex(filePath)
        Dim fullPath As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(JString.substring(filePath, 0, endIndex)), StringUtil.getInstance().f_EMPTY_STRING)
        Dim downloadFilePermissions As HttpFilePermissions = New HttpFilePermissions(fullPath)
        Dim userRoles As BasicArrayList = downloadFilePermissions.getUserRoles()
        Dim userRole_ As UserRole = authenticationHelper_.getRole()
        Dim basicUserRole_ As BasicUserRole = userRole_.getBasicUserRole()
        If userRoles.contains(basicUserRole_) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Authorized", Me, "isAuthorized()")
            End If
            Return True
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Not Authorized: " & JR.str(JR.toString(basicUserRole_)), Me, "isAuthorized()")
            End If
            Return False
        End If
        End Function
    End Class

End Namespace

