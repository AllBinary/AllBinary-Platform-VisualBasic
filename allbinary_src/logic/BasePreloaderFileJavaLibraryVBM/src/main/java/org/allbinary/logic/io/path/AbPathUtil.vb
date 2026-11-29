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

    Public Class AbPathUtil
        Public f_NO_ABPATH As AbPath
        Public Shared f_instance As AbPathUtil

        Shared Sub New()
            AbPathUtil.f_instance = New AbPathUtil()
        End Sub

        Public Sub New()
            Me.jfields_AbPathUtil()
        End Sub

        Private Sub jfields_AbPathUtil()
            Me.f_NO_ABPATH = AbPath.createAbPath()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbPathUtil
        Return AbPathUtil.f_instance
        End Function
    End Class

End Namespace

