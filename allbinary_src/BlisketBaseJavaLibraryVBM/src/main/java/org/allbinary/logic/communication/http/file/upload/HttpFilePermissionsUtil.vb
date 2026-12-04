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

    Public Class HttpFilePermissionsUtil
        Public Shared f_instance As HttpFilePermissionsUtil

        Shared Sub New()
            HttpFilePermissionsUtil.f_instance = New HttpFilePermissionsUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As HttpFilePermissionsUtil
        Return HttpFilePermissionsUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub create(ByVal path As AbPath)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(path)
        If Not (file_.isFile()) Then
            file_.createNewFile()
        End If
        End Sub
    End Class

End Namespace

