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

    Public Class AbeClientLicense
        Implements AbeLicenseInterface
        Public f_hashtable As ABHashtable
        Public f_id As String
        Public f_servers As BasicArrayList
        Public f_special As String
        Public f_licenseType As LicenseType
    

        Public Sub New(ByVal hashtable_ As ABHashtable)
        Me.f_hashtable = StdUtil.getInstance().createHashtable()
        Dim abeClientInformationData_ As AbeClientInformationData = AbeClientInformationData.getInstance()
        Dim keyValue As Object = hashtable_.[get](abeClientInformationData_.f_KEY)
        If keyValue IsNot Nothing Then
            If TypeOf keyValue Is String Then
                Me.f_hashtable.put(abeClientInformationData_.f_KEY, keyValue)
            End If
        End If
        Me.f_id = CType(hashtable_.[get](abeClientInformationData_.f_LICENSEID), String)
        Dim vector_ As BasicArrayList = CType(hashtable_.[get](abeClientInformationData_.f_LICENSESERVERS), BasicArrayList)
        Me.f_servers = New BasicArrayListD()
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_servers.add(vector_.[get](index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.setSpecial(stringUtil_.getNonNull(CType(hashtable_.[get](abeClientInformationData_.f_SPECIAL), String)))
        Dim licenseTypeString As String = stringUtil_.getNonNull(CType(hashtable_.[get](abeClientInformationData_.f_LICENSE_TYPE), String))
        Me.f_licenseType = LicenseTypeFactory.getInstance().getInstance(licenseTypeString)
        End Sub
    

        Public Shared Overloads Function hasRequiredKeys(ByVal resultHashtable As ABHashtable) As Boolean
        Dim abeClientInformationData_ As AbeClientInformationData = AbeClientInformationData.getInstance()
        If ((resultHashtable.containsKey(abeClientInformationData_.f_LICENSEID) AndAlso resultHashtable.containsKey(abeClientInformationData_.f_LICENSESERVERS)) AndAlso resultHashtable.containsKey(abeClientInformationData_.f_KEY)) AndAlso resultHashtable.containsKey(abeClientInformationData_.f_LICENSE_TYPE) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function hasKey() As Boolean
        Return Me.isValid()
        End Function
    

        Public Overridable Overloads Function getKey(ByVal keyName As String) As String
        Return CType(Me.f_hashtable.[get](keyName), String)
        End Function
    

        Public Overridable Overloads Function getLicenseId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getServers() As BasicArrayList
        Return Me.f_servers
        End Function
    

        Public Overridable Overloads Function isValid() As Boolean
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isEmpty(Me.getKey(AbeClientInformationData.getInstance().f_KEY))) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim BREAK As String = "<br/>"
        stringBuffer.append("License Id: ")
        stringBuffer.append(Me.getLicenseId())
        stringBuffer.append(BREAK)
        stringBuffer.append("Is Valid: ")
        stringBuffer.appendboolean(Me.isValid())
        stringBuffer.append(BREAK)
        stringBuffer.append("Keys: ")
        stringBuffer.append(JR.toString(Me.f_hashtable))
        stringBuffer.append(BREAK)
        Dim serverVector As BasicArrayList = Me.getServers()
        Dim size As Integer = serverVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextServerString As String = CType(serverVector.[get](index), String)
            stringBuffer.append("Server: ")
            stringBuffer.append(nextServerString)
            stringBuffer.append(BREAK)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Sub setSpecial(ByVal special As String)
        Me.f_special = special
        End Sub
    

        Public Overridable Overloads Function getSpecial() As String
        Return Me.f_special
        End Function
    

        Public Overridable Overloads Function getLicenseType() As LicenseType
        Return Me.f_licenseType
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

