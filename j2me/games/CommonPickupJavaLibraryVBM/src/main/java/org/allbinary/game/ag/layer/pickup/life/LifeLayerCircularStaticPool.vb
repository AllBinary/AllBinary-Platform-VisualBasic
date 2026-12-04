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

    Public Class LifeLayerCircularStaticPool
        Inherits AllBinaryLayerCircularPool
    

        Public Sub New(ByVal allbinaryLayerFactoryInterface_ As AllBinaryLayerFactoryInterface, ByVal total As Integer)
        MyBase.initAllBinaryLayerCircularPool(allbinaryLayerFactoryInterface_, total)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal sourceLayerInterface As AllBinaryLayer)
        Dim lifeLayer_ As LifeLayer = CType(Me.getNextInstance(), LifeLayer)
        Dim lifeInterfaceCompositeInterface_ As LifeInterfaceCompositeInterface = CType(sourceLayerInterface, LifeInterfaceCompositeInterface)
        Dim lifeInterface_ As Life = lifeInterfaceCompositeInterface_.getLifeInterface()
        lifeLayer_.visit(lifeInterface_)
        End Sub
    End Class

End Namespace

