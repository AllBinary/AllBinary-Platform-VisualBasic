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
        Public f_EXCLUSION As String
        Public f_list As BasicArrayList
        Public Shared f_instance As OpenGLESImageExclusionUtil

        Shared Sub New()
            OpenGLESImageExclusionUtil.f_instance = New OpenGLESImageExclusionUtil()
        End Sub

        Private Sub jfields_OpenGLESImageExclusionUtil()
            Me.f_EXCLUSION = "font"
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESImageExclusionUtil
        Return OpenGLESImageExclusionUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLESImageExclusionUtil()
        End Sub
    

        Public Overridable Overloads Function isCustomScaling(ByVal image_ As Image) As Boolean
        Dim imageName As String = image_.getName()
        Dim isNormalScaling As Boolean = (Me.f_list.size() = 0) OrElse JString.startsWith(imageName, Me.f_EXCLUSION)
        If isNormalScaling Then
            Return False
        Else
            Dim size As Integer = Me.f_list.size()
            Dim name As String = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                name = CType(Me.f_list.[get](index), String)
                If JString.startsWith(imageName, name) Then
                    isNormalScaling = True
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        If isNormalScaling Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

