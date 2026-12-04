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

    Public Class HealLayerCircularStaticPool
        Inherits AllBinaryLayerCircularPool
    

        Public Sub New(ByVal allbinaryLayerFactoryInterface_ As AllBinaryLayerFactoryInterface, ByVal total As Integer)
        MyBase.initAllBinaryLayerCircularPool(allbinaryLayerFactoryInterface_, total)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal sourceLayerInterface As AllBinaryLayer)
        Dim healLayer_ As HealLayer = CType(Me.getNextInstance(), HealLayer)
        Dim healthInterfaceCompositeInterface_ As HealthInterfaceCompositeInterface = CType(sourceLayerInterface, HealthInterfaceCompositeInterface)
        Dim healthInterface_ As HealthInterface = healthInterfaceCompositeInterface_.getHealthInterface()
        healLayer_.visit(healthInterface_)
        End Sub
    End Class

End Namespace

