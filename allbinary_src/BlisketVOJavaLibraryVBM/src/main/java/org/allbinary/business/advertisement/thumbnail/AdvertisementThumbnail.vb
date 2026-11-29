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

    Public Class AdvertisementThumbnail
        Implements AdvertisementThumbnailInterface
        Public f_imageFileName As String
        Public f_imageUrl As String
        Public f_constraint As TwoDimensionalConstraintInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getFileName() As String
        Return Me.f_imageFileName
        End Function
    

        Public Overridable Overloads Function getUrl() As String
        Return Me.f_imageUrl
        End Function
    

        Public Overridable Overloads Function getTwoDimensionalConstraint() As TwoDimensionalConstraintInterface
        Return Me.f_constraint
        End Function

        Private Function jimpl_AdvertisementImageInterface_getFileName_1() As String Implements AdvertisementImageInterface.getFileName
            Return Me.getFileName()
        End Function

        Private Function jimpl_AdvertisementImageInterface_getUrl_2() As String Implements AdvertisementImageInterface.getUrl
            Return Me.getUrl()
        End Function

        Private Function jimpl_AdvertisementImageInterface_getTwoDimensionalConstraint_3() As TwoDimensionalConstraintInterface Implements AdvertisementImageInterface.getTwoDimensionalConstraint
            Return Me.getTwoDimensionalConstraint()
        End Function
    End Class

End Namespace

