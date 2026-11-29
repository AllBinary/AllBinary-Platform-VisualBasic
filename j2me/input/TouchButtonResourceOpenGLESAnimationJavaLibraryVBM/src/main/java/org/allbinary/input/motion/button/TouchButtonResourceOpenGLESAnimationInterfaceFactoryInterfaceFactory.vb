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

    Public Class TouchButtonResourceOpenGLESAnimationInterfaceFactoryInterfaceFactory
        Inherits TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory
    

        Public Sub New()
            MyBase.New("OpenGL TouchButton Animations")
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal level As Integer)
        MyBase.initImageCache(OpenGLImageCacheFactory.getInstance(), level)
        End Sub
    

        Public Overloads Overrides Function isFeature() As Boolean
        If Features.getInstance().isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

