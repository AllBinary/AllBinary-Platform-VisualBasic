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

    Public Class AbFileInputStream
        Inherits FileInputStream
    

        Public Sub New(ByVal name As String)
            MyBase.New(name)
        
        End Sub
    

        Public Shared Overloads Function createFromAbFile(ByVal file_ As AbFile) As AbFileInputStream
        Return New AbFileInputStream(AbFileNativeUtil.[get](file_).getPath())
        End Function
    

        Public Shared Overloads Function createFromFile(ByVal file_ As File) As AbFileInputStream
        Return New AbFileInputStream(file_.getPath())
        End Function
    End Class

End Namespace

