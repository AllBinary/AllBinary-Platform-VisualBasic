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

    Public Class AdvertisementProduct
        Implements AdvertisementProductInterface
        Public f_type As String
        Public f_link As String
        Public f_number As Integer
        Public f_constraint As TwoDimensionalConstraintInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Function getLink() As String
        Return Me.f_link
        End Function
    

        Public Overridable Overloads Function getNumber() As Integer
        Return Me.f_number
        End Function
    

        Public Overridable Overloads Function getTwoDimensionalConstraint() As TwoDimensionalConstraintInterface
        Return Me.f_constraint
        End Function

        Private Function jimpl_AdvertisementProductInterface_getType_1() As String Implements AdvertisementProductInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_AdvertisementProductInterface_getLink_2() As String Implements AdvertisementProductInterface.getLink
            Return Me.getLink()
        End Function

        Private Function jimpl_AdvertisementProductInterface_getNumber_3() As Integer Implements AdvertisementProductInterface.getNumber
            Return Me.getNumber()
        End Function

        Private Function jimpl_AdvertisementProductInterface_getTwoDimensionalConstraint_4() As TwoDimensionalConstraintInterface Implements AdvertisementProductInterface.getTwoDimensionalConstraint
            Return Me.getTwoDimensionalConstraint()
        End Function
    End Class

End Namespace

