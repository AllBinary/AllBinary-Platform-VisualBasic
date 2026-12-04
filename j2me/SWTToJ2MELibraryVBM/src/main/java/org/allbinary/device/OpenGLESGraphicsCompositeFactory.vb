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

    Public Class OpenGLESGraphicsCompositeFactory
        Public f_openGLESGraphicsFactory As OpenGLESGraphicsFactory
        Public Shared f_instance As OpenGLESGraphicsCompositeFactory

        Shared Sub New()
            OpenGLESGraphicsCompositeFactory.f_instance = New OpenGLESGraphicsCompositeFactory()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLESGraphicsCompositeFactory()
        End Sub

        Private Sub jfields_OpenGLESGraphicsCompositeFactory()
            Me.f_openGLESGraphicsFactory = New OpenGLESGraphicsFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESGraphicsCompositeFactory
        Return OpenGLESGraphicsCompositeFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub [set](ByVal openGLESGraphicsFactory_ As OpenGLESGraphicsFactory)
        Me.f_openGLESGraphicsFactory = openGLESGraphicsFactory_
        End Sub
    

        Public Overridable Overloads Function [get]() As OpenGLESGraphicsFactory
        Return Me.f_openGLESGraphicsFactory
        End Function
    End Class

End Namespace

