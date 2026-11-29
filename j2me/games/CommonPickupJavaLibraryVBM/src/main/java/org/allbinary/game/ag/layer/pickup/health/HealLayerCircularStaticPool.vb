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
    

        Public Sub New(ByVal allbinaryLayerFactoryInterface As AllBinaryLayerFactoryInterface, ByVal total As Integer)
        MyBase.initAllBinaryLayerCircularPool(allbinaryLayerFactoryInterface, total)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal sourceLayerInterface As AllBinaryLayer)
        Dim healLayer As HealLayer = CType(Me.getNextInstance(), HealLayer)
        Dim healthInterfaceCompositeInterface As HealthInterfaceCompositeInterface = CType(sourceLayerInterface, HealthInterfaceCompositeInterface)
        Dim healthInterface As HealthInterface = healthInterfaceCompositeInterface.getHealthInterface()
        healLayer.visit(healthInterface)
        End Sub
    End Class

End Namespace

