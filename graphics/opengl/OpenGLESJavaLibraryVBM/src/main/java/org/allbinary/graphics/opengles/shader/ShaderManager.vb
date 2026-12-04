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

    Public Class ShaderManager
        Public f_commonStrings As CommonStrings
        Public f_LOAD_SHADER As String
        Public f___VERSION__ As String
        Public f_GL_VERTEX_SHADER As Integer
        Public f_GL_FRAGMENT_SHADER As Integer
        Public Shared f_instance As ShaderManager

        Shared Sub New()
            ShaderManager.f_instance = New ShaderManager(-1, -1)
        End Sub

        Private Sub jfields_ShaderManager()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_LOAD_SHADER = "loadShader"
            Me.f___VERSION__ = "__VERSION__"
        End Sub
    

        Public Shared Overloads Function getInstance() As ShaderManager
        Return ShaderManager.f_instance
        End Function
    

        Public Sub New(ByVal GL_VERTEX_SHADER As Integer, ByVal GL_FRAGMENT_SHADER As Integer)
            Me.jfields_ShaderManager()
        Me.f_GL_VERTEX_SHADER = GL_VERTEX_SHADER
        Me.f_GL_FRAGMENT_SHADER = GL_FRAGMENT_SHADER
        End Sub
    

        Public Overridable Overloads Function load(ByVal gl_ As GL10, ByVal resource As String, ByVal shaderAsStringArray As String(), ByVal shaderType As Integer) As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function loadShader(ByVal gl_ As GL10, ByVal resource As String, ByVal stringList As BasicArrayList, ByVal shaderType As Integer) As Integer
        Return -1
        End Function
    End Class

End Namespace

