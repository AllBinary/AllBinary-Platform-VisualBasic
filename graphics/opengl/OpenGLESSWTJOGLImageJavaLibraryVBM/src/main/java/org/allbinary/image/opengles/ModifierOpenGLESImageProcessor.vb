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

    Public Class ModifierOpenGLESImageProcessor
        Inherits OpenGLESImageProcessor
        Public Shared f_instanceC As ModifierOpenGLESImageProcessor

        Shared Sub New()
            ModifierOpenGLESImageProcessor.f_instanceC = New ModifierOpenGLESImageProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ModifierOpenGLESImageProcessor
        Return ModifierOpenGLESImageProcessor.f_instanceC
        End Function
    

        Public Overloads Overrides Sub colorMask(ByVal gl_ As GL10, ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        gl_.glColor4f(red, green, blue, alpha)
        End Sub
    End Class

End Namespace

