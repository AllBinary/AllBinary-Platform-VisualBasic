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
    

        Public Overridable Overloads Function getInstance(ByVal layerInterface As AllBinaryLayer, ByVal healthInterface As Health, ByVal location As Integer, ByVal direction As Integer) As HealthBar
        If OpenGLFeatureUtil.getInstance().isAnyThreed() Then
            Dim featuredAnimationInterfaceFactoryInterfaceFactory As FeaturedAnimationInterfaceFactoryInterfaceFactory = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance()
            Dim healthBarAnimationInterfaceFactory As HealthBarAnimationInterfaceFactory = CType(featuredAnimationInterfaceFactoryInterfaceFactory.[get](Health.f_NAME), HealthBarAnimationInterfaceFactory)
            Return New HealthBar(layerInterface, healthInterface, healthBarAnimationInterfaceFactory.getInstanceByLocation(layerInterface, location), direction)
        Else
            Return New HealthBar(layerInterface, healthInterface, New HealthBarTwodAnimation(layerInterface, location), direction)
        End If
        End Function
    End Class

End Namespace

