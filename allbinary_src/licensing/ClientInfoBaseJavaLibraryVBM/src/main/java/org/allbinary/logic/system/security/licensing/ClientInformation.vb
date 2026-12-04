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

    Public Class ClientInformation
        Implements AbeClientInformationInterface
        Public f_operatingSystemInterface As GenericOperatingSystem
        Public f_tsUtil As TsUtil
        Public f_name As String
        Public f_shortName As String
        Public f_version As String
        Public f_specialName As String
        Public f_hardSale As Boolean
        Public f_licenseId As String
        Public f_licenseServers As BasicArrayList

        Private Sub jfields_ClientInformation()
            Me.f_operatingSystemInterface = NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_hardSale = True
            Me.f_licenseId = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_licenseServers = BasicArrayListUtil.getInstance().getImmutableInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal version As String, ByVal specialName As String, ByVal shortName As String)
            Me.jfields_ClientInformation()
        Me.f_name = name
        Me.f_version = version
        Me.f_specialName = specialName
        Me.f_shortName = JR.toString(New StringMaker().append(shortName).append(CommonSeps.getInstance().f_UNDERSCORE).append(version))
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInterface() As GenericOperatingSystem
        Return Me.f_operatingSystemInterface
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getSpecialName() As String
        Return Me.f_specialName
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Return Me.f_version
        End Function
    

        Public Overridable Overloads Function getLicenseId() As String
        Return Me.f_licenseId
        End Function
    

        Public Overridable Overloads Function getLicenseServers() As BasicArrayList
        Return Me.f_licenseServers
        End Function
    

        Public Overridable Overloads Function getLicenseServer(ByVal index As Integer) As String
        Return CType(Me.f_licenseServers.f_objectArray(index), String)
        End Function
    

        Public Overridable Overloads Function getNumberOfLicenseServers() As Integer
        Return Me.f_licenseServers.size()
        End Function
    

        Public Overridable Overloads Function toHashtable() As ABHashtable
        Dim abeClientInformationData_ As AbeClientInformationData = AbeClientInformationData.getInstance()
        Dim genericOperatingSystem_ As GenericOperatingSystem = Me.getOperatingSystemInterface()
        Dim clientInfoHashtable As ABHashtable = StdUtil.getInstance().createHashtable()
        clientInfoHashtable.put(abeClientInformationData_.f_NAME, Me.f_name)
        clientInfoHashtable.put(abeClientInformationData_.f_VERSION, Me.f_version)
        clientInfoHashtable.put(abeClientInformationData_.f_SPECIALNAME, Me.f_specialName)
        clientInfoHashtable.put(abeClientInformationData_.f_LICENSEID, Me.getLicenseId())
        clientInfoHashtable.put(abeClientInformationData_.f_OSNAME, genericOperatingSystem_.getName())
        clientInfoHashtable.put(abeClientInformationData_.f_OSARCH, genericOperatingSystem_.getArch())
        clientInfoHashtable.put(abeClientInformationData_.f_OSVERSION, genericOperatingSystem_.getVersion())
        clientInfoHashtable.put(abeClientInformationData_.f_OS, JR.toString(genericOperatingSystem_))
        Dim hardwareInterface_ As HardwareInterface = SystemHardwareFactory.getInstance().getInstance(genericOperatingSystem_)
        Dim hardwareString As String = JR.toString(hardwareInterface_)
        clientInfoHashtable.put(abeClientInformationData_.f_HARDWARE, hardwareString)
        Return clientInfoHashtable
        End Function
    

        Public Overridable Overloads Function isSameId(ByVal alicenseId As String) As Boolean
        If Me.f_tsUtil.compareTo(Me.getLicenseId(), alicenseId) = 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isLargerOrDifferentServerList(ByVal list As BasicArrayList) As Boolean
        Dim size As Integer = list.size() - 1
        Dim currentSize As Integer = Me.f_licenseServers.size() - 1
        If size > currentSize Then
            Return True
        End If
        If True Then
        Dim index As Integer = size
        Do While index >= 0
            Dim newServerName As String = CType(list.f_objectArray(index), String)
            If True Then
            Dim index2 As Integer = currentSize
            Do While index2 >= 0
                Dim nextOldServerName As String = CType(Me.f_licenseServers.f_objectArray(index), String)
                If Me.f_tsUtil.compareTo(newServerName, nextOldServerName) <> 0 Then
                    Return True
                End If
            jcontinue2:
                index2 -= 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Overridable Overloads Sub setHardSale(ByVal hardSale As Boolean)
        Me.f_hardSale = hardSale
        End Sub
    

        Public Overridable Overloads Function isHardSale() As Boolean
        Return Me.f_hardSale
        End Function
    

        Public Overridable Overloads Sub setOperatingSystemInterface(ByVal operatingSystemInterface_ As GenericOperatingSystem)
        Me.f_operatingSystemInterface = operatingSystemInterface_
        End Sub
    

        Public Overridable Overloads Sub setLicenseId(ByVal licenseId As String)
        Me.f_licenseId = licenseId
        End Sub
    

        Public Overridable Overloads Sub setLicenseServers(ByVal licenseServers As BasicArrayList)
        Me.f_licenseServers = licenseServers
        End Sub
    

        Public Overridable Overloads Function toShortString() As String
        Return Me.f_shortName
        End Function

        Private Sub jimpl_AbeClientInformationInterface_init_1() Implements AbeClientInformationInterface.init
            Me.init()
        End Sub

        Private Function jimpl_AbeClientInformationInterface_getOperatingSystemInterface_2() As GenericOperatingSystem Implements AbeClientInformationInterface.getOperatingSystemInterface
            Return Me.getOperatingSystemInterface()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getName_3() As String Implements AbeClientInformationInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getSpecialName_4() As String Implements AbeClientInformationInterface.getSpecialName
            Return Me.getSpecialName()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getVersion_5() As String Implements AbeClientInformationInterface.getVersion
            Return Me.getVersion()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getLicenseId_6() As String Implements AbeClientInformationInterface.getLicenseId
            Return Me.getLicenseId()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getLicenseServers_7() As BasicArrayList Implements AbeClientInformationInterface.getLicenseServers
            Return Me.getLicenseServers()
        End Function

        Private Function jimpl_AbeClientInformationInterface_getLicenseServer_8(ByVal jp0 As Integer) As String Implements AbeClientInformationInterface.getLicenseServer
            Return Me.getLicenseServer(jp0)
        End Function

        Private Function jimpl_AbeClientInformationInterface_getNumberOfLicenseServers_9() As Integer Implements AbeClientInformationInterface.getNumberOfLicenseServers
            Return Me.getNumberOfLicenseServers()
        End Function

        Private Function jimpl_AbeClientInformationInterface_toHashtable_10() As ABHashtable Implements AbeClientInformationInterface.toHashtable
            Return Me.toHashtable()
        End Function

        Private Function jimpl_AbeClientInformationInterface_isSameId_11(ByVal jp0 As String) As Boolean Implements AbeClientInformationInterface.isSameId
            Return Me.isSameId(jp0)
        End Function

        Private Function jimpl_AbeClientInformationInterface_isLargerOrDifferentServerList_12(ByVal jp0 As BasicArrayList) As Boolean Implements AbeClientInformationInterface.isLargerOrDifferentServerList
            Return Me.isLargerOrDifferentServerList(jp0)
        End Function

        Private Function jimpl_AbeClientInformationInterface_isHardSale_13() As Boolean Implements AbeClientInformationInterface.isHardSale
            Return Me.isHardSale()
        End Function

        Private Function jimpl_AbeClientInformationInterface_toShortString_14() As String Implements AbeClientInformationInterface.toShortString
            Return Me.toShortString()
        End Function
    End Class

End Namespace

