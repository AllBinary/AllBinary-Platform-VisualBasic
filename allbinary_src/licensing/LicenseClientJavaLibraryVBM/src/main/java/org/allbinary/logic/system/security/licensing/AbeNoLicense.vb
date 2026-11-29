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

    Public Class AbeNoLicense
        Implements AbeLicenseInterface
        Public f_serverVector As BasicArrayList
        Public Shared f_abeNoLicense As AbeNoLicense

        Shared Sub New()
            AbeNoLicense.f_abeNoLicense = New AbeNoLicense()
        End Sub

        Private Sub jfields_AbeNoLicense()
            Me.f_serverVector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_AbeNoLicense()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeNoLicense
        Return AbeNoLicense.f_abeNoLicense
        End Function
    

        Public Overridable Overloads Function hasKey() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getKey(ByVal keyName As String) As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function getLicenseId() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function getSpecial() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function getServers() As BasicArrayList
        Return Me.f_serverVector
        End Function
    

        Public Overridable Overloads Function isValid() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getLicenseType() As LicenseType
        Return LicenseTypeFactory.getInstance().f_UNKNOWN
        End Function

        Private Function jimpl_AbeLicenseInterface_hasKey_1() As Boolean Implements AbeLicenseInterface.hasKey
            Return Me.hasKey()
        End Function

        Private Function jimpl_AbeLicenseInterface_getKey_2(ByVal jp0 As String) As String Implements AbeLicenseInterface.getKey
            Return Me.getKey(jp0)
        End Function

        Private Function jimpl_AbeLicenseInterface_getLicenseId_3() As String Implements AbeLicenseInterface.getLicenseId
            Return Me.getLicenseId()
        End Function

        Private Function jimpl_AbeLicenseInterface_getServers_4() As BasicArrayList Implements AbeLicenseInterface.getServers
            Return Me.getServers()
        End Function

        Private Function jimpl_AbeLicenseInterface_getSpecial_5() As String Implements AbeLicenseInterface.getSpecial
            Return Me.getSpecial()
        End Function

        Private Function jimpl_AbeLicenseInterface_getLicenseType_6() As LicenseType Implements AbeLicenseInterface.getLicenseType
            Return Me.getLicenseType()
        End Function

        Private Function jimpl_AbeLicenseInterface_isValid_7() As Boolean Implements AbeLicenseInterface.isValid
            Return Me.isValid()
        End Function
    End Class

End Namespace

