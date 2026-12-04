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

    Public Class AbFileOutputStream
        Inherits FileOutputStream
    

        Public Shared Overloads Function createFromAbFile(ByVal file_ As AbFile) As AbFileOutputStream
        Return New AbFileOutputStream(file_.getPath(), False)
        End Function
    

        Public Shared Overloads Function createFromAbFileAppend(ByVal file_ As AbFile, ByVal append As Boolean) As AbFileOutputStream
        Return New AbFileOutputStream(file_.getPath(), append)
        End Function
    

        Public Shared Overloads Function createFromFilePath(ByVal name As String) As AbFileOutputStream
        Return New AbFileOutputStream(name, False)
        End Function
    

        Public Shared Overloads Function createFromFilePathAppend(ByVal name As String, ByVal append As Boolean) As AbFileOutputStream
        Return New AbFileOutputStream(name, append)
        End Function
    

        Public Sub New(ByVal name As String, ByVal append As Boolean)
            MyBase.New(name, append)
        
        End Sub
    End Class

End Namespace

