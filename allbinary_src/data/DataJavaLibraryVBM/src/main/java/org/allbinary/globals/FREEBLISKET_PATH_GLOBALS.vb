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

    Public Class FREEBLISKET_PATH_GLOBALS
        Public f_INSTALLPATH As String
        Public f_XSLPATH As String
        Public f_TEMPLATEPATH As String
        Public f_STYLEPATH As String
        Public f_THEMEPATH As String
        Public f_DBINITPATH As String
        Public f_LINEDATAPATH As String
        Public f_CONFIGURATIONPATH As String
        Public f_USERCONFIGURATIONPATH As String
        Public f_CONTEXTCONFIGURATIONPATH As String
        Public f_LICENSEERRORPAGE As String
        Public f_ERRORPAGE As String
        Public Shared f_instance As FREEBLISKET_PATH_GLOBALS

        Shared Sub New()
            FREEBLISKET_PATH_GLOBALS.f_instance = New FREEBLISKET_PATH_GLOBALS()
        End Sub

        Private Sub jfields_FREEBLISKET_PATH_GLOBALS()
            Me.f_TEMPLATEPATH = "template" & JR.str(AbPathData.getInstance().f_SEPARATOR)
            Me.f_STYLEPATH = JR.str(Me.f_TEMPLATEPATH) & "style" & JR.str(AbPathData.getInstance().f_SEPARATOR)
            Me.f_THEMEPATH = JR.str(Me.f_STYLEPATH) & "theme" & JR.str(AbPathData.getInstance().f_SEPARATOR)
            Me.f_DBINITPATH = JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH) & "db" & JR.str(AbPathData.getInstance().f_SEPARATOR)
            Me.f_LINEDATAPATH = JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH) & "lineData" & JR.str(AbPathData.getInstance().f_SEPARATOR)
            Me.f_LICENSEERRORPAGE = "LicensingError.jsp"
            Me.f_ERRORPAGE = "Error.jsp"
        End Sub
    

        Public Shared Overloads Function getInstance() As FREEBLISKET_PATH_GLOBALS
        Return FREEBLISKET_PATH_GLOBALS.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FREEBLISKET_PATH_GLOBALS()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("install")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_INSTALLPATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(PATH_GLOBALS.getInstance().f_INIT_PATH)
        stringBuffer.append("views")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_XSLPATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_XSLPATH)
        stringBuffer.append("configuration")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_CONFIGURATIONPATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_CONFIGURATIONPATH)
        stringBuffer.append("user")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_USERCONFIGURATIONPATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_CONFIGURATIONPATH)
        stringBuffer.append("context")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_CONTEXTCONFIGURATIONPATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        End Sub
    End Class

End Namespace

