' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class OpenGLESImageExclusionUtil
        Public f_list As BasicArrayList
        Public Shared f_instance As OpenGLESImageExclusionUtil

        Shared Sub New()
            OpenGLESImageExclusionUtil.f_instance = New OpenGLESImageExclusionUtil()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLESImageExclusionUtil()
        End Sub

        Private Sub jfields_OpenGLESImageExclusionUtil()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESImageExclusionUtil
        Return OpenGLESImageExclusionUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isCustomScaling(ByVal image_ As Image) As Boolean
        Return False
        End Function
    End Class

End Namespace

