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

    Public Class PATH_GLOBALS
        Public f_DATA_PATH As String
        Public f_INIT_PATH As String
        Public f_VIEWS_PATH As String
        Public f_LOG_PATH As String
        Public f_BACKUP_PATH As String
        Public Shared f_instance As PATH_GLOBALS

        Shared Sub New()
            PATH_GLOBALS.f_instance = New PATH_GLOBALS()
        End Sub
    

        Public Shared Overloads Function getInstance() As PATH_GLOBALS
        Return PATH_GLOBALS.f_instance
        End Function
    

        Public Sub New()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim abPathData_ As AbPathData = AbPathData.getInstance()
        stringBuffer.append("data")
        stringBuffer.append(abPathData_.f_SEPARATOR)
        Me.f_DATA_PATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_DATA_PATH)
        stringBuffer.append(CommonStrings.getInstance().f_INIT)
        stringBuffer.append(abPathData_.f_SEPARATOR)
        Me.f_INIT_PATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_DATA_PATH)
        stringBuffer.append("log")
        stringBuffer.append(abPathData_.f_SEPARATOR)
        Me.f_LOG_PATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_DATA_PATH)
        stringBuffer.append("backup")
        stringBuffer.append(abPathData_.f_SEPARATOR)
        Me.f_BACKUP_PATH = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_INIT_PATH)
        stringBuffer.append("views")
        stringBuffer.append(abPathData_.f_SEPARATOR)
        Me.f_VIEWS_PATH = JR.toString(stringBuffer)
        End Sub
    End Class

End Namespace

