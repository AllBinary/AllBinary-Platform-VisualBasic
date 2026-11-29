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

    Public Class HttpFilePermissions
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_file As AbFile
        Public f_userRoles As BasicArrayList

        Private Sub jfields_HttpFilePermissions()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_userRoles = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal fullPath As AbPath)
            Me.jfields_HttpFilePermissions()
        Me.f_file = AbFile.createAbFileFromAbPath(New AbPath(fullPath.toFileSystemString(), FileUploadData.getInstance().f_FILE))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
            Me.f_logUtil.putF("Loading Privileges: " & JR.str(fullPath.toFileSystemString()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        If Me.isFile() Then
            Me.f_userRoles.add(BasicUserRoleFactory.getInstance().f_ADMINISTRATOR)
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
            Me.f_logUtil.putF("User Roles: " & JR.str(Me.f_userRoles), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function isFile() As Boolean
        Return Me.f_file.isFile()
        End Function
    

        Public Overridable Overloads Function getUserRoles() As BasicArrayList
        Return Me.f_userRoles
        End Function
    End Class

End Namespace

