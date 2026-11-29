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

    Public Class OpenGLImageSpecificFactory
        Public f_imageFactory As OpenGLImageFactory
        Public f_updating As Boolean
        Public Shared f_instance As OpenGLImageSpecificFactory

        Shared Sub New()
            OpenGLImageSpecificFactory.f_instance = New OpenGLImageSpecificFactory()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLImageSpecificFactory()
        End Sub

        Private Sub jfields_OpenGLImageSpecificFactory()
            Me.f_imageFactory = OpenGLImageFactory.f_NULL_OPENGL_IMAGE_FACTORY
            Me.f_updating = False
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLImageSpecificFactory
        Return OpenGLImageSpecificFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setImageFactory(ByVal imageFactory As OpenGLImageFactory)
        Me.f_imageFactory = imageFactory
        PreLogUtil.put(JR.toString(New StringMaker().append("Selected Image Factory: ").append(StringUtil.getInstance().toString(Me.f_imageFactory))), Me, "setImageFactory")
        End Sub
    

        Public Overridable Overloads Function getImageFactory() As OpenGLImageFactory
        Return Me.f_imageFactory
        End Function
    End Class

End Namespace

