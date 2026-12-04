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

    Public Class BaseAnimationInterfaceFactoryInterfaceComposite
        Implements AnimationInterfaceFactoryInterface
        Public f_basicAnimationInterfaceFactoryInterfaceArray As BasicAnimationInterfaceFactoryInterface()
    

        Public Sub New(ByVal basicAnimationInterfaceFactoryInterfaceArray As BasicAnimationInterfaceFactoryInterface())
        Me.f_basicAnimationInterfaceFactoryInterfaceArray = basicAnimationInterfaceFactoryInterfaceArray
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return NullAnimationFactory.getFactoryInstance().getInstance(0)
        End Function
    

        Public Overridable Overloads Function getBasicAnimationInterfaceFactoryInterfaceArray() As BasicAnimationInterfaceFactoryInterface()
        Return Me.f_basicAnimationInterfaceFactoryInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setBasicAnimationInterfaceFactoryInterfaceArray(ByVal basicAnimationInterfaceFactoryInterfaceArray As BasicAnimationInterfaceFactoryInterface())
        Me.f_basicAnimationInterfaceFactoryInterfaceArray = basicAnimationInterfaceFactoryInterfaceArray
        End Sub
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

