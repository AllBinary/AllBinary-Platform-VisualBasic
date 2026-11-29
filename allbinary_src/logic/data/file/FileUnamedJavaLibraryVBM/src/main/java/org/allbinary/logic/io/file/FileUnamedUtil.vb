' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class FileUnamedUtil
        Public f_commonSeps As CommonSeps
        Public Shared f_instance As FileUnamedUtil

        Shared Sub New()
            FileUnamedUtil.f_instance = New FileUnamedUtil()
        End Sub

        Public Sub New()
            Me.jfields_FileUnamedUtil()
        End Sub

        Private Sub jfields_FileUnamedUtil()
            Me.f_commonSeps = CommonSeps.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FileUnamedUtil
        Return FileUnamedUtil.f_instance
        End Function
    

        Public Overridable Overloads Function process(ByVal [string] As String) As String
        Dim simplifiedString As String = JString.toLowerCase([string])
        simplifiedString = JString.replace(simplifiedString, Me.f_commonSeps.f_SPACE, Me.f_commonSeps.f_UNDERSCORE)
        simplifiedString = JString.replace(simplifiedString, Me.f_commonSeps.f_DASH, Me.f_commonSeps.f_UNDERSCORE)
        Return simplifiedString
        End Function
    End Class

End Namespace

