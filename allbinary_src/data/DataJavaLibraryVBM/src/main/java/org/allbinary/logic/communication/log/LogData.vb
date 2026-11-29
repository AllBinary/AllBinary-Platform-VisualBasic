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

    Public Class LogData
        Public f_MAX As Long
        Public f_extension As String
        Public f_backupFileExt As String
        Public f_ALLBINARY As String
        Public f_NAME As String
        Public f_DESCRIPTION As String

        Public Sub New()
            Me.jfields_LogData()
        End Sub

        Private Sub jfields_LogData()
            Me.f_MAX = 5000000
            Me.f_extension = "log"
            Me.f_backupFileExt = JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & "bak" & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & "txt"
            Me.f_ALLBINARY = "allbinary"
            Me.f_NAME = "LOG_NAME"
            Me.f_DESCRIPTION = "LOG_DESCRIPTION"
        End Sub
    End Class

End Namespace

