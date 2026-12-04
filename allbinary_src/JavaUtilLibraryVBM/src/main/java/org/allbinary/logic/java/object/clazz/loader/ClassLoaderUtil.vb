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

    Public Class ClassLoaderUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getName(ByVal anyType As Object) As String
        Dim classLoader_ As ClassLoader = ClassLoader.getSystemClassLoader()
        If classLoader_ IsNot Nothing Then
            Return "ClassLoader: " & JR.str(JR.getClass(classLoader_))
        End If
        Throw JR.toThrow(New JException("Unable to get ClassLoader"))
        End Function
    End Class

End Namespace

