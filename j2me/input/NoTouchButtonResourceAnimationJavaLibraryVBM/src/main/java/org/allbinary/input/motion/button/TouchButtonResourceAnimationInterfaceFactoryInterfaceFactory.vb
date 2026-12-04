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

    Public Class TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory
        Inherits BaseResourceAnimationInterfaceFactoryInterfaceFactory
    

        Public Shared Overloads Function createFactory() As TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory
        Return New TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory("TouchButton Animations")
        End Function
    

        Public Sub New(ByVal name As String)
            MyBase.New(name, StdUtil.getInstance().createHashtable(), StdUtil.getInstance().createHashtable(), StdUtil.getInstance().createHashtable())
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal level As Integer)
        Me.initImageCache(ImageCacheFactory.getInstance(), level)
        End Sub
    

        Public Overloads Overrides Sub initImageCache(ByVal imageCache_ As ImageCache, ByVal level As Integer)
        If Me.isInitialized() Then
            Return
        End If
        MyBase.init(level)
        End Sub
    

        Public Overloads Overrides Function isLoadingLevel(ByVal level As Integer) As Boolean
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If level = resourceLoadingLevelFactory_.f_LOAD_TOUCH.getLevel() Then
            Return True
        Else
            Return MyBase.isLoadingLevel(level)
        End If
        End Function
    

        Public Overloads Overrides Function isFeature() As Boolean
        If Not (Features.getInstance().isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

