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

    Public Class BufferedIOUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub copy(ByVal backupFile As AbFile, ByVal backupFileBak As AbFile)
        Dim line As String = StringUtil.getInstance().f_EMPTY_STRING
        Dim tmpOut As BufferedWriter = New BufferedWriter(New FileWriter(AbFileNativeUtil.[get](backupFileBak)))
        Dim tmpIn As BufferedReader = New BufferedReader(New FileReader(AbFileNativeUtil.[get](backupFile)))
        Do While tmpIn.ready()
            line = tmpIn.readLine()
            tmpOut.write(line, 0, JString.length(line))
            tmpOut.newLine()
        jcontinue1:
        Loop
        jbreak1:
        tmpOut.flush()
        End Sub
    End Class

End Namespace

