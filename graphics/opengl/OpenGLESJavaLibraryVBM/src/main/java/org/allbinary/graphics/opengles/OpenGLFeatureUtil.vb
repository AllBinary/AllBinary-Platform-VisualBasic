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

    Public Class OpenGLFeatureUtil
        Public f_anyThreed As Boolean
        Public Shared f_instance As OpenGLFeatureUtil

        Shared Sub New()
            OpenGLFeatureUtil.f_instance = New OpenGLFeatureUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLFeatureUtil
        Return OpenGLFeatureUtil.f_instance
        End Function
    

        Public Sub New()
        Dim openGLConfiguration_ As OpenGLConfiguration = OpenGLConfiguration.getInstance()
        Dim features_ As Features = Features.getInstance()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        Me.f_anyThreed = openGLConfiguration_.isOpenGL() AndAlso (features_.isFeature(openGLFeatureFactory_.f_OPENGL_2D_AND_3D) OrElse features_.isFeature(openGLFeatureFactory_.f_OPENGL_3D))
        End Sub
    

        Public Overridable Overloads Function isAnyThreed() As Boolean
        Return Me.f_anyThreed
        End Function
    End Class

End Namespace

