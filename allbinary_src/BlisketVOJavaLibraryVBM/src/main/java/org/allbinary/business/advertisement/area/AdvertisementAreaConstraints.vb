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

    Public Class AdvertisementAreaConstraints
        Implements AdvertisementAreaConstraintsInterface
        Public f_displayInBrowserContraintsInterface As DisplayInBrowserContraintsInterface
        Public f_twoDimensionConstraintsInterface As TwoDimensionalConstraintInterface
    

        Public Sub New(ByVal document_ As Document)
        Dim node_ As Node = DomSearchHelper.getNode(AdvertisementAreaData.getInstance().f_NAME, document_.getChildNodes())
        Me.f_displayInBrowserContraintsInterface = New DisplayInBrowserContraints(node_)
        Me.f_twoDimensionConstraintsInterface = New TwoDimensionalConstraint(node_)
        End Sub
    

        Public Overridable Overloads Sub setDisplayInBrowserContraints(ByVal displayInBrowserContraintsInterface_ As DisplayInBrowserContraintsInterface)
        Me.f_displayInBrowserContraintsInterface = displayInBrowserContraintsInterface_
        End Sub
    

        Public Overridable Overloads Sub getTwoDimensionContraints(ByVal twoDimensionConstraintsInterface As TwoDimensionalConstraintInterface)
        Me.f_twoDimensionConstraintsInterface = twoDimensionConstraintsInterface
        End Sub
    

        Public Overridable Overloads Function getDisplayInBrowserContraints() As DisplayInBrowserContraintsInterface
        Return Me.f_displayInBrowserContraintsInterface
        End Function
    

        Public Overridable Overloads Function getTwoDimensionContraints() As TwoDimensionalConstraintInterface
        Return Me.f_twoDimensionConstraintsInterface
        End Function

        Private Function jimpl_AdvertisementAreaConstraintsInterface_getDisplayInBrowserContraints_1() As DisplayInBrowserContraintsInterface Implements AdvertisementAreaConstraintsInterface.getDisplayInBrowserContraints
            Return Me.getDisplayInBrowserContraints()
        End Function

        Private Function jimpl_AdvertisementAreaConstraintsInterface_getTwoDimensionContraints_2() As TwoDimensionalConstraintInterface Implements AdvertisementAreaConstraintsInterface.getTwoDimensionContraints
            Return Me.getTwoDimensionContraints()
        End Function
    End Class

End Namespace

