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

    Public Class HealthBarFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal layerInterface_ As AllBinaryLayer, ByVal healthInterface_ As Health, ByVal location As Integer, ByVal direction As Integer) As HealthBar
        If OpenGLFeatureUtil.getInstance().isAnyThreed() Then
            Dim featuredAnimationInterfaceFactoryInterfaceFactory_ As FeaturedAnimationInterfaceFactoryInterfaceFactory = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance()
            Dim healthBarAnimationInterfaceFactory_ As HealthBarAnimationInterfaceFactory = CType(featuredAnimationInterfaceFactoryInterfaceFactory_.[get](Health.f_NAME), HealthBarAnimationInterfaceFactory)
            Return New HealthBar(layerInterface_, healthInterface_, healthBarAnimationInterfaceFactory_.getInstanceByLocation(layerInterface_, location), direction)
        Else
            Return New HealthBar(layerInterface_, healthInterface_, New HealthBarTwodAnimation(layerInterface_, location), direction)
        End If
        End Function
    End Class

End Namespace

