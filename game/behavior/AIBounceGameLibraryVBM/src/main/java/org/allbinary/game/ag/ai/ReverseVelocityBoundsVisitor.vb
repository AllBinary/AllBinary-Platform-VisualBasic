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

    Public Class ReverseVelocityBoundsVisitor
        Implements BoundsVisitorInterface
        Public f_logUtil As LogUtil
        Public f_velocityInterface As VelocityInterface
        Public f_layerInterface As LayerInterface

        Private Sub jfields_ReverseVelocityBoundsVisitor()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal layerInterface_ As LayerInterface)
            Me.jfields_ReverseVelocityBoundsVisitor()
        Me.f_layerInterface = layerInterface_
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = CType(layerInterface_, VelocityInterfaceCompositeInterface)
        Me.f_velocityInterface = CType(velocityInterfaceCompositeInterface_.getVelocityProperties(), VelocityInterface)
        End Sub
    

        Public Overridable Overloads Function getX() As Integer
        Return Me.f_layerInterface.getXP()
        End Function
    

        Public Overridable Overloads Function getY() As Integer
        Return Me.f_layerInterface.getYP()
        End Function
    

        Public Overridable Overloads Sub minX()
        If Me.f_velocityInterface.getVelocityXBasicDecimalP().getUnscaled() < 0 Then
        Me.f_velocityInterface.getVelocityXBasicDecimalP().multiplyint(-1)
        End If
        End Sub
    

        Public Overridable Overloads Sub maxX()
        If Me.f_velocityInterface.getVelocityXBasicDecimalP().getUnscaled() > 0 Then
        Me.f_velocityInterface.getVelocityXBasicDecimalP().multiplyint(-1)
        End If
        End Sub
    

        Public Overridable Overloads Sub minY()
        If Me.f_velocityInterface.getVelocityYBasicDecimalP().getUnscaled() < 0 Then
        Me.f_velocityInterface.getVelocityYBasicDecimalP().multiplyint(-1)
        End If
        End Sub
    

        Public Overridable Overloads Sub maxY()
        If Me.f_velocityInterface.getVelocityYBasicDecimalP().getUnscaled() > 0 Then
        Me.f_velocityInterface.getVelocityYBasicDecimalP().multiplyint(-1)
        End If
        End Sub

        Private Function jimpl_BoundsVisitorInterface_getX_1() As Integer Implements BoundsVisitorInterface.getX
            Return Me.getX()
        End Function

        Private Function jimpl_BoundsVisitorInterface_getY_2() As Integer Implements BoundsVisitorInterface.getY
            Return Me.getY()
        End Function

        Private Sub jimpl_BoundsVisitorInterface_maxX_3() Implements BoundsVisitorInterface.maxX
            Me.maxX()
        End Sub

        Private Sub jimpl_BoundsVisitorInterface_maxY_4() Implements BoundsVisitorInterface.maxY
            Me.maxY()
        End Sub

        Private Sub jimpl_BoundsVisitorInterface_minX_5() Implements BoundsVisitorInterface.minX
            Me.minX()
        End Sub

        Private Sub jimpl_BoundsVisitorInterface_minY_6() Implements BoundsVisitorInterface.minY
            Me.minY()
        End Sub
    End Class

End Namespace

